using Microsoft.AspNetCore.Components;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Net.Http;
using PbxHub.Admin.App.Wrapped;
using PbxHub.Admin.App.Exceptions;
using PbxHub.Admin.App.Extensions;
using PbxHub.Admin.App.Routes;
using PbxHub.Common.Users;
using PbxHub.Common.Queues;

namespace PbxHub.Admin.App.Services
{
    public interface IUsersService
    {
        public Task<Response<User>> CreateUserAsync(int clientId, User model);
        public Task<Response<User>> GetUserAsync(int userId);
        public Task<Response<User>> UpdateUserAsync(int userId, User user);
        public Task<Response> DeleteUserAsync(int userId);
        public Task<Response<List<LicenseType>>> GetLicenseTypesAsync();
        


        Task<(IEnumerable<UserLite>, int)> GetUsers(int pageNumber, int pageSize, string searchText);
        Task<(User, string)> CreateUser(int clientId, User user);
        Task<User> GetUser(int userId);
        Task<(User, string)> UpdateUser(int userId, User user);
        Task DeleteUser(int userId);
        Task<WebPhoneInfo> GetWebPhoneInfo(int userId);
        
        Task<(IEnumerable<Queue>, int)> GetQueues(int userId, int pageNumber, int pageSize, string searchText);
    }

    public class UsersService : IUsersService
    {
        private readonly HttpClient _httpClient;

        public UsersService(
            HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<Response<User>> CreateUserAsync(int clientId, User model)
            => await _httpClient.PostJsonAsync<Response<User>>(UsersEndpoints.Create(clientId), model);

        public async Task<Response<User>> GetUserAsync(int userId)
            => await _httpClient.GetJsonAsync<Response<User>>(UsersEndpoints.Get(userId));

        public async Task<Response<User>> UpdateUserAsync(int userId, User model)
            => await _httpClient.PutJsonAsync<Response<User>>(UsersEndpoints.Get(userId), model);

        public async Task<Response> DeleteUserAsync(int userId)
            => await _httpClient
                .DeleteAsync(UsersEndpoints.Get(userId))
                .ToResponse();

        public async Task<(IEnumerable<UserLite>, int)> GetUsers(int pageNumber, int pageSize, string searchText)
        {
            var response = await _httpClient.GetJsonAsync<PagedResponse<IEnumerable<UserLite>>>(
                $"/api/Users?PageNumber={pageNumber}&PageSize={pageSize}&SearchText={searchText}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.TotalRecords);
        }

        public async Task<(User, string)> CreateUser(int clientId, User user)
        {
            var response = await _httpClient.PostJsonAsync<Response<User>>(
                $"/api/Users/{clientId}",
                user);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.Message);
        }

        public async Task<User> GetUser(int userId)
        {
            var response = await _httpClient.GetJsonAsync<Response<User>>(
                $"/api/Users/{userId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<(User, string)> UpdateUser(int userId, User user)
        {
            var response = await _httpClient.PutJsonAsync<Response<User>>(
                $"/api/Users/{userId}",
                user);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }
            return (response.Data, response.Message);
        }

        public async Task DeleteUser(int userId)
        {
            await _httpClient.DeleteAsync(
                $"/api/Users/{userId}");
        }

        public async Task<WebPhoneInfo> GetWebPhoneInfo(int userId)
        {
            var response = await _httpClient.GetJsonAsync<Response<WebPhoneInfo>>(
                $"/api/Users/WebPhoneInfo/{userId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<Response<List<LicenseType>>> GetLicenseTypesAsync()
            => await _httpClient.GetJsonAsync<Response<List<LicenseType>>>(UsersEndpoints.GetLicenseTypes());

        public async Task<(IEnumerable<Queue>, int)> GetQueues(int userId, int pageNumber, int pageSize, string searchText)
        {
            var response = await _httpClient.GetJsonAsync<PagedResponse<IEnumerable<Queue>>>(
                $"/api/Users/Queues/{userId}?PageNumber={pageNumber}&PageSize={pageSize}&SearchText={searchText}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.TotalRecords);
        }
    }
}
