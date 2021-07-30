using System.Collections.Generic;
using Microsoft.AspNetCore.Components;
using System.Threading.Tasks;
using System.Net.Http;
using PbxHub.Common;

namespace PbxHub.Admin.App.Services
{
    public interface IClientService
    {
        Task<IEnumerable<Client>> GetList();
        Task<IEnumerable<Client>> GetClients(int clientId);
        Task<Client> Create(Client client);
        Task<Client> Get(int clientId);
        Task Update(int clientId, Client client);
        Task Delete(int clientId);
        Task<IEnumerable<AutoAttendant>> GetAutoAttendants(int clientId);
        Task<IEnumerable<CallerIdPool>> GetCallerIdPools(int clientId);
        Task<IEnumerable<CallFlow>> GetCallFlows(int clientId);
        Task<IEnumerable<NumberRoute>> GetNumberRoutes(int clientId);
        Task<IEnumerable<Queue>> GetQueues(int clientId);
        Task<IEnumerable<User>> GetUsers(int clientId);
        Task<IEnumerable<User>> GetVoicemailUsers(int clientId);
        Task<IEnumerable<DestinationType>> GetDestinationTypes(int clientId);
    }

    public class ClientService : IClientService
    {
        private readonly HttpClient HttpClient;

        public ClientService(HttpClient httpClient)
        {
            HttpClient = httpClient;
        }

        public async Task<IEnumerable<Client>> GetList()
        {
            return await HttpClient.GetJsonAsync<Client[]>("/api/Clients");
        }

        public async Task<IEnumerable<Client>> GetClients(int clientId)
        {
            return await HttpClient.GetJsonAsync<Client[]>($"/api/Clients/Clients/{clientId}");
        }

        public async Task<Client> Create(Client client)
        {
            return await HttpClient.PostJsonAsync<Client>($"/api/Clients", client);
        }

        public async Task<Client> Get(int clientId)
        {
            return await HttpClient.GetJsonAsync<Client>($"/api/Clients/{clientId}");
        }

        public async Task Update(int clientId, Client client)
        {
            await HttpClient.PutJsonAsync($"/api/Clients/{clientId}", client);
        }

        public async Task Delete(int clientId)
        {
            await HttpClient.DeleteAsync($"/api/Clients/{clientId}");
        }

        public async Task<IEnumerable<AutoAttendant>> GetAutoAttendants(int clientId)
        {
            return await HttpClient.GetJsonAsync<AutoAttendant[]>($"/api/Clients/AutoAttendants/{clientId}");
        }

        public async Task<IEnumerable<CallerIdPool>> GetCallerIdPools(int clientId)
        {
            return await HttpClient.GetJsonAsync<CallerIdPool[]>($"/api/Clients/CallerIdPools/{clientId}");
        }

        public async Task<IEnumerable<CallFlow>> GetCallFlows(int clientId)
        {
            return await HttpClient.GetJsonAsync<CallFlow[]>($"/api/Clients/CallFlows/{clientId}");
        }

        public async Task<IEnumerable<NumberRoute>> GetNumberRoutes(int clientId)
        {
            return await HttpClient.GetJsonAsync<NumberRoute[]>($"/api/Clients/NumberRoutes/{clientId}");
        }

        public async Task<IEnumerable<Queue>> GetQueues(int clientId)
        {
            return await HttpClient.GetJsonAsync<Queue[]>($"/api/Clients/Queues/{clientId}");
        }

        public async Task<IEnumerable<User>> GetUsers(int clientId)
        {
            return await HttpClient.GetJsonAsync<User[]>($"/api/Clients/Users/{clientId}");
        }

        public async Task<IEnumerable<User>> GetVoicemailUsers(int clientId)
        {
            return await HttpClient.GetJsonAsync<User[]>($"/api/Clients/VoicemailUsers/{clientId}");
        }

        public async Task<IEnumerable<DestinationType>> GetDestinationTypes(int clientId)
        {
            return await HttpClient.GetJsonAsync<DestinationType[]>($"/api/Clients/DestinationTypes/{clientId}");
        }
    }
}