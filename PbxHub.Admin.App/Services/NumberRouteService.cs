using System.Collections.Generic;
using Microsoft.AspNetCore.Components;
using System.Threading.Tasks;
using System.Net.Http;
using PbxHub.Admin.App.Wrapped;
using PbxHub.Common;

namespace PbxHub.Admin.App.Services
{
    public interface INumberRouteService
    {
        Task<Response<NumberRoute>> Create(int clientId, NumberRoute numberRoute);
        Task<Response<NumberRoute>> Get(int numberRouteId);
        Task<Response<NumberRoute>> Update(int numberRouteId, NumberRoute numberRoute);
        Task Delete(int numberRouteId);
        Task<Response<IEnumerable<PhoneNumber>>> GetEligiblePhoneNumbers(int clientId);
    }

    public class NumberRouteService : INumberRouteService
    {
        private readonly HttpClient HttpClient;

        public NumberRouteService(HttpClient httpClient)
        {
            HttpClient = httpClient;
        }

        public async Task<Response<NumberRoute>> Create(int clientId, NumberRoute numberRoute)
        {
            return await HttpClient.PostJsonAsync<Response<NumberRoute>>($"/api/NumberRoutes/{clientId}", numberRoute);
        }

        public async Task<Response<NumberRoute>> Get(int numberRouteId)
        {
            return await HttpClient.GetJsonAsync<Response<NumberRoute>>($"/api/NumberRoutes/{numberRouteId}");
        }

        public async Task<Response<NumberRoute>> Update(int numberRouteId, NumberRoute numberRoute)
        {
            return await HttpClient.PutJsonAsync<Response<NumberRoute>>($"/api/NumberRoutes/{numberRouteId}", numberRoute);
        }

        public async Task Delete(int numberRouteId)
        {
            await HttpClient.DeleteAsync($"/api/NumberRoutes/{numberRouteId}");
        }

        public async Task<Response<IEnumerable<PhoneNumber>>> GetEligiblePhoneNumbers(int clientId)
        {
            return await HttpClient.GetJsonAsync<Response<IEnumerable<PhoneNumber>>>($"/api/NumberRoutes/EligiblePhoneNumbers/{clientId}");
        }
    }
}