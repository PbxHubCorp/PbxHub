using System.Collections.Generic;
using Microsoft.AspNetCore.Components;
using System.Threading.Tasks;
using System.Net.Http;
using PbxHub.Common;

namespace PbxHub.Admin.App.Services
{
    public interface INumberRouteService
    {
        Task<IEnumerable<NumberRoute>> GetNumberRoutes(int clientId);
        Task<NumberRoute> GetNumberRoute(int id);
        Task<NumberRoute> CreateNumberRoute(int clientId, NumberRoute numberRoute);
        Task Delete(int id);
        Task<NumberRoute> Update(int id, NumberRoute numberRoute);
        Task<IEnumerable<CallerIdPool>> GetCallerIdPools(int clientId);
        Task<CallerIdPool> GetCallerIdPool(int poolId);
    }
    public class NumberRouteService : INumberRouteService
    {
        private readonly HttpClient _httpClient;

        public NumberRouteService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<IEnumerable<NumberRoute>> GetNumberRoutes(int clientId)
        {
            return await _httpClient.GetJsonAsync<NumberRoute[]>($"/api/NumberRoute/GetNumberRoutes/{clientId}");
        }

        public async Task<NumberRoute> GetNumberRoute(int id)
        {
            return await _httpClient.GetJsonAsync<NumberRoute>($"/api/NumberRoute/GetNumberRoute/{id}");
        }

        public async Task<NumberRoute> CreateNumberRoute(int clientId, NumberRoute numberRoute)
        {
            return await _httpClient.PostJsonAsync<NumberRoute>($"/api/NumberRoute/AddNumberRoute/{clientId}", numberRoute);
        }

        public async Task Delete(int id)
        {
            await _httpClient.DeleteAsync($"/api/NumberRoute/{id}");
        }

        public async Task<NumberRoute> Update(int id, NumberRoute numberRoute)
        {
            return await _httpClient.PutJsonAsync<NumberRoute>($"/api/NumberRoute/edit/{id}", numberRoute);
        }

        public async Task<IEnumerable<CallerIdPool>> GetCallerIdPools(int clientId)
        {
            return await _httpClient.GetJsonAsync<CallerIdPool[]>($"/api/NumberRoute/GetCallerIdPools/{clientId}");
        }
        
        public async Task<CallerIdPool> GetCallerIdPool(int poolId)
        {
            return await _httpClient.GetJsonAsync<CallerIdPool>($"/api/NumberRoute/GetCallerIdPool/{poolId}");
        }
    }
}
