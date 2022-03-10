using Microsoft.AspNetCore.Components;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Net.Http;
using PbxHub.Admin.App.Wrapped;
using PbxHub.Admin.App.Routes;
using PbxHub.Common.CallerIdPools;

namespace PbxHub.Admin.App.Services
{
    public interface ICallerIdPoolsService
    {
        public Task<Response<CallerIdPool>> CreateCallerIdPoolAsync(
            int clientId, CallerIdPool callerIdPool);

        public Task<Response<CallerIdPool>> GetCallerIdPoolAsync(
            int poolId);

        public Task<Response<CallerIdPool>> UpdateCallerIdPoolAsync(
            int poolId, CallerIdPool callerIdPool);

        public Task DeleteCallerIdPoolAsync(
            int poolId);

        public Task<Response<List<PoolType>>> GetCallerIdPoolTypesAsync();
    }

    public class CallerIdPoolsService : ICallerIdPoolsService
    {
        private readonly HttpClient _httpClient;

        public CallerIdPoolsService(
            HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<Response<CallerIdPool>> CreateCallerIdPoolAsync(
            int clientId, CallerIdPool callerIdPool)
            => await _httpClient.PostJsonAsync<Response<CallerIdPool>>(
                CallerIdPoolsEndpoints.Create(clientId), callerIdPool);

        public async Task<Response<CallerIdPool>> GetCallerIdPoolAsync(
            int poolId)
            => await _httpClient.GetJsonAsync<Response<CallerIdPool>>(
                CallerIdPoolsEndpoints.Get(poolId));

        public async Task<Response<CallerIdPool>> UpdateCallerIdPoolAsync(
            int poolId, CallerIdPool callerIdPool)
            => await _httpClient.PutJsonAsync<Response<CallerIdPool>>(
                CallerIdPoolsEndpoints.Update(poolId), callerIdPool);

        public async Task DeleteCallerIdPoolAsync(
            int poolId)
            => await _httpClient.DeleteAsync(
                CallerIdPoolsEndpoints.Delete(poolId));

        public async Task<Response<List<PoolType>>> GetCallerIdPoolTypesAsync()
            => await _httpClient.GetJsonAsync<Response<List<PoolType>>>(
                CallerIdPoolsEndpoints.GetTypes());
    }
}
