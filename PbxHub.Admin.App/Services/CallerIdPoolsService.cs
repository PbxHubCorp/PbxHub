using Microsoft.AspNetCore.Components;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Net.Http;
using PbxHub.Admin.App.Wrapped;
using PbxHub.Admin.App.Exceptions;
using PbxHub.Common.CallerIdPools;


namespace PbxHub.Admin.App.Services
{
    public interface ICallerIdPoolsService
    {
        Task<(CallerIdPool, string)> CreateCallerIdPool(int clientId, CallerIdPool callerIdPool);
        Task<CallerIdPool> GetCallerIdPool(int poolId);
        Task<(CallerIdPool, string)> UpdateCallerIdPool(int poolId, CallerIdPool callerIdPool);
        Task DeleteCallerIdPool(int poolId);
        Task<IEnumerable<PoolType>> GetCallerIdPoolTypes();
    }

    public class CallerIdPoolsService : ICallerIdPoolsService
    {
        private readonly HttpClient _httpClient;

        public CallerIdPoolsService(
            HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<(CallerIdPool, string)> CreateCallerIdPool(int clientId, CallerIdPool callerIdPool)
        {
            var response = await _httpClient.PostJsonAsync<Response<CallerIdPool>>(
                $"/api/CallerIdPools/{clientId}",
                callerIdPool);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.Message);
        }

        public async Task<CallerIdPool> GetCallerIdPool(int poolId)
        {
            var response = await _httpClient.GetJsonAsync<Response<CallerIdPool>>(
                $"/api/CallerIdPools/{poolId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<(CallerIdPool, string)> UpdateCallerIdPool(int poolId, CallerIdPool callerIdPool)
        {
            var response = await _httpClient.PutJsonAsync<Response<CallerIdPool>>(
                $"/api/CallerIdPools/{poolId}",
                callerIdPool);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.Message);
        }

        public async Task DeleteCallerIdPool(int poolId)
        {
            await _httpClient.DeleteAsync(
                $"/api/CallerIdPools/{poolId}");
        }

        public async Task<IEnumerable<PoolType>> GetCallerIdPoolTypes()
        {
            var response = await _httpClient.GetJsonAsync<Response<IEnumerable<PoolType>>>(
                $"/api/CallerIdPools/CallerIdPoolTypes");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }
    }
}
