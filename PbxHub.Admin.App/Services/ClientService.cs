using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Net.Http;
using Microsoft.AspNetCore.Components;
using PbxHub.Admin.App.Wrapped;
using PbxHub.Admin.App.Exceptions;
using PbxHub.Common;
using Microsoft.Extensions.Configuration;

namespace PbxHub.Admin.App.Services
{
    public interface IClientService
    {
        void SetAuthToken(string authToken);
        Task<(IEnumerable<Client>, int)> GetList(int pageNumber, int pageSize, string searchText);
        Task<IEnumerable<Client>> GetList();
        Task<(IEnumerable<Client>, int)> GetClients(int clientId, int pageNumber, int pageSize, string searchText);
        Task<IEnumerable<Client>> GetClients(int clientId);
        Task<Client> Create(Client client);
        Task<Client> Get(int clientId);
        Task<Client> Update(int clientId, Client client);
        Task Delete(int clientId);
        Task<(bool, string)> GetPermission(string email, string password);
        Task<(IEnumerable<AutoAttendant>, int)> GetAutoAttendants(int clientId, int pageNumber, int pageSize, string searchText);
        Task<IEnumerable<AutoAttendant>> GetAutoAttendants(int clientId);
        Task<(IEnumerable<BlockNumber>, int)> GetBlockNumbers(int clientId, int pageNumber, int pageSize, string searchText);
        Task<IEnumerable<BlockNumber>> GetBlockNumbers(int clientId);
        Task<(IEnumerable<CallerIdPool>, int)> GetCallerIdPools(int clientId, int pageNumber, int pageSize, string searchText);
        Task<IEnumerable<CallerIdPool>> GetCallerIdPools(int clientId);
        Task<(IEnumerable<CallFlow>, int)> GetCallFlows(int clientId, int pageNumber, int pageSize, string searchText);
        Task<IEnumerable<CallFlow>> GetCallFlows(int clientId);
        Task<(IEnumerable<NumberRoute>, int)> GetNumberRoutes(int clientId, int pageNumber, int pageSize, string searchText);
        Task<IEnumerable<NumberRoute>> GetNumberRoutes(int clientId);
        Task<(IEnumerable<Queue>, int)> GetQueues(int clientId, int pageNumber, int pageSize, string searchText);
        Task<IEnumerable<Queue>> GetQueues(int clientId);
        Task<(IEnumerable<User>, int)> GetUsers(int clientId, int pageNumber, int pageSize, string searchText);
        Task<IEnumerable<User>> GetUsers(int clientId);
        Task<IEnumerable<User>> GetVoicemailUsers(int clientId);
        Task<IEnumerable<DestinationType>> GetDestinationTypes();
    }

    public class ClientService : IClientService
    {
        public string _authToken { get; set; }
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public ClientService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
            _httpClient.BaseAddress = new Uri(_configuration["apiUrl"]);
        }

        public void SetAuthToken(string authToken)
        {
            _authToken = authToken;
        }

        public async Task<(IEnumerable<Client>, int)> GetList(int pageNumber, int pageSize, string searchText)
        {
            var response = await _httpClient.GetJsonAsync<PagedResponse<IEnumerable<Client>>>(
                $"/api/Clients?PageNumber={pageNumber}&PageSize={pageSize}&SearchText={searchText}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.TotalRecords);
        }

        public async Task<IEnumerable<Client>> GetList()
        {
            /*var requestMessage = new HttpRequestMessage(HttpMethod.Get, $"/api/Clients");
            requestMessage.Headers.Add("Authorization", "Bearer " + _authToken);

            var response = await _httpClient.SendAsync(requestMessage);*/
            _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _authToken);
            var clients = await _httpClient.GetJsonAsync<Response<IEnumerable<Client>>>($"/api/Clients");

            /*var clients = await response.Content.ReadFromJsonAsync<Response<IEnumerable<Client>>>();*/

            if (!clients.Succeeded)
            {
                throw new ResponseException(clients.Error);
            }

            return clients.Data;
        }

        public async Task<(IEnumerable<Client>, int)> GetClients(int clientId, int pageNumber, int pageSize, string searchText)
        {
            var response = await _httpClient.GetJsonAsync<PagedResponse<IEnumerable<Client>>>($"/api/Clients/Clients/{clientId}?PageNumber={pageNumber}&PageSize={pageSize}&SearchText={searchText}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.TotalRecords);
        }

        public async Task<IEnumerable<Client>> GetClients(int clientId)
        {
            var response = await _httpClient.GetJsonAsync<Response<IEnumerable<Client>>>($"/api/Clients/Clients/{clientId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<Client> Create(Client client)
        {
            var response = await _httpClient.PostJsonAsync<Response<Client>>($"/api/Clients", client);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<Client> Get(int clientId)
        {
            var response = await _httpClient.GetJsonAsync<Response<Client>>($"/api/Clients/{clientId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<Client> Update(int clientId, Client client)
        {
            var response = await _httpClient.PutJsonAsync<Response<Client>>($"/api/Clients/{clientId}", client);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }
            return response.Data;
        } 

        public async Task Delete(int clientId)
        {
            var message = await _httpClient.DeleteAsync($"/api/Clients/{clientId}");

            Console.Write(message);
        }

        public async Task<(bool, string)> GetPermission(string email, string password)
        {
            var response = await _httpClient.GetJsonAsync<Response<bool>>($"/api/Clients/Permission?Email={email}&Password={password}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.Message);
        }

        public async Task<(IEnumerable<AutoAttendant>, int)> GetAutoAttendants(int clientId, int pageNumber, int pageSize, string searchText)
        {
            var response = await _httpClient.GetJsonAsync<PagedResponse<IEnumerable<AutoAttendant>>>($"/api/Clients/AutoAttendants/{clientId}?PageNumber={pageNumber}&PageSize={pageSize}&SearchText={searchText}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.TotalRecords);
        }

        public async Task<IEnumerable<AutoAttendant>> GetAutoAttendants(int clientId)
        {
            var response = await _httpClient.GetJsonAsync<Response<IEnumerable<AutoAttendant>>>($"/api/Clients/AutoAttendants/{clientId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<(IEnumerable<BlockNumber>, int)> GetBlockNumbers(int clientId, int pageNumber, int pageSize, string searchText)
        {
            var response = await _httpClient.GetJsonAsync<PagedResponse<IEnumerable<BlockNumber>>>($"/api/Clients/BlockNumbers/{clientId}?PageNumber={pageNumber}&PageSize={pageSize}&SearchText={searchText}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.TotalRecords);
        }

        public async Task<IEnumerable<BlockNumber>> GetBlockNumbers(int clientId)
        {
            var response = await _httpClient.GetJsonAsync<Response<IEnumerable<BlockNumber>>>($"/api/Clients/BlockNumbers/{clientId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<(IEnumerable<CallerIdPool>, int)> GetCallerIdPools(int clientId, int pageNumber, int pageSize, string searchText)
        {
            var response = await _httpClient.GetJsonAsync<PagedResponse<IEnumerable<CallerIdPool>>>($"/api/Clients/CallerIdPools/{clientId}?PageNumber={pageNumber}&PageSize={pageSize}&SearchText={searchText}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.TotalRecords);
        }

        public async Task<IEnumerable<CallerIdPool>> GetCallerIdPools(int clientId)
        {
            var response = await _httpClient.GetJsonAsync<Response<IEnumerable<CallerIdPool>>>($"/api/Clients/CallerIdPools/{clientId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<(IEnumerable<CallFlow>, int)> GetCallFlows(int clientId, int pageNumber, int pageSize, string searchText)
        {
            var response = await _httpClient.GetJsonAsync<PagedResponse<IEnumerable<CallFlow>>>($"/api/Clients/CallFlows/{clientId}?PageNumber={pageNumber}&PageSize={pageSize}&SearchText={searchText}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.TotalRecords);
        }

        public async Task<IEnumerable<CallFlow>> GetCallFlows(int clientId)
        {
            var response = await _httpClient.GetJsonAsync<Response<IEnumerable<CallFlow>>>($"/api/Clients/CallFlows/{clientId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<(IEnumerable<NumberRoute>, int)> GetNumberRoutes(int clientId, int pageNumber, int pageSize, string searchText)
        {
            var response = await _httpClient.GetJsonAsync<PagedResponse<IEnumerable<NumberRoute>>>($"/api/Clients/NumberRoutes/{clientId}?PageNumber={pageNumber}&PageSize={pageSize}&SearchText={searchText}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.TotalRecords);
        }

        public async Task<IEnumerable<NumberRoute>> GetNumberRoutes(int clientId)
        {
            var response = await _httpClient.GetJsonAsync<Response<IEnumerable<NumberRoute>>>($"/api/Clients/NumberRoutes/{clientId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<(IEnumerable<Queue>, int)> GetQueues(int clientId, int pageNumber, int pageSize, string searchText)
        {
            var response = await _httpClient.GetJsonAsync<PagedResponse<IEnumerable<Queue>>>($"/api/Clients/Queues/{clientId}?PageNumber={pageNumber}&PageSize={pageSize}&SearchText={searchText}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.TotalRecords);
        }

        public async Task<IEnumerable<Queue>> GetQueues(int clientId)
        {
            var response = await _httpClient.GetJsonAsync<Response<IEnumerable<Queue>>>($"/api/Clients/Queues/{clientId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<(IEnumerable<User>, int)> GetUsers(int clientId, int pageNumber, int pageSize, string searchText)
        {
            var response = await _httpClient.GetJsonAsync<PagedResponse<IEnumerable<User>>>($"/api/Clients/Users/{clientId}?PageNumber={pageNumber}&PageSize={pageSize}&SearchText={searchText}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }
            return (response.Data, response.TotalRecords);
        }

        public async Task<IEnumerable<User>> GetUsers(int clientId)
        {
            var response = await _httpClient.GetJsonAsync<Response<IEnumerable<User>>>($"/api/Clients/Users/{clientId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }
            return response.Data;
        }

        public async Task<IEnumerable<User>> GetVoicemailUsers(int clientId)
        {
            var response = await _httpClient.GetJsonAsync<Response<IEnumerable<User>>>($"/api/Clients/VoicemailUsers/{clientId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }
            return response.Data;
        }

        public async Task<IEnumerable<DestinationType>> GetDestinationTypes()
        {
            var response = await _httpClient.GetJsonAsync<Response<IEnumerable<DestinationType>>>($"/api/Clients/DestinationTypes");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }
            return response.Data;
        }
    }
}