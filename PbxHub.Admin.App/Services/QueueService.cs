using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.AspNetCore.Components;
using System.Threading.Tasks;
using PbxHub.Admin.App.Models;
using System.Net.Http;
using PbxHub.Common;

namespace PbxHub.Admin.App.Services
{
    public interface IQueueService
    {
        Queue Queue { get; }
        Task<IEnumerable<Queue>> GetAll();
        Task<IEnumerable<Queue>> GetQueuesByClientId(int id);
        Task<IEnumerable<QueueMember>> GetMembers(int id);
        Task<Queue> GetById(int id);
        Task Update(int id, Queue model);
        Task Delete(int id);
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

        public async Task AddMembers(int queueId, User[] model)
        {
            await _httpClient.PostJsonAsync($"/api/Queue/AddMembers/{queueId}", model);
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
    }
}
