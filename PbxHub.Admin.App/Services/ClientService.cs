using System.Collections.Generic;
using Microsoft.AspNetCore.Components;
using System.Threading.Tasks;
using System.Net.Http;
using PbxHub.Common;

namespace PbxHub.Admin.App.Services
{
    public interface IClientService
    {
        Task<IEnumerable<User>> GetUsers(int clientId);
        Task<IEnumerable<Queue>> GetQueues(int clientId);
        Task<IEnumerable<NumberRoute>> GetNumberRoutes(int clientId);
        Task<IEnumerable<AutoAttendant>> GetAutoAttendants(int clientId);
        Task<IEnumerable<Client>> GetAll();
        Task<Client> CreateClient(Client client);
        Task<Client> GetById(int clientId);
        Task Update(int clientId, Client client);
        Task Delete(int clientId);
        Task<IEnumerable<DestinationType>> GetDestinationTypes(int clientId);
        Task<IEnumerable<Client>> GetClients(int clientId);
        Task<IEnumerable<User>> GetVoicemailUsers(int clientId);
    }

    public class ClientService : IClientService
    {
        private readonly HttpClient HttpClient;

        public ClientService(HttpClient httpClient)
        {
            HttpClient = httpClient;
        }

        public async Task<IEnumerable<User>> GetUsers(int clientId)
        {
            return await HttpClient.GetJsonAsync<User[]>($"/api/Client/GetUsers/{clientId}");
        }

        public async Task<IEnumerable<Queue>> GetQueues(int clientId)
        {
            return await HttpClient.GetJsonAsync<Queue[]>($"/api/Client/GetQueues/{clientId}");
        }

        public async Task<IEnumerable<NumberRoute>> GetNumberRoutes(int clientId)
        {
            return await HttpClient.GetJsonAsync<NumberRoute[]>($"/api/Client/GetNumberRoutes/{clientId}");
        }

        public async Task<IEnumerable<AutoAttendant>> GetAutoAttendants(int clientId)
        {
            return await HttpClient.GetJsonAsync<AutoAttendant[]>($"/api/Client/GetAutoAttendants/{clientId}");
        }

        public async Task<IEnumerable<Client>> GetAll()
        {
            return await HttpClient.GetJsonAsync<Client[]>("/api/Client");
        }

        public async Task<Client> CreateClient(Client client)
        {
            return await HttpClient.PostJsonAsync<Client>($"/api/Client", client);
        }

        public async Task<Client> GetById(int clientId)
        {
            return await HttpClient.GetJsonAsync<Client>($"/api/Client/{clientId}");
        }

        public async Task Update(int clientId, Client client)
        {
            await HttpClient.PutJsonAsync($"/api/Client/{clientId}", client);
        }

        public async Task Delete(int clientId)
        {
            await HttpClient.DeleteAsync($"/api/Client/{clientId}");
        }

        public async Task<IEnumerable<DestinationType>> GetDestinationTypes(int clientId)
        {
            return await HttpClient.GetJsonAsync<DestinationType[]>($"/api/Client/GetDestinationTypes/{clientId}");
        }

        public async Task<IEnumerable<Client>> GetClients(int clientId)
        {
            return await HttpClient.GetJsonAsync<Client[]>($"/api/Client/GetClients/{clientId}");
        }

        public async Task<IEnumerable<User>> GetVoicemailUsers(int clientId)
        {
            return await HttpClient.GetJsonAsync<User[]>($"/api/Client/GetVoicemailUsers/{clientId}");
        }
    }
}