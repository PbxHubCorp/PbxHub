using Microsoft.AspNetCore.Components;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Net.Http;
using PbxHub.Admin.App.Wrapped;
using PbxHub.Admin.App.Exceptions;
using PbxHub.Admin.App.Extensions;
using PbxHub.Admin.App.Routes;
using PbxHub.Common.AutoAttendant;
using PbxHub.Common.BlockNumber;
using PbxHub.Common.CallerIdPools;
using PbxHub.Common.CallFlows;
using PbxHub.Common.Clients;
using PbxHub.Common.NumberRoutes;
using PbxHub.Common.Queues;
using PbxHub.Common.Shared;
using PbxHub.Common.Sounds;
using PbxHub.Common.Users;

namespace PbxHub.Admin.App.Services
{
    public interface IClientsService
    {
        public Task<Response<List<Client>>> GetClientsAsync(int clientId);
        public Task<Response<Client>> CreateClientAsync(Client model);
        public Task<Response<Client>> GetClientAsync(int clientId);
        public Task<Response<Client>> UpdateClientAsync(int clientId, Client model);
        public Task<Response> DeleteClientAsync(int clientId);

        public Task<Response<List<User>>> GetUsersAsync(int clientId);
        public Task<Response<List<CallerIdPool>>> GetCallerIdPoolsAsync(int clientId);

        Task<(IEnumerable<Client>, int)> GetClients(int pageNumber, int pageSize, string searchText);
        Task<IEnumerable<Client>> GetClients();
        Task<(IEnumerable<Client>, int)> GetClients(int clientId, int pageNumber, int pageSize, string searchText);
        Task<IEnumerable<Client>> GetClients(int clientId);
        Task<(Client, string)> CreateClient(Client client);
        Task<Client> GetClient(int clientId);
        Task<(Client, string)> UpdateClient(int clientId, Client client);
        Task DeleteClient(int clientId);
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
        Task<(IEnumerable<SoundFile>, int)> GetSoundFiles(int clientId, int pageNumber, int pageSize, string searchText);
        Task<IEnumerable<User>> GetVoicemailUsers(int clientId);
        Task<IEnumerable<DestinationType>> GetDestinationTypes();
        Task<(IEnumerable<PbxTimeZone>, int)> GetTimeZones(int pageNumber, int pageSize, string searchText);
        Task<IEnumerable<PbxTimeZone>> GetTimeZones();
    }

    public class ClientsService : IClientsService
    {
        private readonly HttpClient _httpClient;

        public ClientsService(
            HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<Response<List<Client>>> GetClientsAsync(int clientId)
        {
            if (clientId == 0)
            {
                return await _httpClient.GetJsonAsync<Response<List<Client>>>(ClientsEndpoints.GetList());
            }
            else
            {
                return await _httpClient.GetJsonAsync<Response<List<Client>>>(ClientsEndpoints.GetList(clientId));
            }
        }

        public async Task<Response<Client>> CreateClientAsync(Client model)
            => await _httpClient.PostJsonAsync<Response<Client>>(ClientsEndpoints.Create(), model);

        public async Task<Response<Client>> GetClientAsync(int clientId)
            => await _httpClient.GetJsonAsync<Response<Client>>(ClientsEndpoints.Get(clientId));

        public async Task<Response<Client>> UpdateClientAsync(int clientId, Client model)
            => await _httpClient.PutJsonAsync<Response<Client>>(ClientsEndpoints.Get(clientId), model);

        public async Task<Response> DeleteClientAsync(int clientId)
            => await _httpClient
                .DeleteAsync(ClientsEndpoints.Get(clientId))
                .ToResponse();

        public async Task<Response<List<User>>> GetUsersAsync(int clientId)
            => await _httpClient.GetJsonAsync<Response<List<User>>>(ClientsEndpoints.GetUsers(clientId));

        public async Task<Response<List<CallerIdPool>>> GetCallerIdPoolsAsync(int clientId)
            => await _httpClient.GetJsonAsync<Response<List<CallerIdPool>>>(ClientsEndpoints.GetCallerIdPools(clientId));


        public async Task<(IEnumerable<Client>, int)> GetClients(int pageNumber, int pageSize, string searchText)
        {
            var response = await _httpClient.GetJsonAsync<PagedResponse<IEnumerable<Client>>>(
                $"/api/Clients?PageNumber={pageNumber}&PageSize={pageSize}&SearchText={searchText}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.TotalRecords);
        }

        public async Task<IEnumerable<Client>> GetClients()
        {
            var response = await _httpClient.GetJsonAsync<Response<IEnumerable<Client>>>(
                $"/api/Clients");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<(IEnumerable<Client>, int)> GetClients(int clientId, int pageNumber, int pageSize, string searchText)
        {
            var response = await _httpClient.GetJsonAsync<PagedResponse<IEnumerable<Client>>>(
                $"/api/Clients/Clients/{clientId}?PageNumber={pageNumber}&PageSize={pageSize}&SearchText={searchText}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.TotalRecords);
        }

        public async Task<IEnumerable<Client>> GetClients(int clientId)
        {
            var response = await _httpClient.GetJsonAsync<Response<IEnumerable<Client>>>(
                $"/api/Clients/Clients/{clientId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<(Client, string)> CreateClient(Client client)
        {
            var response = await _httpClient.PostJsonAsync<Response<Client>>(
                $"/api/Clients",
                client);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.Message);
        }

        public async Task<Client> GetClient(int clientId)
        {
            var response = await _httpClient.GetJsonAsync<Response<Client>>(
                $"/api/Clients/{clientId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<(Client, string)> UpdateClient(int clientId, Client client)
        {
            var response = await _httpClient.PutJsonAsync<Response<Client>>(
                $"/api/Clients/{clientId}",
                client);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }
            return (response.Data, response.Message);
        }

        public async Task DeleteClient(int clientId)
        {
            var message = await _httpClient.DeleteAsync(
                $"/api/Clients/{clientId}");

            Console.Write(message);
        }

        public async Task<(bool, string)> GetPermission(string email, string password)
        {
            var response = await _httpClient.GetJsonAsync<Response<bool>>(
                $"/api/Clients/Permission?Email={email}&Password={password}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.Message);
        }

        public async Task<(IEnumerable<AutoAttendant>, int)> GetAutoAttendants(int clientId, int pageNumber, int pageSize, string searchText)
        {
            var response = await _httpClient.GetJsonAsync<PagedResponse<IEnumerable<AutoAttendant>>>(
                $"/api/Clients/AutoAttendants/{clientId}?PageNumber={pageNumber}&PageSize={pageSize}&SearchText={searchText}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.TotalRecords);
        }

        public async Task<IEnumerable<AutoAttendant>> GetAutoAttendants(int clientId)
        {
            var response = await _httpClient.GetJsonAsync<Response<IEnumerable<AutoAttendant>>>(
                $"/api/Clients/AutoAttendants/{clientId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<(IEnumerable<BlockNumber>, int)> GetBlockNumbers(int clientId, int pageNumber, int pageSize, string searchText)
        {
            var response = await _httpClient.GetJsonAsync<PagedResponse<IEnumerable<BlockNumber>>>(
                $"/api/Clients/BlockNumbers/{clientId}?PageNumber={pageNumber}&PageSize={pageSize}&SearchText={searchText}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.TotalRecords);
        }

        public async Task<IEnumerable<BlockNumber>> GetBlockNumbers(int clientId)
        {
            var response = await _httpClient.GetJsonAsync<Response<IEnumerable<BlockNumber>>>(
                $"/api/Clients/BlockNumbers/{clientId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<(IEnumerable<CallerIdPool>, int)> GetCallerIdPools(int clientId, int pageNumber, int pageSize, string searchText)
        {
            var response = await _httpClient.GetJsonAsync<PagedResponse<IEnumerable<CallerIdPool>>>(
                $"/api/Clients/CallerIdPools/{clientId}?PageNumber={pageNumber}&PageSize={pageSize}&SearchText={searchText}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.TotalRecords);
        }

        public async Task<IEnumerable<CallerIdPool>> GetCallerIdPools(int clientId)
        {
            var response = await _httpClient.GetJsonAsync<Response<IEnumerable<CallerIdPool>>>(
                $"/api/Clients/CallerIdPools/{clientId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<(IEnumerable<CallFlow>, int)> GetCallFlows(int clientId, int pageNumber, int pageSize, string searchText)
        {
            var response = await _httpClient.GetJsonAsync<PagedResponse<IEnumerable<CallFlow>>>(
                $"/api/Clients/CallFlows/{clientId}?PageNumber={pageNumber}&PageSize={pageSize}&SearchText={searchText}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.TotalRecords);
        }

        public async Task<IEnumerable<CallFlow>> GetCallFlows(int clientId)
        {
            var response = await _httpClient.GetJsonAsync<Response<IEnumerable<CallFlow>>>(
                $"/api/Clients/CallFlows/{clientId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<(IEnumerable<NumberRoute>, int)> GetNumberRoutes(int clientId, int pageNumber, int pageSize, string searchText)
        {
            var response = await _httpClient.GetJsonAsync<PagedResponse<IEnumerable<NumberRoute>>>(
                $"/api/Clients/NumberRoutes/{clientId}?PageNumber={pageNumber}&PageSize={pageSize}&SearchText={searchText}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.TotalRecords);
        }

        public async Task<IEnumerable<NumberRoute>> GetNumberRoutes(int clientId)
        {
            var response = await _httpClient.GetJsonAsync<Response<IEnumerable<NumberRoute>>>(
                $"/api/Clients/NumberRoutes/{clientId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<(IEnumerable<Queue>, int)> GetQueues(int clientId, int pageNumber, int pageSize, string searchText)
        {
            var response = await _httpClient.GetJsonAsync<PagedResponse<IEnumerable<Queue>>>(
                $"/api/Clients/Queues/{clientId}?PageNumber={pageNumber}&PageSize={pageSize}&SearchText={searchText}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.TotalRecords);
        }

        public async Task<IEnumerable<Queue>> GetQueues(int clientId)
        {
            var response = await _httpClient.GetJsonAsync<Response<IEnumerable<Queue>>>(
                $"/api/Clients/Queues/{clientId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<(IEnumerable<User>, int)> GetUsers(int clientId, int pageNumber, int pageSize, string searchText)
        {
            var response = await _httpClient.GetJsonAsync<PagedResponse<IEnumerable<User>>>(
                $"/api/Clients/Users/{clientId}?PageNumber={pageNumber}&PageSize={pageSize}&SearchText={searchText}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }
            return (response.Data, response.TotalRecords);
        }

        public async Task<IEnumerable<User>> GetUsers(int clientId)
        {
            var response = await _httpClient.GetJsonAsync<Response<IEnumerable<User>>>(
                $"/api/Clients/Users/{clientId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }
            return response.Data;
        }

        public async Task<(IEnumerable<SoundFile>, int)> GetSoundFiles(int clientId, int pageNumber, int pageSize, string searchText)
        {
            var response = await _httpClient.GetJsonAsync<PagedResponse<IEnumerable<SoundFile>>>(
                $"/api/Clients/SoundFiles/{clientId}?PageNumber={pageNumber}&PageSize={pageSize}&SearchText={searchText}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.TotalRecords);
        }

        public async Task<IEnumerable<User>> GetVoicemailUsers(int clientId)
        {
            var response = await _httpClient.GetJsonAsync<Response<IEnumerable<User>>>(
                $"/api/Clients/VoicemailUsers/{clientId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }
            return response.Data;
        }

        public async Task<IEnumerable<DestinationType>> GetDestinationTypes()
        {
            var response = await _httpClient.GetJsonAsync<Response<IEnumerable<DestinationType>>>(
                $"/api/Clients/DestinationTypes");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }
            return response.Data;
        }

        public async Task<(IEnumerable<PbxTimeZone>, int)> GetTimeZones(int pageNumber, int pageSize, string searchText)
        {
            var response = await _httpClient.GetJsonAsync<PagedResponse<IEnumerable<PbxTimeZone>>>(
                $"/api/Clients/PbxTimeZones?PageNumber={pageNumber}&PageSize={pageSize}&SearchText={searchText}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }
            return (response.Data, response.TotalRecords);
        }

        public async Task<IEnumerable<PbxTimeZone>> GetTimeZones()
        {
            var response = await _httpClient.GetJsonAsync<Response<IEnumerable<PbxTimeZone>>>(
                $"/api/Clients/PbxTimeZones");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }
    }
}
