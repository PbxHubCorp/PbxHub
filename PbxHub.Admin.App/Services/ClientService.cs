using System.Collections.Generic;
using Microsoft.AspNetCore.Components;
using System.Threading.Tasks;
using System.Net.Http;
using PbxHub.Common;

namespace PbxHub.Admin.App.Services
{
    public interface IClientService
    {
        Task<IEnumerable<Client>> GetAll();
        Task<Client> GetById(int id);
        Task<IEnumerable<User>> GetUsersByClientId(int id);
        Task<IEnumerable<PhoneNumber>> GetPhoneNumbersByClientId(int id);
        Task Update(int id, Client model);
        Task Delete(int id);
        Task<Client> Add(Client model);
        Task<User> AddUser(int clientId, User user);
    }

    public class ClientService : IClientService
    {
        private readonly HttpClient _httpClient;

        public ClientService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }
        
        public async Task<IEnumerable<Client>> GetAll()
        {            
            return await _httpClient.GetJsonAsync<Client[]>("/api/Client");
        }

        public async Task<Client> GetById(int id)
        {
            return await _httpClient.GetJsonAsync<Client>($"/api/Client/{id}");
        }

        public async Task<IEnumerable<User>> GetUsersByClientId(int id)
        {
            return await _httpClient.GetJsonAsync<User[]>($"/api/Client/GetUsers/{id}");
        }

        public async Task<IEnumerable<PhoneNumber>> GetPhoneNumbersByClientId(int id)
        {
            return await _httpClient.GetJsonAsync<PhoneNumber[]>($"/api/Client/GetPhoneNumbers/{id}");
        }

        public async Task Update(int id, Client model)
        {
            await _httpClient.PutJsonAsync($"/api/Client/{id}", model);
        }

        public async Task Delete(int id)
        {
            await _httpClient.DeleteAsync($"/api/Client/{id}");
        }

        public async Task<Client> Add(Client model)
        {
            return await _httpClient.PostJsonAsync<Client>($"/api/Client", model);
        }

        public async Task<User> AddUser(int clientId, User user)
        {
            return await _httpClient.PostJsonAsync<User>($"/api/Client/AddUser/{clientId}", user);
        }
    }
}
