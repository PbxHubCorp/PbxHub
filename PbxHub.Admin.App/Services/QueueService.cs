using System.Collections.Generic;
using Microsoft.AspNetCore.Components;
using System.Threading.Tasks;
using System.Net.Http;
using PbxHub.Admin.App.Wrapped;
using PbxHub.Common;

namespace PbxHub.Admin.App.Services
{
    public interface IQueueService
    {
        Task<Response<Queue>> Create(int clientId, Queue queue);
        Task<Response<Queue>> Get(int queueId);
        Task<Response<Queue>> Update(int queueId, Queue queue);
        Task Delete(int queueId);
        Task<Response<IEnumerable<QueueType>>> GetQueueTypes();
        Task<Response<IEnumerable<QueueMember>>> GetMembers(int queueId);
        Task<Response<IEnumerable<QueueMember>>> AddMembers(int queueId, User[] users);
        Task<Response<IEnumerable<User>>> GetEligibleMembers(int queueId);
        Task DeleteMember(int memberId);
        Task<Response<IEnumerable<QueueSupervisor>>> GetSupervisors(int queueId);
        Task<Response<IEnumerable<QueueSupervisor>>> AddSupervisors(int queueId, User[] users);
        Task<Response<IEnumerable<User>>> GetEligibleSupervisors(int queueId);
        Task DeleteSupervisor(int supervisorId);
    }

    public class QueueService : IQueueService
    {
        private readonly HttpClient HttpClient;

        public QueueService(HttpClient httpClient)
        {
            HttpClient = httpClient;
        }

        public async Task<Response<Queue>> Create(int clientId, Queue queue)
        {
            return await HttpClient.PostJsonAsync<Response<Queue>>($"/api/Queues/{clientId}", queue);
        }

        public async Task<Response<Queue>> Get(int queueId)
        {
            return await HttpClient.GetJsonAsync<Response<Queue>>($"/api/Queues/{queueId}");
        }

        public async Task<Response<Queue>> Update(int queueId, Queue queue)
        {
            return await HttpClient.PutJsonAsync<Response<Queue>>($"/api/Queues/{queueId}", queue);
        }

        public async Task Delete(int queueId)
        {
            await HttpClient.DeleteAsync($"/api/Queues/{queueId}");
        }

        public async Task<Response<IEnumerable<QueueType>>> GetQueueTypes()
        {
            return await HttpClient.GetJsonAsync<Response<IEnumerable<QueueType>>>($"/api/Queues/QueueTypes");
        }

        public async Task<Response<IEnumerable<QueueMember>>> GetMembers(int queueId)
        {
            return await HttpClient.GetJsonAsync<Response<IEnumerable<QueueMember>>>($"/api/Queues/Members/{queueId}");
        }

        public async Task<Response<IEnumerable<QueueMember>>> AddMembers(int queueId, User[] users)
        {
            return await HttpClient.PostJsonAsync<Response<IEnumerable<QueueMember>>>($"/api/Queues/Members/{queueId}", users);
        }

        public async Task<Response<IEnumerable<User>>> GetEligibleMembers(int queueId)
        {
            return await HttpClient.GetJsonAsync<Response<IEnumerable<User>>>($"/api/Queues/EligibleMembers/{queueId}");
        }

        public async Task DeleteMember(int memberId)
        {
            await HttpClient.DeleteAsync($"/api/Queues/Members/{memberId}");
        }

        public async Task<Response<IEnumerable<QueueSupervisor>>> GetSupervisors(int queueId)
        {
            return await HttpClient.GetJsonAsync<Response<IEnumerable<QueueSupervisor>>>($"/api/Queues/Supervisors/{queueId}");
        }

        public async Task<Response<IEnumerable<QueueSupervisor>>> AddSupervisors(int queueId, User[] users)
        {
            return await HttpClient.PostJsonAsync<Response<IEnumerable<QueueSupervisor>>>($"/api/Queues/Supervisors/{queueId}", users);
        }

        public async Task<Response<IEnumerable<User>>> GetEligibleSupervisors(int queueId)
        {
            return await HttpClient.GetJsonAsync<Response<IEnumerable<User>>>($"/api/Queues/EligibleSupervisors/{queueId}");
        }

        public async Task DeleteSupervisor(int supervisorId)
        {
            await HttpClient.DeleteAsync($"/api/Queues/Supervisors/{supervisorId}");
        }
    }
}