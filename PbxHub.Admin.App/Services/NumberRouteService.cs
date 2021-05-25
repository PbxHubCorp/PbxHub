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
        private readonly HttpClient HttpClient;

        public NumberRouteService(HttpClient httpClient)
        {
            HttpClient = httpClient;
        }

        public async Task<IEnumerable<NumberRoute>> GetNumberRoutes(int clientId)
        {
            return await HttpClient.GetJsonAsync<NumberRoute[]>($"/api/NumberRoute/GetNumberRoutes/{clientId}");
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

        public async Task<IEnumerable<CallerIdPool>> GetCallerIdPools(int clientId)
        {
            return await HttpClient.GetJsonAsync<CallerIdPool[]>($"/api/NumberRoute/GetCallerIdPools/{clientId}");
        }
        
        public async Task<CallerIdPool> GetCallerIdPool(int poolId)
        {
            return await HttpClient.GetJsonAsync<CallerIdPool>($"/api/NumberRoute/GetCallerIdPool/{poolId}");
        }
    }
}
