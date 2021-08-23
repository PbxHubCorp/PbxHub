using System.Collections.Generic;
using System.Threading.Tasks;
using System.Net.Http;
using Microsoft.AspNetCore.Components;
using PbxHub.Admin.App.Wrapped;
using PbxHub.Admin.App.Exceptions;
using PbxHub.Common;

namespace PbxHub.Admin.App.Services
{
    public interface INumberRouteService
    {
        Task<NumberRoute> Create(int clientId, NumberRoute numberRoute);
        Task<NumberRoute> Get(int numberRouteId);
        Task<NumberRoute> Update(int numberRouteId, NumberRoute numberRoute);
        Task Delete(int numberRouteId);
        Task<(IEnumerable<PhoneNumber>, int)> GetEligiblePhoneNumbers(int clientId, int pageNumber, int pageSize, string searchText);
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
            var response = await HttpClient.PostJsonAsync<Response<NumberRoute>>($"/api/NumberRoutes/{clientId}", numberRoute);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<NumberRoute> Get(int numberRouteId)
        {
            var response = await HttpClient.GetJsonAsync<Response<NumberRoute>>($"/api/NumberRoutes/{numberRouteId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<NumberRoute> Update(int numberRouteId, NumberRoute numberRoute)
        {
            var response = await HttpClient.PutJsonAsync<Response<NumberRoute>>($"/api/NumberRoutes/{numberRouteId}", numberRoute);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }
            return response.Data ;
        }

        public async Task Delete(int numberRouteId)
        {
            await HttpClient.DeleteAsync($"/api/NumberRoutes/{numberRouteId}");
        }

        public async Task<(IEnumerable<PhoneNumber>, int)> GetEligiblePhoneNumbers(int clientId, int pageNumber, int pageSize, string searchText)
        {
            var response = await HttpClient.GetJsonAsync<PagedResponse<IEnumerable<PhoneNumber>>>($"/api/NumberRoutes/EligiblePhoneNumbers/{clientId}?PageNumber={pageNumber}&PageSize={pageSize}&SearchText={searchText}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.TotalRecords);
        }

        public async Task<IEnumerable<PhoneNumber>> GetEligiblePhoneNumbers(int clientId)
        {
            var response = await HttpClient.GetJsonAsync<Response<IEnumerable<PhoneNumber>>>($"/api/NumberRoutes/EligiblePhoneNumbers/{clientId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }
    }
}