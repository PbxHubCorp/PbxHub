using System.Collections.Generic;
using Microsoft.AspNetCore.Components;
using System.Threading.Tasks;
using System.Net.Http;
using PbxHub.Common;

namespace PbxHub.Admin.App.Services
{
    public interface ICallerIdPoolsService
    {
        Task<CallerIdPool> Create(int clientId, CallerIdPool callerIdPool);
        Task<CallerIdPool> Get(int poolId);        
        Task<CallerIdPool> Update(int poolId, CallerIdPool callerIdPool);
        Task Delete(int poolId);
        Task<IEnumerable<PoolType>> GetCallerIdPoolTypes();
    }
    public class CallerIdPoolsService : ICallerIdPoolsService
    {
        private readonly HttpClient HttpClient;

        public CallerIdPoolsService(HttpClient httpClient)
        {
            HttpClient = httpClient;
        }

        public async Task<CallerIdPool> Create(int clientId, CallerIdPool callerIdPool)
        {
            return await HttpClient.PostJsonAsync<CallerIdPool>($"/api/CallerIdPools/{clientId}", callerIdPool);
        }

        public async Task<CallerIdPool> Get(int poolId)
        {
            return await HttpClient.GetJsonAsync<CallerIdPool>($"/api/CallerIdPools/{poolId}");
        }

        public async Task Delete(int poolId)
        {
            await HttpClient.DeleteAsync($"/api/CallerIdPools/{poolId}");
        }

        public async Task<CallerIdPool> Update(int poolId, CallerIdPool callerIdPool)
        {
            return await HttpClient.PutJsonAsync<CallerIdPool>($"/api/CallerIdPools/{poolId}", callerIdPool);
        }

        public async Task<IEnumerable<PoolType>> GetCallerIdPoolTypes()
        {
            return await HttpClient.GetJsonAsync<PoolType[]>($"/api/CallerIdPools/CallerIdPoolTypes");
        }
    }
}