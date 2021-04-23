using System.Collections.Generic;
using Microsoft.AspNetCore.Components;
using System.Threading.Tasks;
using System.Net.Http;
using PbxHub.Common;
using Microsoft.AspNetCore.Components.Authorization;
using PbxHub.Admin.App.Services.Middlewares;

namespace PbxHub.Admin.App.Services
{
    public interface IAccountService
    {
        User User { get; }
        Task Initialize();
        Task Login(LoginUser model);
        Task Logout();
        Task Register(User model);
        Task<IEnumerable<User>> GetAll();
        Task<User> GetById(int id);
        Task Update(int id, User model);
        Task Delete(int id);
    }

    public class AccountService : IAccountService
    {
        private readonly HttpClient _httpClient;
        private NavigationManager _navigationManager;
        private ILocalStorageService _localStorageService;
        private string _userKey = "user";

        private readonly AuthenticationStateProvider _authenticationStateProvider;


        public User User { get; private set; }

        public AccountService(HttpClient httpClient, NavigationManager navigationManager, ILocalStorageService localStorageService, AuthenticationStateProvider authenticationStateProvider)
        {
            _httpClient = httpClient;
            _localStorageService = localStorageService;
            _navigationManager = navigationManager;
            _authenticationStateProvider = authenticationStateProvider;
        }

        public async Task Initialize()
        {
            User = await _localStorageService.GetItem<User>(_userKey);
        }

        public async Task Login(LoginUser model)
        {
            User = await _httpClient.PostJsonAsync<User>("/api/Login", model);
            await _localStorageService.SetItem(_userKey, User);
            (_authenticationStateProvider as CustomAuthenticationProvider).Notify();

        }

        public async Task Logout()
        {
            User = null;
            await _localStorageService.RemoveItem(_userKey);
            _navigationManager.NavigateTo("account/login");
            (_authenticationStateProvider as CustomAuthenticationProvider).Notify();

        }

        public async Task Register(User model)
        {
            await _httpClient.PostJsonAsync("/api/Register", model);
        }

        public async Task<IEnumerable<User>> GetAll()
        {
            return await _httpClient.GetJsonAsync<User[]>("/api/User");
        }

        public async Task<User> GetById(int id)
        {
            return await _httpClient.GetJsonAsync<User>($"/api/User/{id}");
        }

        public async Task Update(int id, User model)
        {
            await _httpClient.PutJsonAsync($"/api/User/{id}", model);

            // update stored user if the logged in user updated their own record
            if (id == User.userId)
            {
                // update local storage
                User.firstName = model.firstName;
                User.lastName = model.lastName ;
                User.email = model.email;
                User.authLevel = model.authLevel;
                User.currentClient = model.currentClient;
                await _localStorageService.SetItem(_userKey, User);
            }
        }

        public async Task Delete(int id)
        {
            await _httpClient.DeleteAsync($"/api/User/{id}");

            // auto logout if the logged in user deleted their own record
            if (id == User.userId)
                await Logout();
        }
    }
}
