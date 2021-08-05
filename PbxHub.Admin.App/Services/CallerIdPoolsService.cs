using System.Collections.Generic;
using Microsoft.AspNetCore.Components;
using System.Threading.Tasks;
using System.Net.Http;
using PbxHub.Admin.App.Wrapped;
using PbxHub.Admin.App.Exceptions;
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
            var response = await HttpClient.PostJsonAsync<Response<CallerIdPool>>($"/api/CallerIdPools/{clientId}", callerIdPool);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<CallerIdPool> Get(int poolId)
        {
            var response = await HttpClient.GetJsonAsync<Response<CallerIdPool>>($"/api/CallerIdPools/{poolId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task Delete(int poolId)
        {
            await HttpClient.DeleteAsync($"/api/CallerIdPools/{poolId}");
        }

        public async Task<CallerIdPool> Update(int poolId, CallerIdPool callerIdPool)
        {
            var response = await HttpClient.PutJsonAsync<Response<CallerIdPool>>($"/api/CallerIdPools/{poolId}", callerIdPool);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<IEnumerable<PoolType>> GetCallerIdPoolTypes()
        {
            var response = await HttpClient.GetJsonAsync<Response<IEnumerable<PoolType>>>($"/api/CallerIdPools/CallerIdPoolTypes");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }
    }
}