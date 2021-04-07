using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.AspNetCore.Components;
using System.Threading.Tasks;
using PbxHub.Admin.App.Models;
using System.Net.Http;

namespace PbxHub.Admin.App.Services
{
    public interface IClientService
    {
        Client Client { get; }
        Task<IEnumerable<Client>> GetAll();
        /*Task<Client> GetById(string id);
        Task Update(string id);
        Task Delete(string id);*/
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

        /*public async Task<Client> GetById(string id)
        {
        }

        public async Task Update(string id)
        {
            
        }

        public async Task Delete(string id)
        {
            
        }*/
    }
}
