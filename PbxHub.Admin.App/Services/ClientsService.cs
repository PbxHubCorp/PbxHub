using Microsoft.AspNetCore.Components;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Net.Http;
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
using PbxHub.Shared;
using PbxHub.Shared.Wrappers;

namespace PbxHub.Admin.App.Services
{
    public interface IClientsService
    {
        public Task<PagedResponse<List<Client>>> GetClientsAsync(
            int clientId, ListParameters param);

        public Task<Response<Client>> CreateClientAsync(
            Client model);

        public Task<Response<Client>> GetClientAsync(
            int clientId);

        public Task<Response<Client>> UpdateClientAsync(
            int clientId, Client model);

        public Task<Response> DeleteClientAsync(
            int clientId);

        public Task<Response<bool>> GetPermissionAsync(
            string email, string password);

        public Task<PagedResponse<List<AutoAttendant>>> GetAutoAttendantsAsync(
            int clientId, ListParameters param);

        public Task<PagedResponse<List<BlockNumber>>> GetBlockNumbersAsync(
            int clientId, ListParameters param);

        public Task<PagedResponse<List<CallerIdPool>>> GetCallerIdPoolsAsync(
            int clientId, ListParameters param);

        public Task<PagedResponse<List<CallFlow>>> GetCallFlowsAsync(
            int clientId, ListParameters param);

        public Task<PagedResponse<List<NumberRoute>>> GetNumberRoutesAsync(
            int clientId, ListParameters param);

        public Task<PagedResponse<List<Queue>>> GetQueuesAsync(
            int clientId, ListParameters param);

        public Task<PagedResponse<List<User>>> GetUsersAsync(
            int clientId, ListParameters param);

        public Task<PagedResponse<List<SoundFile>>> GetSoundFilesAsync(
            int clientId, ListParameters param);

        public Task<Response<List<User>>> GetVoicemailUsersAsync(
            int clientId);

        public Task<Response<List<DestinationType>>> GetDestinationTypesAsync();

        public Task<PagedResponse<List<PbxTimeZone>>> GetTimeZonesAsync(
            ListParameters param);

        public Task<Response<List<PbxTimeZone>>> GetTimeZonesAsync();

        public Task<Response<bool>> CheckForTts(int clientId);
    }

    public class ClientsService : IClientsService
    {
        private readonly HttpClient _httpClient;

        public ClientsService(
            HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<PagedResponse<List<Client>>> GetClientsAsync(
            int clientId, ListParameters param)
            => clientId == 0
                ? await _httpClient.GetJsonAsync<PagedResponse<List<Client>>>(
                    ClientsEndpoints.GetList(param))
                : await _httpClient.GetJsonAsync<PagedResponse<List<Client>>>(
                    ClientsEndpoints.GetList(clientId, param));

        public async Task<Response<Client>> CreateClientAsync(
            Client model)
            => await _httpClient.PostJsonAsync<Response<Client>>(
                ClientsEndpoints.Create(), model);

        public async Task<Response<Client>> GetClientAsync(
            int clientId)
            => await _httpClient.GetJsonAsync<Response<Client>>(
                ClientsEndpoints.Get(clientId));

        public async Task<Response<Client>> UpdateClientAsync(
            int clientId, Client model)
            => await _httpClient.PutJsonAsync<Response<Client>>(
                ClientsEndpoints.Update(clientId), model);

        public async Task<Response> DeleteClientAsync(
            int clientId)
            => await _httpClient
                .DeleteAsync(ClientsEndpoints.Delete(clientId))
                .ToResponse();

        public async Task<Response<bool>> GetPermissionAsync(
            string email, string password)
            => await _httpClient.GetJsonAsync<Response<bool>>(
                ClientsEndpoints.GetPermission(email, password));

        public async Task<PagedResponse<List<AutoAttendant>>> GetAutoAttendantsAsync(
            int clientId, ListParameters param)
            => await _httpClient.GetJsonAsync<PagedResponse<List<AutoAttendant>>>(
                ClientsEndpoints.GetAutoAttendants(clientId, param));

        public async Task<PagedResponse<List<BlockNumber>>> GetBlockNumbersAsync(
            int clientId, ListParameters param)
            => await _httpClient.GetJsonAsync<PagedResponse<List<BlockNumber>>>(
                ClientsEndpoints.GetBlockNumbers(clientId, param));

        public async Task<PagedResponse<List<CallerIdPool>>> GetCallerIdPoolsAsync(
            int clientId, ListParameters param)
            => await _httpClient.GetJsonAsync<PagedResponse<List<CallerIdPool>>>(
                ClientsEndpoints.GetCallerIdPools(clientId, param));

        public async Task<PagedResponse<List<CallFlow>>> GetCallFlowsAsync(
            int clientId, ListParameters param)
            => await _httpClient.GetJsonAsync<PagedResponse<List<CallFlow>>>(
                ClientsEndpoints.GetCallFlows(clientId, param));

        public async Task<PagedResponse<List<NumberRoute>>> GetNumberRoutesAsync(
            int clientId, ListParameters param)
            => await _httpClient.GetJsonAsync<PagedResponse<List<NumberRoute>>>(
                ClientsEndpoints.GetNumberRoutes(clientId, param));

        public async Task<PagedResponse<List<Queue>>> GetQueuesAsync(
            int clientId, ListParameters param)
            => await _httpClient.GetJsonAsync<PagedResponse<List<Queue>>>(
                ClientsEndpoints.GetQueues(clientId, param));

        public async Task<PagedResponse<List<User>>> GetUsersAsync(
            int clientId, ListParameters param)
            => await _httpClient.GetJsonAsync<PagedResponse<List<User>>>(
                ClientsEndpoints.GetUsers(clientId, param));

        public async Task<PagedResponse<List<SoundFile>>> GetSoundFilesAsync(
            int clientId, ListParameters param)
            => await _httpClient.GetJsonAsync<PagedResponse<List<SoundFile>>>(
                ClientsEndpoints.GetSoundFiles(clientId, param));

        public async Task<Response<List<User>>> GetVoicemailUsersAsync(
            int clientId)
            => await _httpClient.GetJsonAsync<Response<List<User>>>(
                ClientsEndpoints.GetVoicemailUsers(clientId));

        public async Task<Response<List<DestinationType>>> GetDestinationTypesAsync()
            => await _httpClient.GetJsonAsync<Response<List<DestinationType>>>(
                ClientsEndpoints.GetDestinationTypes());

        public async Task<PagedResponse<List<PbxTimeZone>>> GetTimeZonesAsync(
            ListParameters param)
            => await _httpClient.GetJsonAsync<PagedResponse<List<PbxTimeZone>>>(
                ClientsEndpoints.GetPbxTimeZones(param));

        public async Task<Response<List<PbxTimeZone>>> GetTimeZonesAsync()
            => await _httpClient.GetJsonAsync<Response<List<PbxTimeZone>>>(ClientsEndpoints.GetPbxTimeZones(null));

        public async Task<Response<bool>> CheckForTts(int clientId)
             => await _httpClient.GetJsonAsync<Response<bool>>(ClientsEndpoints.CheckForTts(clientId));
    }
}
