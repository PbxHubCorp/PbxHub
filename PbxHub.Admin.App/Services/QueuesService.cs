using Microsoft.AspNetCore.Components;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Net.Http;
using PbxHub.Admin.App.Wrapped;
using PbxHub.Admin.App.Routes;
using PbxHub.Common.Queues;
using PbxHub.Common.Users;
using PbxHub.Common.Shared;

namespace PbxHub.Admin.App.Services
{
    public interface IQueuesService
    {
        #region Queue

        public Task<Response<Queue>> CreateQueueAsync(
            int clientId, Queue queue);

        public Task<Response<Queue>> GetQueueAsync(
            int queueId);

        public Task<Response<Queue>> UpdateQueueAsync(
            int queueId, Queue queue);

        public Task DeleteQueueAsync(
            int queueId);

        public Task<Response<List<QueueType>>> GetQueueTypesAsync();

        #endregion

        #region QueueMember

        public Task<PagedResponse<List<QueueMember>>> GetQueueMembersAsync(
            int queueId, ListParameters param);

        public Task<Response<List<QueueMember>>> AddQueueMembersAsync(
            int queueId, User[] users);

        public Task<PagedResponse<List<User>>> GetEligibleQueueMembersAsync(
            int queueId, ListParameters param);

        public Task<Response<QueueMember>> UpdateQueueMemberAsync(
            int memberId, QueueMember queueMember);

        public Task DeleteQueueMemberAsync(
            int memberId);

        public Task DeleteQueueMemberAsync(
            int queueId, int userId);

        #endregion

        #region QueueSupervisor

        public Task<PagedResponse<List<QueueSupervisor>>> GetQueueSupervisorsAsync(
            int queueId, ListParameters param);

        public Task<Response<List<QueueSupervisor>>> AddQueueSupervisorsAsync(
            int queueId, User[] users);

        public Task<PagedResponse<List<User>>> GetEligibleQueueSupervisorsAsync(
            int queueId, ListParameters param);

        public Task DeleteQueueSupervisorAsync(
            int supervisorId);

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

        public async Task<Response<Queue>> CreateQueueAsync(
            int clientId, Queue queue)
            => await _httpClient.PostJsonAsync<Response<Queue>>(
                QueuesEndpoints.CreateQueue(clientId), queue);

        public async Task<Response<Queue>> GetQueueAsync(
            int queueId)
            => await _httpClient.GetJsonAsync<Response<Queue>>(
                QueuesEndpoints.GetQueue(queueId));

        public async Task<Response<Queue>> UpdateQueueAsync(
            int queueId, Queue queue)
            => await _httpClient.PutJsonAsync<Response<Queue>>(
                QueuesEndpoints.UpdateQueue(queueId), queue);

        public async Task DeleteQueueAsync(
            int queueId)
            => await _httpClient.DeleteAsync(
                QueuesEndpoints.DeleteQueue(queueId));

        public async Task<Response<List<QueueType>>> GetQueueTypesAsync()
            => await _httpClient.GetJsonAsync<Response<List<QueueType>>>(
                QueuesEndpoints.GetQueueTypes());

        #endregion

        #region QueueMember

        public async Task<PagedResponse<List<QueueMember>>> GetQueueMembersAsync(
            int queueId, ListParameters param)
            => await _httpClient.GetJsonAsync<PagedResponse<List<QueueMember>>>(
                QueuesEndpoints.GetMembers(queueId, param));

        public async Task<Response<List<QueueMember>>> AddQueueMembersAsync(
            int queueId, User[] users)
            => await _httpClient.PostJsonAsync<Response<List<QueueMember>>>(
                QueuesEndpoints.AddMember(queueId), users);

        public async Task<PagedResponse<List<User>>> GetEligibleQueueMembersAsync(
            int queueId, ListParameters param)
            => await _httpClient.GetJsonAsync<PagedResponse<List<User>>>(
                QueuesEndpoints.GetEligibleMembers(queueId, param));

        public async Task<Response<QueueMember>> UpdateQueueMemberAsync(
            int memberId, QueueMember queueMember)
            => await _httpClient.PutJsonAsync<Response<QueueMember>>(
                QueuesEndpoints.GetQueueMember(memberId), queueMember);

        public async Task DeleteQueueMemberAsync(
            int memberId)
            => await _httpClient.DeleteAsync(
                QueuesEndpoints.DeleteMember(memberId));

        public async Task DeleteQueueMemberAsync(
            int queueId, int userId)
            => await _httpClient.DeleteAsync(
                QueuesEndpoints.DeleteMember(queueId, userId));

        #endregion

        #region QueueSupervisor

        public async Task<PagedResponse<List<QueueSupervisor>>> GetQueueSupervisorsAsync(
            int queueId, ListParameters param)
            => await _httpClient.GetJsonAsync<PagedResponse<List<QueueSupervisor>>>(
                QueuesEndpoints.GetSupervisors(queueId, param));

        public async Task<Response<List<QueueSupervisor>>> AddQueueSupervisorsAsync(
            int queueId, User[] users)
            => await _httpClient.PostJsonAsync<Response<List<QueueSupervisor>>>(
                QueuesEndpoints.AddSupervisor(queueId), users);

        public async Task<PagedResponse<List<User>>> GetEligibleQueueSupervisorsAsync(
            int queueId, ListParameters param)
            => await _httpClient.GetJsonAsync<PagedResponse<List<User>>>(
                QueuesEndpoints.GetEligibleSupervisors(queueId, param));

        public async Task DeleteQueueSupervisorAsync(
            int supervisorId)
            => await _httpClient.DeleteAsync(
                QueuesEndpoints.DeleteSupervisor(supervisorId));

        #endregion
    }
}
