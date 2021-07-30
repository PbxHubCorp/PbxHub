using System.Collections.Generic;
using Microsoft.AspNetCore.Components;
using System.Threading.Tasks;
using System.Net.Http;
using PbxHub.Common;

namespace PbxHub.Admin.App.Services
{
    public interface INumberRouteService
    {
        Task<NumberRoute> Create(int clientId, NumberRoute numberRoute);
        Task<NumberRoute> Get(int numberRouteId);
        Task<NumberRoute> Update(int numberRouteId, NumberRoute numberRoute);
        Task Delete(int numberRouteId);
        Task<IEnumerable<PhoneNumber>> GetEligiblePhoneNumbers(int clientId);
    }

    public class NumberRouteService : INumberRouteService
    {
        private readonly HttpClient HttpClient;

        public NumberRouteService(HttpClient httpClient)
        {
            HttpClient = httpClient;
        }

        public async Task<NumberRoute> Create(int clientId, NumberRoute numberRoute)
        {
            return await HttpClient.PostJsonAsync<NumberRoute>($"/api/NumberRoutes/{clientId}", numberRoute);
        }

        public async Task<NumberRoute> Get(int numberRouteId)
        {
            return await HttpClient.GetJsonAsync<NumberRoute>($"/api/NumberRoutes/{numberRouteId}");
        }

        public async Task<NumberRoute> Update(int numberRouteId, NumberRoute numberRoute)
        {
            return await HttpClient.PutJsonAsync<NumberRoute>($"/api/NumberRoutes/{numberRouteId}", numberRoute);
        }

        public async Task Delete(int numberRouteId)
        {
            await HttpClient.DeleteAsync($"/api/NumberRoutes/{numberRouteId}");
        }

        public async Task<IEnumerable<PhoneNumber>> GetEligiblePhoneNumbers(int clientId)
        {
            return await HttpClient.GetJsonAsync<PhoneNumber[]>($"/api/NumberRoutes/EligiblePhoneNumbers/{clientId}");
        }
    }
}