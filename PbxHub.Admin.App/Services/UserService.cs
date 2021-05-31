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
        Task<WebPhoneInfo> GetWebPhoneInfo(int userId, LoginUser loginUser);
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
            return await HttpClient.GetJsonAsync<User>($"/api/User/{userId}");
        }

        public async Task Update(int userId, User user)
        {
            await HttpClient.PutJsonAsync($"/api/User/{userId}", user);
        }

        public async Task Delete(int userId)
        {
            await HttpClient.DeleteAsync($"/api/User/{userId}");
        }

        public async Task<User> CreateUser(int clientId, User user)
        {
            return await HttpClient.PostJsonAsync<User>($"/api/User/{clientId}", user);
        }

        public async Task<IEnumerable<LicenseType>> GetLicenseType()
        {
            return await HttpClient.GetJsonAsync<LicenseType[]>($"/api/User/GetLicenseType");
        }

        public async Task<WebPhoneInfo> GetWebPhoneInfo(int userId, LoginUser loginUser)
        {
            return await HttpClient.GetJsonAsync<WebPhoneInfo>($"/api/User/GetWebPhoneInfo/{userId}");
        }
    }
}
