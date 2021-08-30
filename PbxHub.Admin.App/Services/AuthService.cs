using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Extensions.Configuration;
using PbxHub.Admin.App.Helpers;
using PbxHub.Admin.App.Middlewares;
using PbxHub.Common;

namespace PbxHub.Admin.App.Services
{
    public interface IAuthService
    {
        Task<AuthenticationState> Login(LoginInfo loginInfo);
        Task Logout();
        Task<bool> ChangeTheme(int userId, bool darkMode);
        Task<bool> ChangePassword(LoginInfo loginInfo);
        Task<bool> SetUserPassword(int userId, LoginInfo loginInfo);
        Task<IEnumerable<AuthLevel>> GetAuthLevels();
    }

    public class AuthService : IAuthService
    {
        private readonly HttpClient _httpClient;
        private readonly AuthenticationStateProvider _authenticationProvider;
        private readonly ILocalStorageService _localStorageService;

        public AuthService(HttpClient httpClient, AuthenticationStateProvider authenticationStateProvider, ILocalStorageService localStorageService)
        {
            _httpClient = httpClient;
            _authenticationProvider = authenticationStateProvider;
            _localStorageService = localStorageService;
        }

        public async Task<AuthenticationState> Login(LoginInfo loginInfo)
        {
            var loginAsJson = JsonSerializer.Serialize(loginInfo);

            var response = await _httpClient.PostAsync($"/api/Auth/Login", new StringContent(loginAsJson, Encoding.UTF8, "application/json"));

            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            var authResult = JsonSerializer.Deserialize<AuthToken>(
                await response.Content.ReadAsStringAsync(),
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            if (!authResult.success)
            {
                return null;
            }

            await _localStorageService.SetItem(Constant.STORAGE_ITEM_TOKEN, authResult.token);
            await _localStorageService.SetItem(Constant.STORAGE_ITEM_EXPIRATION, authResult.expiration);
            await _localStorageService.SetItem(Constant.STORAGE_ITEM_DARKMODE, authResult.darkMode);

            (_authenticationProvider as ApiAuthenticationProvider).MakeUserAsAuthenticated(loginInfo.email);

            var authState = await _authenticationProvider.GetAuthenticationStateAsync();

            return authState;
        }

        public async Task Logout()
        {
            await _localStorageService.RemoveItem(Constant.STORAGE_ITEM_TOKEN);
            await _localStorageService.RemoveItem(Constant.STORAGE_ITEM_EXPIRATION);
            await _localStorageService.RemoveItem(Constant.STORAGE_ITEM_WEBPHONEINFO);
            await _localStorageService.RemoveItem(Constant.STORAGE_ITEM_DARKMODE);

            (_authenticationProvider as ApiAuthenticationProvider).MakeUserAsLoggedOut();
            _httpClient.DefaultRequestHeaders.Authorization = null;
        }

        public async Task<bool> ChangeTheme(int userId, bool darkMode)
        {
            var response = await _httpClient.PostAsync($"/api/Auth/ChangeTheme/{userId}?darkMode={darkMode}", null);

            return response.IsSuccessStatusCode;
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

        public async Task<IEnumerable<AuthLevel>> GetAuthLevels()
        {
            return await _httpClient.GetJsonAsync<IEnumerable<AuthLevel>>($"api/Auth/AuthLevels");
        }
    }
}
