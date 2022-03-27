using Microsoft.AspNetCore.Components;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Net.Http;
using PbxHub.Admin.App.Routes;
using PbxHub.Admin.App.Wrapped;
using PbxHub.Common.Users;
using PbxHub.Common.Queues;
using PbxHub.Common.Shared;

namespace PbxHub.Admin.App.Services
{
    public interface IUsersService
    {
        public Task<PagedResponse<List<UserLite>>> GetUsersAsync(
            ListParameters param);

        public Task<Response<User>> CreateUserAsync(
            int clientId, User user);

        public Task<Response<User>> GetUserAsync(
            int userId);

        public Task<Response<User>> UpdateUserAsync(
            int userId, User user);

        public Task DeleteUserAsync(
            int userId);

        public Task<Response<WebPhoneInfo>> GetWebPhoneInfoAsync(
            int userId);

        public Task<Response<List<LicenseType>>> GetLicenseTypesAsync();

        public Task<PagedResponse<List<Queue>>> GetQueuesAsync(
            int userId, ListParameters param);
    }

    public class UsersService : IUsersService
    {
        private readonly HttpClient _httpClient;

        public UsersService(
            HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<PagedResponse<List<UserLite>>> GetUsersAsync(
            ListParameters param)
            => await _httpClient.GetJsonAsync<PagedResponse<List<UserLite>>>(
                UsersEndpoints.GetUsers(param));

        public async Task<Response<User>> CreateUserAsync(
            int clientId, User user)
            => await _httpClient.PostJsonAsync<Response<User>>(
                UsersEndpoints.Create(clientId), user);

        public async Task<Response<User>> GetUserAsync(
            int userId)
            => await _httpClient.GetJsonAsync<Response<User>>(
                UsersEndpoints.Get(userId));

        public async Task<Response<User>> UpdateUserAsync(
            int userId, User user)
            => await _httpClient.PutJsonAsync<Response<User>>(
                UsersEndpoints.Get(userId), user);

        public async Task DeleteUserAsync(
            int userId)
            => await _httpClient.DeleteAsync(
                UsersEndpoints.Get(userId));

        public async Task<Response<WebPhoneInfo>> GetWebPhoneInfoAsync(
            int userId)
            => await _httpClient.GetJsonAsync<Response<WebPhoneInfo>>(
                UsersEndpoints.GetWebPhoneInfo(userId));

        public async Task<Response<List<LicenseType>>> GetLicenseTypesAsync()
            => await _httpClient.GetJsonAsync<Response<List<LicenseType>>>(
                UsersEndpoints.GetLicenseTypes());

        public async Task<PagedResponse<List<Queue>>> GetQueuesAsync(
            int userId, ListParameters param)
            => await _httpClient.GetJsonAsync<PagedResponse<List<Queue>>>(
                UsersEndpoints.GetUserQueues(userId, param));
    }
}
