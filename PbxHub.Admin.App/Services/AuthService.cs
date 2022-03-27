using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Blazored.LocalStorage;
using PbxHub.Admin.App.Helpers;
using PbxHub.Admin.App.Middlewares;
using PbxHub.Admin.App.Routes;
using PbxHub.Common.Auth;

namespace PbxHub.Admin.App.Services
{
    public interface IAuthService
    {
        public Task<bool> LoginAsync(LoginInfo loginInfo);
        public Task<string> RefreshTokenAsync(TokenRequest tokenRequest);
        public Task LogoutAsync();
        public Task<bool> ChangeThemeAsync(int userId, bool darkMode);
        public Task<bool> ChangePasswordAsync(LoginInfo loginInfo);
        public Task<bool> SetUserPasswordAsync(int userId, LoginInfo loginInfo);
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

        public async Task<bool> LoginAsync(LoginInfo loginInfo)
        {
            var loginAsJson = JsonSerializer.Serialize(loginInfo);

            var response = await _httpClient.PostAsync(
                AuthEndpoints.Login(),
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

        public async Task<string> RefreshTokenAsync(TokenRequest tokenRequest)
        {
            var requestAsJson = JsonSerializer.Serialize(tokenRequest);

            var response = await _httpClient.PostAsync(
                AuthEndpoints.RefreshToken(),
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

        public async Task LogoutAsync()
        {
            await _localStorageService.RemoveItemAsync(Constant.STORAGE_ITEM_TOKEN);
            await _localStorageService.RemoveItemAsync(Constant.STORAGE_ITEM_REFRESHTOKEN);
            await _localStorageService.RemoveItemAsync(Constant.STORAGE_ITEM_WEBPHONEINFO);

            (_authStateProvider as AuthStateProvider).MakeUserAsLoggedOut();
            _httpClient.DefaultRequestHeaders.Authorization = null;
        }

        public async Task<bool> ChangeThemeAsync(int userId, bool darkMode)
        {
            var response = await _httpClient.PostAsync(
                AuthEndpoints.ChangeTheme(userId, darkMode),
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

        public async Task<bool> ChangePasswordAsync(LoginInfo loginInfo)
        {
            var loginAsJson = JsonSerializer.Serialize(loginInfo);

            var response = await _httpClient.PostAsync(
                AuthEndpoints.ChangePasswordUser(),
                new StringContent(loginAsJson, Encoding.UTF8, "application/json"));

            return response.IsSuccessStatusCode;
        }

        public async Task<bool> SetUserPasswordAsync(int userId, LoginInfo loginInfo)
        {
            var loginAsJson = JsonSerializer.Serialize(loginInfo);

            var response = await _httpClient.PutAsync(
                AuthEndpoints.SetUserPassword(userId),
                new StringContent(loginAsJson, Encoding.UTF8, "application/json"));

            return response.IsSuccessStatusCode;
        }

        public async Task<List<AuthLevel>> GetAuthLevelsAsync()
            => await _httpClient.GetJsonAsync<List<AuthLevel>>(AuthEndpoints.GetAuthLevels());
    }
}
