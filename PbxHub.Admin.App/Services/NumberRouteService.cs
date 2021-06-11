using System.Collections.Generic;
using Microsoft.AspNetCore.Components;
using System.Threading.Tasks;
using System.Net.Http;
using PbxHub.Common;

namespace PbxHub.Admin.App.Services
{
    public interface INumberRouteService
    {
        Task<NumberRoute> GetNumberRoute(int id);
        Task<NumberRoute> CreateNumberRoute(int clientId, NumberRoute numberRoute);
        Task Delete(int id);
        Task<NumberRoute> Update(int id, NumberRoute numberRoute);        
        Task<IEnumerable<PhoneNumber>> GetEligiblePhoneNumbers(int clientId);
        Task<CallerIdPool> GetCallerIdPool(int poolId);
        Task<IEnumerable<CallerIdPool>> GetCallerIdPools(int clientId);        
        Task<CallerIdPool> AddCallerIdPool(int clientId, CallerIdPool callerIdPool);
        Task<CallerIdPool> EditCallerIdPool(CallerIdPool callerIdPool);
        Task<IEnumerable<PoolType>> GetCallerIdPoolTypes();
        Task DeleteCallerIdPool(int poolId);
    }
    public class NumberRouteService : INumberRouteService
    {
        private readonly HttpClient HttpClient;

        public NumberRouteService(HttpClient httpClient)
        {
            HttpClient = httpClient;
        }

        public async Task<NumberRoute> GetNumberRoute(int id)
        {
            return await HttpClient.GetJsonAsync<NumberRoute>($"/api/NumberRoute/GetNumberRoute/{id}");
        }

        public async Task<NumberRoute> CreateNumberRoute(int clientId, NumberRoute numberRoute)
        {
            return await HttpClient.PostJsonAsync<NumberRoute>($"/api/NumberRoute/AddNumberRoute/{clientId}", numberRoute);
        }

        public async Task Delete(int id)
        {
            await HttpClient.DeleteAsync($"/api/NumberRoute/{id}");
        }

        public async Task<NumberRoute> Update(int id, NumberRoute numberRoute)
        {
            return await HttpClient.PutJsonAsync<NumberRoute>($"/api/NumberRoute/edit/{id}", numberRoute);
        }

        public async Task<IEnumerable<PhoneNumber>> GetEligiblePhoneNumbers(int clientId)
        {
            return await HttpClient.GetJsonAsync<PhoneNumber[]>($"/api/NumberRoute/GetEligiblePhoneNumbers/{clientId}");
        }

        public async Task<CallerIdPool> GetCallerIdPool(int poolId)
        {
            return await HttpClient.GetJsonAsync<CallerIdPool>($"/api/NumberRoute/GetCallerIdPool/{poolId}");
        }        

        public async Task<IEnumerable<CallerIdPool>> GetCallerIdPools(int clientId)
        {
            return await HttpClient.GetJsonAsync<CallerIdPool[]>($"/api/NumberRoute/GetCallerIdPools/{clientId}");
        }

        public async Task<CallerIdPool> AddCallerIdPool(int clientId, CallerIdPool callerIdPool)
        {
            return await HttpClient.PostJsonAsync<CallerIdPool>($"/api/NumberRoute/AddCallerIdPool/{clientId}", callerIdPool);
        }
        public async Task<CallerIdPool> EditCallerIdPool(CallerIdPool callerIdPool)
        {
            return await HttpClient.PutJsonAsync<CallerIdPool>($"/api/NumberRoute/EditCallerIdPool", callerIdPool);
        }

        public async Task<IEnumerable<PoolType>> GetCallerIdPoolTypes()
        {
            return await HttpClient.GetJsonAsync<PoolType[]>($"/api/NumberRoute/GetCallerIdPoolTypes");
        }

        public async Task DeleteCallerIdPool(int poolId)
        {
            await HttpClient.DeleteAsync($"/api/NumberRoute/DeleteCallerIdPool/{poolId}");
        }
    }
}
