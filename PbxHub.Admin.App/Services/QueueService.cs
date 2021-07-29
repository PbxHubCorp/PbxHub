using System.Collections.Generic;
using Microsoft.AspNetCore.Components;
using System.Threading.Tasks;
using System.Net.Http;
using PbxHub.Common;

namespace PbxHub.Admin.App.Services
{
    public interface IQueueService
    {
        Task<IEnumerable<QueueMember>> GetMembers(int queueId);
        Task<IEnumerable<User>> GetEligibleMembers(int queueId);
        Task<IEnumerable<QueueMember>> AddEligibleMembers(int queueId, User[] users);
        Task<IEnumerable<QueueSupervisor>> GetSupervisors(int queueId);
        Task<IEnumerable<User>> GetEligibleSupervisors(int queueId);
        Task<IEnumerable<QueueSupervisor>> AddEligibleSupervisors(int queueId, User[] users);
        Task DeleteSupervisor(int supervisorId);
        Task<Queue> GetById(int queueId);
        Task Delete(int queueId);
        Task Update(int queueId, Queue queue);
        Task<Queue> CreateQueue(int clientId, Queue queue);
        Task DeleteMember(int memberId);
        Task<IEnumerable<QueueType>> GetQueueTypes();
    }

    public class QueueService : IQueueService
    {
        private readonly HttpClient HttpClient;

        public QueueService(HttpClient httpClient)
        {
            HttpClient = httpClient;
        }

        public async Task<IEnumerable<QueueMember>> GetMembers(int queueId)
        {
            return await HttpClient.GetJsonAsync<QueueMember[]>($"/api/Queues/Members/{queueId}");
        }

        public async Task<IEnumerable<User>> GetEligibleMembers(int queueId)
        {
            return await HttpClient.GetJsonAsync<User[]>($"/api/Queues/EligibleMembers/{queueId}");
        }

        public async Task<IEnumerable<QueueMember>> AddEligibleMembers(int queueId, User[] users)
        {
            return await HttpClient.PostJsonAsync<QueueMember[]>($"/api/Queues/Members/{queueId}", users);
        }

        public async Task<IEnumerable<QueueSupervisor>> GetSupervisors(int queueId)
        {
            return await HttpClient.GetJsonAsync<QueueSupervisor[]>($"/api/Queues/Supervisors/{queueId}");
        }

        public async Task<IEnumerable<User>> GetEligibleSupervisors(int queueId)
        {
            return await HttpClient.GetJsonAsync<User[]>($"/api/Queues/EligibleSupervisors/{queueId}");
        }

        public async Task<IEnumerable<QueueSupervisor>> AddEligibleSupervisors(int queueId, User[] users)
        {
            return await HttpClient.PostJsonAsync<QueueSupervisor[]>($"/api/Queues/Supervisors/{queueId}", users);
        }

        public async Task DeleteSupervisor(int supervisorId)
        {
            await HttpClient.DeleteAsync($"/api/Queues/Supervisors/{supervisorId}");
        }

        public async Task<Queue> GetById(int queueId)
        {
            return await HttpClient.GetJsonAsync<Queue>($"/api/Queues/{queueId}");
        }

        public async Task Delete(int queueId)
        {
            await HttpClient.DeleteAsync($"/api/Queues/{queueId}");
        }

        public async Task Update(int queueId, Queue queue)
        {
            await HttpClient.PutJsonAsync($"/api/Queues/{queueId}", queue);
        }

        public async Task<Queue> CreateQueue(int clientId, Queue queue)
        {
            return await HttpClient.PostJsonAsync<Queue>($"/api/Queues/{clientId}", queue);
        }

        public async Task DeleteMember(int memberId)
        {
            await HttpClient.DeleteAsync($"/api/Queues/Members/{memberId}");
        }

        public async Task<IEnumerable<QueueType>> GetQueueTypes()
        {
            return await HttpClient.GetJsonAsync<QueueType[]>($"/api/Queues/QueueTypes");
        }
    }
}