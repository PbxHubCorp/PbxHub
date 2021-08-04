using System.Collections.Generic;
using Microsoft.AspNetCore.Components;
using System.Threading.Tasks;
using System.Net.Http;
using PbxHub.Admin.App.Wrapped;
using PbxHub.Common;

namespace PbxHub.Admin.App.Services
{
    public interface IClientService
    {
        Task<Response<IEnumerable<Client>>> GetList();
        Task<Response<IEnumerable<Client>>> GetClients(int clientId);
        Task<Response<Client>> Create(Client client);
        Task<Response<Client>> Get(int clientId);
        Task<Response<Client>> Update(int clientId, Client client);
        Task Delete(int clientId);
        Task<IEnumerable<AutoAttendant>> GetAutoAttendants(int clientId);
        Task<IEnumerable<CallerIdPool>> GetCallerIdPools(int clientId);
        Task<IEnumerable<CallFlow>> GetCallFlows(int clientId);
        Task<IEnumerable<NumberRoute>> GetNumberRoutes(int clientId);
        Task<IEnumerable<Queue>> GetQueues(int clientId);
        Task<IEnumerable<User>> GetUsers(int clientId);
        Task<Response<IEnumerable<User>>> GetVoicemailUsers(int clientId);
        Task<Response<IEnumerable<DestinationType>>> GetDestinationTypes(int clientId);
    }

    public class ClientService : IClientService
    {
        private readonly HttpClient HttpClient;

        public ClientService(HttpClient httpClient)
        {
            HttpClient = httpClient;
        }

        public async Task<Response<IEnumerable<Client>>> GetList()
        {
            return await HttpClient.GetJsonAsync<Response<IEnumerable<Client>>>("/api/Clients");
        }

        public async Task<Response<IEnumerable<Client>>> GetClients(int clientId)
        {
            return await HttpClient.GetJsonAsync<Response<IEnumerable<Client>>>($"/api/Clients/Clients/{clientId}");
        }

        public async Task<Response<Client>> Create(Client client)
        {
            return await HttpClient.PostJsonAsync<Response<Client>>($"/api/Clients", client);
        }

        public async Task<Response<Client>> Get(int clientId)
        {
            return await HttpClient.GetJsonAsync<Response<Client>>($"/api/Clients/{clientId}");
        }

        public async Task<Response<Client>> Update(int clientId, Client client)
        {
            return await HttpClient.PutJsonAsync<Response<Client>>($"/api/Clients/{clientId}", client);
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

        public async Task<Response<IEnumerable<User>>> GetVoicemailUsers(int clientId)
        {
            return await HttpClient.GetJsonAsync<Response<IEnumerable<User>>>($"/api/Clients/VoicemailUsers/{clientId}");
        }

        public async Task<Response<IEnumerable<DestinationType>>> GetDestinationTypes(int clientId)
        {
            return await HttpClient.GetJsonAsync<Response<IEnumerable<DestinationType>>>($"/api/Clients/DestinationTypes/{clientId}");
        }
    }
}