using System.Collections.Generic;
using System.Threading.Tasks;
using System.Net.Http;
using Microsoft.AspNetCore.Components;
using PbxHub.Admin.App.Wrapped;
using PbxHub.Admin.App.Exceptions;
using PbxHub.Common;

namespace PbxHub.Admin.App.Services
{
    public interface IQueueService
    {
        Task<Queue> Create(int clientId, Queue queue);
        Task<Queue> Get(int queueId);
        Task<Queue> Update(int queueId, Queue queue);
        Task Delete(int queueId);
        Task<IEnumerable<QueueType>> GetQueueTypes();
        Task<(IEnumerable<QueueMember>, int)> GetMembers(int queueId, int pageNumber, int pageSize);
        Task<IEnumerable<QueueMember>> GetMembers(int queueId);        
        Task<IEnumerable<QueueMember>> AddMembers(int queueId, User[] users);
        Task<IEnumerable<User>> GetEligibleMembers(int queueId);
        Task<(IEnumerable<User>, int)> GetEligibleMembers(int queueId, int pageNumber, int pageSize, string searchText);
        Task DeleteMember(int memberId);
        Task<(IEnumerable<QueueSupervisor>, int)> GetSupervisors(int queueId, int pageNumber, int pageSize);
        Task<IEnumerable<QueueSupervisor>> GetSupervisors(int queueId);
        Task<IEnumerable<QueueSupervisor>> AddSupervisors(int queueId, User[] users);
        Task<IEnumerable<User>> GetEligibleSupervisors(int queueId);
        Task<(IEnumerable<User>, int)> GetEligibleSupervisors(int queueId, int pageNumber, int pageSize, string searchText);
        Task DeleteSupervisor(int supervisorId);
    }

    public class QueueService : IQueueService
    {
        private readonly HttpClient HttpClient;

        public QueueService(HttpClient httpClient)
        {
            HttpClient = httpClient;
        }

        public async Task<Queue> Create(int clientId, Queue queue)
        {
            var response = await HttpClient.PostJsonAsync<Response<Queue>>($"/api/Queues/{clientId}", queue);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<Queue> Get(int queueId)
        {
            var response = await HttpClient.GetJsonAsync<Response<Queue>>($"/api/Queues/{queueId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<Queue> Update(int queueId, Queue queue)
        {
            var response = await HttpClient.PutJsonAsync<Response<Queue>>($"/api/Queues/{queueId}", queue);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task Delete(int queueId)
        {
            await HttpClient.DeleteAsync($"/api/Queues/{queueId}");
        }

        public async Task<IEnumerable<QueueType>> GetQueueTypes()
        {
            var response = await HttpClient.GetJsonAsync<Response<IEnumerable<QueueType>>>($"/api/Queues/QueueTypes");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<(IEnumerable<QueueMember>, int)> GetMembers(int queueId, int pageNumber, int pageSize)
        {
            var response = await HttpClient.GetJsonAsync<PagedResponse<IEnumerable<QueueMember>>>($"/api/Queues/Members/{queueId}?PageNumber={pageNumber}&PageSize={pageSize}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.TotalRecords);
        }

        public async Task<IEnumerable<QueueMember>> GetMembers(int queueId)
        {
            var response = await HttpClient.GetJsonAsync<Response<IEnumerable<QueueMember>>>($"/api/Queues/Members/{queueId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }
            return response.Data;
        }

        public async Task<IEnumerable<QueueMember>> AddMembers(int queueId, User[] users)
        {
            var response = await HttpClient.PostJsonAsync<Response<IEnumerable<QueueMember>>>($"/api/Queues/Members/{queueId}", users);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }
            return response.Data;
        }

        public async Task<IEnumerable<User>> GetEligibleMembers(int queueId)
        {
            var response = await HttpClient.GetJsonAsync<Response<IEnumerable<User>>>($"/api/Queues/EligibleMembers/{queueId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<(IEnumerable<User>, int)> GetEligibleMembers(int queueId, int pageNumber, int pageSize, string searchText)
        {
            var response = await HttpClient.GetJsonAsync<PagedResponse<IEnumerable<User>>>($"/api/Queues/EligibleMembers/{queueId}?PageNumber={pageNumber}&PageSize={pageSize}&SearchText={searchText}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.TotalRecords);
        }

        public async Task DeleteMember(int memberId)
        {
            await HttpClient.DeleteAsync($"/api/Queues/Members/{memberId}");
        }

        public async Task<(IEnumerable<QueueSupervisor>, int)> GetSupervisors(int queueId, int pageNumber, int pageSize)
        {
            var response = await HttpClient.GetJsonAsync<PagedResponse<IEnumerable<QueueSupervisor>>>($"/api/Queues/Supervisors/{queueId}?PageNumber={pageNumber}&PageSize={pageSize}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.TotalRecords);
        }

        public async Task<IEnumerable<QueueSupervisor>> GetSupervisors(int queueId)
        {
            var response = await HttpClient.GetJsonAsync<Response<IEnumerable<QueueSupervisor>>>($"/api/Queues/Supervisors/{queueId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<IEnumerable<QueueSupervisor>> AddSupervisors(int queueId, User[] users)
        {
            var response = await HttpClient.PostJsonAsync<Response<IEnumerable<QueueSupervisor>>>($"/api/Queues/Supervisors/{queueId}", users);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }
            return response.Data;
        }

        public async Task<IEnumerable<User>> GetEligibleSupervisors(int queueId)
        {
            var response = await HttpClient.GetJsonAsync<Response<IEnumerable<User>>>($"/api/Queues/EligibleSupervisors/{queueId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }
            return response.Data;
        }

        public async Task<(IEnumerable<User>, int)> GetEligibleSupervisors(int queueId, int pageNumber, int pageSize, string searchText)
        {
            var response = await HttpClient.GetJsonAsync<PagedResponse<IEnumerable<User>>>($"/api/Queues/EligibleSupervisors/{queueId}?PageNumber={pageNumber}&PageSize={pageSize}&SearchText={searchText}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.TotalRecords);
        }

        public async Task DeleteSupervisor(int supervisorId)
        {
            await HttpClient.DeleteAsync($"/api/Queues/Supervisors/{supervisorId}");
        }
    }
}