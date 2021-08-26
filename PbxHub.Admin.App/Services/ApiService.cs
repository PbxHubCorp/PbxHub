using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Net.Http;
using System.Net.Http.Headers;
using Microsoft.AspNetCore.Components;
using PbxHub.Admin.App.Wrapped;
using PbxHub.Admin.App.Exceptions;
using PbxHub.Common;

namespace PbxHub.Admin.App.Services
{
    public interface IApiService
    {
        void SetAuthToken(string authToken);

        #region Client

        Task<(IEnumerable<Client>, int)> GetClients(int pageNumber, int pageSize, string searchText);
        Task<IEnumerable<Client>> GetClients();
        Task<(IEnumerable<Client>, int)> GetClients(int clientId, int pageNumber, int pageSize, string searchText);
        Task<IEnumerable<Client>> GetClients(int clientId);
        Task<Client> CreateClient(Client client);
        Task<Client> GetClient(int clientId);
        Task<Client> UpdateClient(int clientId, Client client);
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
        Task<IEnumerable<User>> GetVoicemailUsers(int clientId);
        Task<IEnumerable<DestinationType>> GetDestinationTypes();

        #endregion

        #region AutoAttendant

        Task<AutoAttendant> CreateAutoAttendant(int clientId, AutoAttendant autoAttendant);
        Task<AutoAttendant> GetAutoAttendant(int autoAttendantId);
        Task<AutoAttendant> UpdateAutoAttendant(int autoAttendantId, AutoAttendant autoAttendant);
        Task DeleteAutoAttendant(int autoAttendantId);
        Task<AutoAttendant> GetTemplateAutoAttendant(int clientId);
        Task<IEnumerable<PbxTimeZone>> GetTimeZones();

        #endregion

        #region User

        Task<User> CreateUser(int clientId, User user);
        Task<User> GetUser(int userId);
        Task<User> UpdateUser(int userId, User user);
        Task DeleteUser(int userId);
        Task<WebPhoneInfo> GetWebPhoneInfo(int userId);
        Task<IEnumerable<LicenseType>> GetLicenseTypes();

        #endregion

        #region Queue

        Task<Queue> CreateQueue(int clientId, Queue queue);
        Task<Queue> GetQueue(int queueId);
        Task<Queue> UpdateQueue(int queueId, Queue queue);
        Task DeleteQueue(int queueId);
        Task<IEnumerable<QueueType>> GetQueueTypes();
        Task<(IEnumerable<QueueMember>, int)> GetQueueMembers(int queueId, int pageNumber, int pageSize);
        Task<IEnumerable<QueueMember>> GetQueueMembers(int queueId);
        Task<IEnumerable<QueueMember>> AddQueueMembers(int queueId, User[] users);
        Task<IEnumerable<User>> GetEligibleQueueMembers(int queueId);
        Task<(IEnumerable<User>, int)> GetEligibleQueueMembers(int queueId, int pageNumber, int pageSize, string searchText);
        Task<QueueMember> UpdateQueueMember(int memberId, QueueMember queueMember);
        Task DeleteQueueMember(int memberId);
        Task<(IEnumerable<QueueSupervisor>, int)> GetQueueSupervisors(int queueId, int pageNumber, int pageSize);
        Task<IEnumerable<QueueSupervisor>> GetQueueSupervisors(int queueId);
        Task<IEnumerable<QueueSupervisor>> AddQueueSupervisors(int queueId, User[] users);
        Task<IEnumerable<User>> GetEligibleQueueSupervisors(int queueId);
        Task<(IEnumerable<User>, int)> GetEligibleQueueSupervisors(int queueId, int pageNumber, int pageSize, string searchText);
        Task DeleteQueueSupervisor(int supervisorId);

        #endregion

        #region CallerIdPool

        Task<CallerIdPool> CreateCallerIdPool(int clientId, CallerIdPool callerIdPool);
        Task<CallerIdPool> GetCallerIdPool(int poolId);
        Task<CallerIdPool> UpdateCallerIdPool(int poolId, CallerIdPool callerIdPool);
        Task DeleteCallerIdPool(int poolId);
        Task<IEnumerable<PoolType>> GetCallerIdPoolTypes();

        #endregion
    }
    public class ApiService : IApiService
    {
        private readonly HttpClient _httpClient;

        public ApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }
        public void SetAuthToken(string authToken)
        {
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", authToken);
        }

        #region Client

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

        public async Task<Client> CreateClient(Client client)
        {
            var response = await _httpClient.PostJsonAsync<Response<Client>>(
                $"/api/Clients",
                client);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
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

        public async Task<Client> UpdateClient(int clientId, Client client)
        {
            var response = await _httpClient.PutJsonAsync<Response<Client>>(
                $"/api/Clients/{clientId}",
                client);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }
            return response.Data;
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

        #endregion

        #region AutoAttendant

        public async Task<AutoAttendant> CreateAutoAttendant(int clientId, AutoAttendant autoAttendant)
        {
            var response = await _httpClient.PostJsonAsync<Response<AutoAttendant>>(
                $"/api/AutoAttendants/{clientId}",
                autoAttendant);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<AutoAttendant> GetAutoAttendant(int autoAttendantId)
        {
            var response = await _httpClient.GetJsonAsync<Response<AutoAttendant>>(
                $"/api/AutoAttendants/{autoAttendantId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<AutoAttendant> UpdateAutoAttendant(int autoAttendantId, AutoAttendant autoAttendant)
        {
            var response = await _httpClient.PutJsonAsync<Response<AutoAttendant>>(
                $"/api/AutoAttendants/{autoAttendantId}",
                autoAttendant);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task DeleteAutoAttendant(int autoAttendantId)
        {
            await _httpClient.DeleteAsync(
                $"/api/AutoAttendants/{autoAttendantId}");
        }

        public async Task<AutoAttendant> GetTemplateAutoAttendant(int clientId)
        {
            var response = await _httpClient.GetJsonAsync<Response<AutoAttendant>>(
                $"/api/AutoAttendants/Template/{clientId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<IEnumerable<PbxTimeZone>> GetTimeZones()
        {
            var response = await _httpClient.GetJsonAsync<Response<IEnumerable<PbxTimeZone>>>(
                $"/api/AutoAttendants/Timezones");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        #endregion

        #region User

        public async Task<User> CreateUser(int clientId, User user)
        {
            var response = await _httpClient.PostJsonAsync<Response<User>>(
                $"/api/Users/{clientId}",
                user);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<User> GetUser(int userId)
        {
            var response = await _httpClient.GetJsonAsync<Response<User>>(
                $"/api/Users/{userId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<User> UpdateUser(int userId, User user)
        {
            var response = await _httpClient.PutJsonAsync<Response<User>>(
                $"/api/Users/{userId}",
                user);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }
            return response.Data;
        }

        public async Task DeleteUser(int userId)
        {
            await _httpClient.DeleteAsync(
                $"/api/Users/{userId}");
        }

        public async Task<WebPhoneInfo> GetWebPhoneInfo(int userId)
        {
            var response = await _httpClient.GetJsonAsync<Response<WebPhoneInfo>>(
                $"/api/Users/WebPhoneInfo/{userId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<IEnumerable<LicenseType>> GetLicenseTypes()
        {
            var response = await _httpClient.GetJsonAsync<Response<IEnumerable<LicenseType>>>(
                $"/api/Users/LicenseTypes");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        #endregion

        #region Queue

        public async Task<Queue> CreateQueue(int clientId, Queue queue)
        {
            var response = await _httpClient.PostJsonAsync<Response<Queue>>(
                $"/api/Queues/{clientId}",
                queue);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<Queue> GetQueue(int queueId)
        {
            var response = await _httpClient.GetJsonAsync<Response<Queue>>(
                $"/api/Queues/{queueId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<Queue> UpdateQueue(int queueId, Queue queue)
        {
            var response = await _httpClient.PutJsonAsync<Response<Queue>>(
                $"/api/Queues/{queueId}",
                queue);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task DeleteQueue(int queueId)
        {
            await _httpClient.DeleteAsync(
                $"/api/Queues/{queueId}");
        }

        public async Task<IEnumerable<QueueType>> GetQueueTypes()
        {
            var response = await _httpClient.GetJsonAsync<Response<IEnumerable<QueueType>>>(
                $"/api/Queues/QueueTypes");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<(IEnumerable<QueueMember>, int)> GetQueueMembers(int queueId, int pageNumber, int pageSize)
        {
            var response = await _httpClient.GetJsonAsync<PagedResponse<IEnumerable<QueueMember>>>(
                $"/api/Queues/Members/{queueId}?PageNumber={pageNumber}&PageSize={pageSize}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.TotalRecords);
        }

        public async Task<IEnumerable<QueueMember>> GetQueueMembers(int queueId)
        {
            var response = await _httpClient.GetJsonAsync<Response<IEnumerable<QueueMember>>>(
                $"/api/Queues/Members/{queueId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }
            return response.Data;
        }

        public async Task<IEnumerable<QueueMember>> AddQueueMembers(int queueId, User[] users)
        {
            var response = await _httpClient.PostJsonAsync<Response<IEnumerable<QueueMember>>>(
                $"/api/Queues/Members/{queueId}", users);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }
            return response.Data;
        }

        public async Task<IEnumerable<User>> GetEligibleQueueMembers(int queueId)
        {
            var response = await _httpClient.GetJsonAsync<Response<IEnumerable<User>>>(
                $"/api/Queues/EligibleMembers/{queueId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<(IEnumerable<User>, int)> GetEligibleQueueMembers(int queueId, int pageNumber, int pageSize, string searchText)
        {
            var response = await _httpClient.GetJsonAsync<PagedResponse<IEnumerable<User>>>(
                $"/api/Queues/EligibleMembers/{queueId}?PageNumber={pageNumber}&PageSize={pageSize}&SearchText={searchText}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.TotalRecords);
        }

        public async Task<QueueMember> UpdateQueueMember(int memberId, QueueMember queueMember)
        {
            var response = await _httpClient.PutJsonAsync<Response<QueueMember>>(
                $"/api/QueueMembers/{memberId}",
                queueMember);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task DeleteQueueMember(int memberId)
        {
            await _httpClient.DeleteAsync(
                $"/api/Queues/Members/{memberId}");
        }

        public async Task<(IEnumerable<QueueSupervisor>, int)> GetQueueSupervisors(int queueId, int pageNumber, int pageSize)
        {
            var response = await _httpClient.GetJsonAsync<PagedResponse<IEnumerable<QueueSupervisor>>>(
                $"/api/Queues/Supervisors/{queueId}?PageNumber={pageNumber}&PageSize={pageSize}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.TotalRecords);
        }

        public async Task<IEnumerable<QueueSupervisor>> GetQueueSupervisors(int queueId)
        {
            var response = await _httpClient.GetJsonAsync<Response<IEnumerable<QueueSupervisor>>>(
                $"/api/Queues/Supervisors/{queueId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<IEnumerable<QueueSupervisor>> AddQueueSupervisors(int queueId, User[] users)
        {
            var response = await _httpClient.PostJsonAsync<Response<IEnumerable<QueueSupervisor>>>(
                $"/api/Queues/Supervisors/{queueId}", users);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }
            return response.Data;
        }

        public async Task<IEnumerable<User>> GetEligibleQueueSupervisors(int queueId)
        {
            var response = await _httpClient.GetJsonAsync<Response<IEnumerable<User>>>(
                $"/api/Queues/EligibleSupervisors/{queueId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }
            return response.Data;
        }

        public async Task<(IEnumerable<User>, int)> GetEligibleQueueSupervisors(int queueId, int pageNumber, int pageSize, string searchText)
        {
            var response = await _httpClient.GetJsonAsync<PagedResponse<IEnumerable<User>>>(
                $"/api/Queues/EligibleSupervisors/{queueId}?PageNumber={pageNumber}&PageSize={pageSize}&SearchText={searchText}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.TotalRecords);
        }

        public async Task DeleteQueueSupervisor(int supervisorId)
        {
            await _httpClient.DeleteAsync(
                $"/api/Queues/Supervisors/{supervisorId}");
        }

        #endregion

        #region CallerIdPool

        public async Task<CallerIdPool> CreateCallerIdPool(int clientId, CallerIdPool callerIdPool)
        {
            var response = await _httpClient.PostJsonAsync<Response<CallerIdPool>>(
                $"/api/CallerIdPools/{clientId}",
                callerIdPool);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<CallerIdPool> GetCallerIdPool(int poolId)
        {
            var response = await _httpClient.GetJsonAsync<Response<CallerIdPool>>(
                $"/api/CallerIdPools/{poolId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<CallerIdPool> UpdateCallerIdPool(int poolId, CallerIdPool callerIdPool)
        {
            var response = await _httpClient.PutJsonAsync<Response<CallerIdPool>>(
                $"/api/CallerIdPools/{poolId}",
                callerIdPool);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task DeleteCallerIdPool(int poolId)
        {
            await _httpClient.DeleteAsync(
                $"/api/CallerIdPools/{poolId}");
        }

        public async Task<IEnumerable<PoolType>> GetCallerIdPoolTypes()
        {
            var response = await _httpClient.GetJsonAsync<Response<IEnumerable<PoolType>>>(
                $"/api/CallerIdPools/CallerIdPoolTypes");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        #endregion
    }
}
