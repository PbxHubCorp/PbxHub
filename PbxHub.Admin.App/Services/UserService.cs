using System.Collections.Generic;
using Microsoft.AspNetCore.Components;
using System.Threading.Tasks;
using System.Net.Http;
using PbxHub.Common;

namespace PbxHub.Admin.App.Services
{
    public interface IUserService
    {
        Task<User> GetById(int userid);
        Task Update(int userid, User model);
        Task<User> Add(int clientId, User model);
        Task Delete(int userid);
    }

    public class UserService : IUserService
    {
        private readonly HttpClient _httpClient;

        public UserService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<User> GetById(int userid)
        {
            return await _httpClient.GetJsonAsync<User>($"/api/User/{userid}");
        }

        public async Task Update(int userid, User model)
        {
            await _httpClient.PutJsonAsync($"/api/User/{userid}", model);
        }

        public async Task<User> Add(int clientId, User model)
        {
            return await _httpClient.PostJsonAsync<User>($"/api/User/{clientId}", model);
        }

        public async Task Delete(int userid)
        {
            await _httpClient.DeleteAsync($"/api/User/{userid}");
        }
    }
}
