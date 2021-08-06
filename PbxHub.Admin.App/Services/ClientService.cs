using Microsoft.AspNetCore.Components;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Net.Http;
using PbxHub.Admin.App.Wrapped;
using PbxHub.Admin.App.Exceptions;
using PbxHub.Common;

namespace PbxHub.Admin.App.Services
{
    public interface IClientService
    {
        Task<IEnumerable<Client>> GetList();
        Task<IEnumerable<Client>> GetClients(int clientId);
        Task<Client> Create(Client client);
        Task<Client> Get(int clientId);
        Task<Client> Update(int clientId, Client client);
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
            var response = await HttpClient.GetJsonAsync<Response<IEnumerable<Client>>>("/api/Clients");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<IEnumerable<Client>> GetClients(int clientId)
        {
            var response = await HttpClient.GetJsonAsync<Response<IEnumerable<Client>>>($"/api/Clients/Clients/{clientId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<Client> Create(Client client)
        {
            var response = await HttpClient.PostJsonAsync<Response<Client>>($"/api/Clients", client);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<Client> Get(int clientId)
        {
            var response = await HttpClient.GetJsonAsync<Response<Client>>($"/api/Clients/{clientId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<Client> Update(int clientId, Client client)
        {
            var response = await HttpClient.PutJsonAsync<Response<Client>>($"/api/Clients/{clientId}", client);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }
            return response.Data;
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
            var response = await HttpClient.GetJsonAsync<Response<IEnumerable<User>>>($"/api/Clients/VoicemailUsers/{clientId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }
            return response.Data;        }

        public async Task<IEnumerable<DestinationType>> GetDestinationTypes(int clientId)
        {
            var response = await HttpClient.GetJsonAsync<Response<IEnumerable<DestinationType>>>($"/api/Clients/DestinationTypes/{clientId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }
            return response.Data;        }
    }
}