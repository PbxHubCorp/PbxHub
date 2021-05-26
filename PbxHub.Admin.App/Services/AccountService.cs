using Microsoft.AspNetCore.Components;
using System.Threading.Tasks;
using System.Net.Http;
using System.Collections.Generic;
using PbxHub.Common;
using Microsoft.AspNetCore.Components.Authorization;
using PbxHub.Admin.App.Services.Middlewares;
using PbxHub.Admin.App.Helpers;

namespace PbxHub.Admin.App.Services
{
    public interface IAccountService
    {
        LoginUser User { get; }
        Task Initialize();
        Task Login(LoginInfo model);
        Task Logout();
        Task<IEnumerable<AuthLevel>> AuthLevels();
        Task<LoginUser> ChangeTheme(LoginUser loginUser);
    }

    public class AccountService : IAccountService
    {
        private readonly HttpClient HttpClient;
        private NavigationManager Nav;
        private ILocalStorageService LocalStorageService;
        private readonly AuthenticationStateProvider AuthenticationStateProvider;

        public LoginUser User { get; private set; }

        public AccountService(HttpClient httpClient, NavigationManager navigationManager, ILocalStorageService localStorageService, AuthenticationStateProvider authenticationStateProvider)
        {
            HttpClient = httpClient;
            LocalStorageService = localStorageService;
            Nav = navigationManager;
            AuthenticationStateProvider = authenticationStateProvider;
        }

        public async Task Initialize()
        {
            User = await LocalStorageService.GetItem<LoginUser>(Constant.STORAGE_ITEM_USER_KEY);
        }

        public async Task Login(LoginInfo model)
        {
            User = await HttpClient.PostJsonAsync<LoginUser>("/api/Login", model);
            await LocalStorageService.SetItem(Constant.STORAGE_ITEM_USER_KEY, User);
            (AuthenticationStateProvider as CustomAuthenticationProvider).Notify();
        }

        public async Task Logout()
        {
            User = null;
            await LocalStorageService.RemoveItem(Constant.STORAGE_ITEM_USER_KEY);
            Nav.NavigateTo($"{Nav.BaseUri}account/login");
            (AuthenticationStateProvider as CustomAuthenticationProvider).Notify();
        }

        public async Task<IEnumerable<AuthLevel>> AuthLevels()
        {
            return await HttpClient.GetJsonAsync<AuthLevel[]>($"/api/Authlevels");
        }

        public async Task<LoginUser> ChangeTheme(LoginUser loginUser)
        {
            return await HttpClient.PutJsonAsync<LoginUser>($"/api/ChangeTheme", loginUser);
        }
    }
}
