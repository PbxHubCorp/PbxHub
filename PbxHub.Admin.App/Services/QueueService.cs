using System.Collections.Generic;
using Microsoft.AspNetCore.Components;
using System.Threading.Tasks;
using System.Net.Http;
using PbxHub.Common;
using Newtonsoft.Json;

namespace PbxHub.Admin.App.Services
{
    public interface IQueueService
    {
        Queue Queue { get; }
        Task<IEnumerable<Queue>> GetAll();
        Task<IEnumerable<Queue>> GetQueuesByClientId(int clientId);
        Task<IEnumerable<QueueMember>> GetMembers(int queueId);
        Task<IEnumerable<User>> GetEligibleMembers(int queueId);
        Task AddMembers(int queueId, User[] members);
        Task<Queue> GetById(int queueId);
        Task Update(int queueId, Queue model);
        Task Delete(int queueId);
        Task DeleteQueueMember(int queueMemberId);
    }

    public class QueueService : IQueueService
    {
        private readonly HttpClient _httpClient;

        public Queue Queue { get; private set; }

        public QueueService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<IEnumerable<Queue>> GetAll()
        {
            return await _httpClient.GetJsonAsync<Queue[]>("/api/Queue");
        }

        public async Task<IEnumerable<Queue>> GetQueuesByClientId(int clientId)
        {
            return await _httpClient.GetJsonAsync<Queue[]>($"/api/Client/GetQueues/{clientId}");
        }

        public async Task<IEnumerable<QueueMember>> GetMembers(int queueId)
        {
            return await _httpClient.GetJsonAsync<QueueMember[]>($"/api/Queue/GetMembers/{queueId}");
        }

        public async Task<IEnumerable<User>> GetEligibleMembers(int queueId)
        {
            return await _httpClient.GetJsonAsync<User[]>($"/api/Queue/GetEligibleMembers/{queueId}");
        }

        public async Task AddMembers(int queueId, User[] members)
        {
            var json = JsonConvert.SerializeObject(members);
            await _httpClient.PostJsonAsync($"/api/Queue/AddMembers/{queueId}", json);
        }

        public async Task<Queue> GetById(int queueId)
        {
            return await _httpClient.GetJsonAsync<Queue>($"/api/Queue/{queueId}");
        }
                
        public async Task Update(int queueId, Queue model)
        {
            await _httpClient.PutJsonAsync($"/api/Queue/{queueId}", model);
        }

        public async Task Delete(int queueId)
        {
            await _httpClient.DeleteAsync($"/api/Queue/{queueId}");
        }

        public async Task DeleteQueueMember(int queueMemberId)
        {
            await _httpClient.DeleteAsync($"/api/Queue/DeleteMember/{queueMemberId}");
        }
    }
}
