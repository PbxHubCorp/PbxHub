using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Blazored.LocalStorage;
using PbxHub.Admin.App.Wrapped;
using PbxHub.Admin.App.Helpers;
using PbxHub.Admin.App.Middlewares;
using PbxHub.Admin.App.Routes;
using PbxHub.Common.Auth;

namespace PbxHub.Admin.App.Services
{
    public interface IAuthService
    {
        Task<bool> Login(LoginInfo loginInfo);
        Task<string> RefreshToken(TokenRequest tokenRequest);
        Task Logout();
        Task<bool> ChangeTheme(int userId, bool darkMode);
        Task<bool> ChangePassword(LoginInfo loginInfo);
        Task<bool> SetUserPassword(int userId, LoginInfo loginInfo);
        public Task<List<AuthLevel>> GetAuthLevelsAsync();
    }

    public class AuthService : IAuthService
    {
        private readonly HttpClient _httpClient;
        private readonly AuthenticationStateProvider _authStateProvider;
        private readonly ILocalStorageService _localStorageService;

        public AuthService(HttpClient httpClient,
            AuthenticationStateProvider authStateProvider,
            ILocalStorageService localStorageService)
        {
            _httpClient = httpClient;
            _authStateProvider = authStateProvider;
            _localStorageService = localStorageService;
        }

        public async Task<bool> Login(LoginInfo loginInfo)
        {
            var loginAsJson = JsonSerializer.Serialize(loginInfo);

            var response = await _httpClient.PostAsync(
                $"/api/Auth/Login",
                new StringContent(loginAsJson, Encoding.UTF8, "application/json"));

            if (!response.IsSuccessStatusCode)
            {
                return false;
            }

            var authResult = JsonSerializer.Deserialize<AuthToken>(
                await response.Content.ReadAsStringAsync(),
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            if (!authResult.success)
            {
                return false;
            }

            await _localStorageService.SetItemAsync<string>(Constant.STORAGE_ITEM_TOKEN, authResult.token);
            await _localStorageService.SetItemAsync<string>(Constant.STORAGE_ITEM_REFRESHTOKEN, authResult.refreshToken);

            (_authStateProvider as AuthStateProvider).MakeUserAsAuthenticated();

            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("bearer", authResult.token);

            return true;
        }

        public async Task<string> RefreshToken(TokenRequest tokenRequest)
        {
            var requestAsJson = JsonSerializer.Serialize(tokenRequest);

            var response = await _httpClient.PostAsync(
                $"/api/Auth/RefreshToken",
                new StringContent(requestAsJson, Encoding.UTF8, "application/json"));

            if (!response.IsSuccessStatusCode)
            {
                return string.Empty;
            }

            var result = JsonSerializer.Deserialize<AuthToken>(
                await response.Content.ReadAsStringAsync(),
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            if (!result.success)
            {
                return string.Empty;
            }

            await _localStorageService.SetItemAsync<string>(Constant.STORAGE_ITEM_TOKEN, result.token);
            await _localStorageService.SetItemAsync<string>(Constant.STORAGE_ITEM_REFRESHTOKEN, result.refreshToken);

            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("bearer", result.token);

            return result.refreshToken;
        }

        public async Task Logout()
        {
            await _localStorageService.RemoveItemAsync(Constant.STORAGE_ITEM_TOKEN);
            await _localStorageService.RemoveItemAsync(Constant.STORAGE_ITEM_REFRESHTOKEN);
            await _localStorageService.RemoveItemAsync(Constant.STORAGE_ITEM_WEBPHONEINFO);

            (_authStateProvider as AuthStateProvider).MakeUserAsLoggedOut();
            _httpClient.DefaultRequestHeaders.Authorization = null;
        }

        public async Task<bool> ChangeTheme(int userId, bool darkMode)
        {
            var response = await _httpClient.PostAsync(
                $"/api/Auth/ChangeTheme/{userId}?darkMode={darkMode}",
                null);

            if (!response.IsSuccessStatusCode)
            {
                return false;
            }

            var result = JsonSerializer.Deserialize<AuthToken>(
                await response.Content.ReadAsStringAsync(),
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            if (!result.success)
            {
                return false;
            }

            await _localStorageService.SetItemAsync<string>(Constant.STORAGE_ITEM_TOKEN, result.token);
            await _localStorageService.SetItemAsync<string>(Constant.STORAGE_ITEM_REFRESHTOKEN, result.refreshToken);

            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("bearer", result.token);

            return true;
        }

        public async Task<bool> ChangePassword(LoginInfo loginInfo)
        {
            var loginAsJson = JsonSerializer.Serialize(loginInfo);

            var response = await _httpClient.PostAsync(
                $"/api/Auth/ChangePasswordUser",
                new StringContent(loginAsJson, Encoding.UTF8, "application/json"));

            return response.IsSuccessStatusCode;
        }

        public async Task<bool> SetUserPassword(int userId, LoginInfo loginInfo)
        {
            var loginAsJson = JsonSerializer.Serialize(loginInfo);

            var response = await _httpClient.PutAsync(
                $"api/Auth/SetUserPassword/{userId}",
                new StringContent(loginAsJson, Encoding.UTF8, "application/json"));

            return response.IsSuccessStatusCode;
        }

        public async Task<List<AuthLevel>> GetAuthLevelsAsync()
            => await _httpClient.GetJsonAsync<List<AuthLevel>>(AuthEndpoints.GetAuthLevels());
    }
}
