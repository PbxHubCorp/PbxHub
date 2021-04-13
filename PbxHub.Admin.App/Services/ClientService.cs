using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.AspNetCore.Components;
using System.Threading.Tasks;
using PbxHub.Admin.App.Models;
using System.Net.Http;
using PbxHub.Common;

namespace PbxHub.Admin.App.Services
{
    public interface IClientService
    {
        Client Client { get; }
        Task<IEnumerable<Client>> GetAll();
        Task<Client> GetById(int id);
        Task<IEnumerable<User>> GetUsersByClientId(int id);
        Task Update(int id, EditClient model);
        Task Delete(int id);
    }

    public class ClientService : IClientService
    {
        private readonly HttpClient _httpClient;

        public Client Client { get; private set; }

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

        public async Task Update(int id, EditClient model)
        {
            await _httpClient.PutJsonAsync($"/api/Client/{id}", model);
        }

        public async Task Delete(int id)
        {
            await _httpClient.DeleteAsync($"/api/Client/{id}");
        }
    }
}
