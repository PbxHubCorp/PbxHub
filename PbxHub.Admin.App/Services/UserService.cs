using System.Collections.Generic;
using Microsoft.AspNetCore.Components;
using System.Threading.Tasks;
using System.Net.Http;
using PbxHub.Admin.App.Wrapped;
using PbxHub.Common;

namespace PbxHub.Admin.App.Services
{
    public interface IUserService
    {
        Task<Response<User>> Create(int clientId, User user);
        Task<Response<User>> Get(int userId);
        Task<Response<User>> Update(int userId, User user);
        Task Delete(int userId);
        Task<Response<WebPhoneInfo>> GetWebPhoneInfo(int userId);
        Task<Response<IEnumerable<LicenseType>>> GetLicenseTypes();
    }

    public class UserService : IUserService
    {
        private readonly HttpClient HttpClient;

        public UserService(HttpClient httpClient)
        {
            HttpClient = httpClient;
        }

        public async Task<Response<User>> Create(int clientId, User user)
        {
            return await HttpClient.PostJsonAsync<Response<User>>($"/api/Users/{clientId}", user);
        }

        public async Task<Response<User>> Get(int userId)
        {
            return await HttpClient.GetJsonAsync<Response<User>>($"/api/Users/{userId}");
        }

        public async Task<Response<User>> Update(int userId, User user)
        {
            return await HttpClient.PutJsonAsync<Response<User>>($"/api/Users/{userId}", user);
        }

        public async Task Delete(int userId)
        {
            await HttpClient.DeleteAsync($"/api/Users/{userId}");
        }

        public async Task<Response<WebPhoneInfo>> GetWebPhoneInfo(int userId)
        {
            return await HttpClient.GetJsonAsync<Response<WebPhoneInfo>>($"/api/Users/WebPhoneInfo/{userId}");
        }

        public async Task<Response<IEnumerable<LicenseType>>> GetLicenseTypes()
        {
            return await HttpClient.GetJsonAsync<Response<IEnumerable<LicenseType>>>($"/api/Users/LicenseTypes");
        }
    }
}