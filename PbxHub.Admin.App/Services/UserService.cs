using System.Collections.Generic;
using Microsoft.AspNetCore.Components;
using System.Threading.Tasks;
using System.Net.Http;
using PbxHub.Common;

namespace PbxHub.Admin.App.Services
{
    public interface IUserService
    {
        Task<User> GetById(int userId);
        Task Update(int userId, User user);
        Task Delete(int userId);
        Task<User> CreateUser(int clientId, User user);
        Task<IEnumerable<LicenseType>> GetLicenseType();
        Task<WebPhoneInfo> GetWebPhoneInfo(int userId);
    }

    public class UserService : IUserService
    {
        private readonly HttpClient HttpClient;

        public UserService(HttpClient httpClient)
        {
            HttpClient = httpClient;
        }

        public async Task<User> GetById(int userId)
        {
            return await HttpClient.GetJsonAsync<User>($"/api/Users/{userId}");
        }

        public async Task Update(int userId, User user)
        {
            await HttpClient.PutJsonAsync($"/api/Users/{userId}", user);
        }

        public async Task Delete(int userId)
        {
            await HttpClient.DeleteAsync($"/api/Users/{userId}");
        }

        public async Task<User> CreateUser(int clientId, User user)
        {
            return await HttpClient.PostJsonAsync<User>($"/api/Users/{clientId}", user);
        }

        public async Task<IEnumerable<LicenseType>> GetLicenseType()
        {
            return await HttpClient.GetJsonAsync<LicenseType[]>($"/api/Users/LicenseTypes");
        }

        public async Task<WebPhoneInfo> GetWebPhoneInfo(int userId)
        {
            return await HttpClient.GetJsonAsync<WebPhoneInfo>($"/api/Users/WebPhoneInfo/{userId}");
        }
    }
}