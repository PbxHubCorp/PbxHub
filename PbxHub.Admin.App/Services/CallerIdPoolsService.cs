using System.Collections.Generic;
using Microsoft.AspNetCore.Components;
using System.Threading.Tasks;
using System.Net.Http;
using PbxHub.Admin.App.Wrapped;
using PbxHub.Common;

namespace PbxHub.Admin.App.Services
{
    public interface ICallerIdPoolsService
    {
        Task<Response<CallerIdPool>> Create(int clientId, CallerIdPool callerIdPool);
        Task<Response<CallerIdPool>> Get(int poolId);        
        Task<Response<CallerIdPool>> Update(int poolId, CallerIdPool callerIdPool);
        Task Delete(int poolId);
        Task<Response<IEnumerable<PoolType>>> GetCallerIdPoolTypes();
    }
    public class CallerIdPoolsService : ICallerIdPoolsService
    {
        private readonly HttpClient HttpClient;

        public CallerIdPoolsService(HttpClient httpClient)
        {
            HttpClient = httpClient;
        }

        public async Task<Response<CallerIdPool>> Create(int clientId, CallerIdPool callerIdPool)
        {
            return await HttpClient.PostJsonAsync<Response<CallerIdPool>>($"/api/CallerIdPools/{clientId}", callerIdPool);
        }

        public async Task<Response<CallerIdPool>> Get(int poolId)
        {
            return await HttpClient.GetJsonAsync<Response<CallerIdPool>>($"/api/CallerIdPools/{poolId}");
        }

        public async Task Delete(int poolId)
        {
            await HttpClient.DeleteAsync($"/api/CallerIdPools/{poolId}");
        }

        public async Task<Response<CallerIdPool>> Update(int poolId, CallerIdPool callerIdPool)
        {
            return await HttpClient.PutJsonAsync<Response<CallerIdPool>>($"/api/CallerIdPools/{poolId}", callerIdPool);
        }

        public async Task<Response<IEnumerable<PoolType>>> GetCallerIdPoolTypes()
        {
            return await HttpClient.GetJsonAsync<Response<IEnumerable<PoolType>>>($"/api/CallerIdPools/CallerIdPoolTypes");
        }
    }
}