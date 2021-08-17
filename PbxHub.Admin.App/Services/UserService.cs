using System.Collections.Generic;
using System.Threading.Tasks;
using System.Net.Http;
using Microsoft.AspNetCore.Components;
using PbxHub.Admin.App.Wrapped;
using PbxHub.Admin.App.Exceptions;
using PbxHub.Common;

namespace PbxHub.Admin.App.Services
{
    public interface IUserService
    {
        Task<User> Create(int clientId, User user);
        Task<User> Get(int userId);
        Task<User> Update(int userId, User user);
        Task Delete(int userId);
        Task<WebPhoneInfo> GetWebPhoneInfo(int userId);
        Task<IEnumerable<LicenseType>> GetLicenseTypes();
    }

    public class UserService : IUserService
    {
        private readonly HttpClient HttpClient;

        public UserService(HttpClient httpClient)
        {
            HttpClient = httpClient;
        }

        public async Task<User> Create(int clientId, User user)
        {
            var response = await HttpClient.PostJsonAsync<Response<User>>($"/api/Users/{clientId}", user);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<User> Get(int userId)
        {
            var response = await HttpClient.GetJsonAsync<Response<User>>($"/api/Users/{userId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<User> Update(int userId, User user)
        {
            var response = await HttpClient.PutJsonAsync<Response<User>>($"/api/Users/{userId}", user);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }
            return response.Data ;
        }

        public async Task Delete(int userId)
        {
            await HttpClient.DeleteAsync($"/api/Users/{userId}");
        }

        public async Task<WebPhoneInfo> GetWebPhoneInfo(int userId)
        {
            var response = await HttpClient.GetJsonAsync<Response<WebPhoneInfo>>($"/api/Users/WebPhoneInfo/{userId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<IEnumerable<LicenseType>> GetLicenseTypes()
        {
            var response = await HttpClient.GetJsonAsync<Response<IEnumerable<LicenseType>>>($"/api/Users/LicenseTypes");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }
    }
}