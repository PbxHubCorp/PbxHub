using Microsoft.AspNetCore.Components;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Net.Http;
using PbxHub.Admin.App.Wrapped;
using PbxHub.Admin.App.Exceptions;
using PbxHub.Common.Queues;
using PbxHub.Common.Users;

namespace PbxHub.Admin.App.Services
{
    public interface IQueuesService
    {
        #region Queue

        Task<(Queue, string)> CreateQueue(int clientId, Queue queue);
        Task<Queue> GetQueue(int queueId);
        Task<(Queue, string)> UpdateQueue(int queueId, Queue queue);
        Task DeleteQueue(int queueId);
        Task<IEnumerable<QueueType>> GetQueueTypes();

        #endregion

        #region QueueMember

        Task<(IEnumerable<QueueMember>, int)> GetQueueMembers(int queueId, int pageNumber, int pageSize);
        Task<IEnumerable<QueueMember>> GetQueueMembers(int queueId);
        Task<(IEnumerable<QueueMember>, string)> AddQueueMembers(int queueId, User[] users);
        Task<IEnumerable<User>> GetEligibleQueueMembers(int queueId);
        Task<(IEnumerable<User>, int)> GetEligibleQueueMembers(int queueId, int pageNumber, int pageSize, string searchText);
        Task<(QueueMember, string)> UpdateQueueMember(int memberId, QueueMember queueMember);
        Task DeleteQueueMember(int memberId);
        Task DeleteQueueMember(int queueId, int userId);

        #endregion

        #region QueueSupervisor

        Task<(IEnumerable<QueueSupervisor>, int)> GetQueueSupervisors(int queueId, int pageNumber, int pageSize);
        Task<IEnumerable<QueueSupervisor>> GetQueueSupervisors(int queueId);
        Task<(IEnumerable<QueueSupervisor>, string)> AddQueueSupervisors(int queueId, User[] users);
        Task<IEnumerable<User>> GetEligibleQueueSupervisors(int queueId);
        Task<(IEnumerable<User>, int)> GetEligibleQueueSupervisors(int queueId, int pageNumber, int pageSize, string searchText);
        Task DeleteQueueSupervisor(int supervisorId);

        #endregion
    }

    public class QueuesService : IQueuesService
    {
        private readonly HttpClient _httpClient;

        public QueuesService(
            HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        #region Queue

        public async Task<(Queue, string)> CreateQueue(int clientId, Queue queue)
        {
            var response = await _httpClient.PostJsonAsync<Response<Queue>>(
                $"/api/Queues/{clientId}",
                queue);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.Message);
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

        public async Task<(Queue, string)> UpdateQueue(int queueId, Queue queue)
        {
            var response = await _httpClient.PutJsonAsync<Response<Queue>>(
                $"/api/Queues/{queueId}",
                queue);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.Message);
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

        #endregion

        #region QueueMember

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

        public async Task<(IEnumerable<QueueMember>, string)> AddQueueMembers(int queueId, User[] users)
        {
            var response = await _httpClient.PostJsonAsync<Response<IEnumerable<QueueMember>>>(
                $"/api/Queues/Members/{queueId}", users);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }
            return (response.Data, response.Message);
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

        public async Task<(QueueMember, string)> UpdateQueueMember(int memberId, QueueMember queueMember)
        {
            var response = await _httpClient.PutJsonAsync<Response<QueueMember>>(
                $"/api/QueueMembers/{memberId}",
                queueMember);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.Message);
        }

        public async Task DeleteQueueMember(int memberId)
        {
            await _httpClient.DeleteAsync(
                $"/api/Queues/Members/{memberId}");
        }

        public async Task DeleteQueueMember(int queueId, int userId)
        {
            await _httpClient.DeleteAsync(
                $"/api/Queues/Members/{queueId}/{userId}");
        }

        #endregion

        #region QueueSupervisor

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

        public async Task<(IEnumerable<QueueSupervisor>, string)> AddQueueSupervisors(int queueId, User[] users)
        {
            var response = await _httpClient.PostJsonAsync<Response<IEnumerable<QueueSupervisor>>>(
                $"/api/Queues/Supervisors/{queueId}", users);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }
            return (response.Data, response.Message);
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
    }
}
