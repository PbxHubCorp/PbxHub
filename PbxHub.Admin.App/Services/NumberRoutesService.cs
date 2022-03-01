using Microsoft.AspNetCore.Components;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Net.Http;
using PbxHub.Admin.App.Wrapped;
using PbxHub.Admin.App.Exceptions;
using PbxHub.Admin.App.Pages.NumberRoutes;
using PbxHub.Admin.App.Routes;
using PbxHub.Common.NumberRoutes;
using PbxHub.Common.Users;

namespace PbxHub.Admin.App.Services
{
    public interface INumberRoutesService
    {
        Task<(NumberRoute, string)> CreateNumberRoute(int clientId, NumberRoute numberRoute);
        Task<Response> CreateNumberRoutes(int clientId, BulkCreateNumberRouteModel numberRoutes);
        Task<NumberRoute> GetNumberRoute(int numberRouteId);
        Task<(NumberRoute, string)> UpdateNumberRoute(int numberRouteId, NumberRoute numberRoute);
        Task DeleteNumberRoute(int numberRouteId);
        Task<(IEnumerable<PhoneNumber>, int)> GetEligiblePhoneNumbers(int clientId, int pageNumber, int pageSize, string searchText);
        Task<IEnumerable<PhoneNumber>> GetEligiblePhoneNumbers(int clientId);
        Task<(IEnumerable<UserLite>, int)> GetEligibleFirstUsers(int clientId, int pageNumber, int pageSize, string searchText);
        Task<IEnumerable<UserLite>> GetEligibleFirstUsers();
        Task<Response> BulkAssignCallerIdPool(int clientId, List<int> numberRouteIds, int callerIdPoolId);
        Task<Response> BulkAssignCallFlow(int clientId, List<int> numberRouteIds, int id);
    }

    public class NumberRoutesService : INumberRoutesService
    {
        private readonly HttpClient _httpClient;

        public NumberRoutesService(
            HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<(NumberRoute, string)> CreateNumberRoute(int clientId, NumberRoute numberRoute)
        {
            var response = await _httpClient.PostJsonAsync<Response<NumberRoute>>(
                $"/api/NumberRoutes/{clientId}",
                numberRoute);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.Message);
        }

        public async Task<NumberRoute> GetNumberRoute(int numberRouteId)
        {
            var response = await _httpClient.GetJsonAsync<Response<NumberRoute>>(
                $"/api/NumberRoutes/{numberRouteId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<(NumberRoute, string)> UpdateNumberRoute(int numberRouteId, NumberRoute numberRoute)
        {
            var response = await _httpClient.PutJsonAsync<Response<NumberRoute>>(
                $"/api/NumberRoutes/{numberRouteId}",
                numberRoute);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }
            return (response.Data, response.Message);
        }

        public async Task DeleteNumberRoute(int numberRouteId)
        {
            await _httpClient.DeleteAsync(
                $"/api/NumberRoutes/{numberRouteId}");
        }

        public async Task<(IEnumerable<PhoneNumber>, int)> GetEligiblePhoneNumbers(int clientId, int pageNumber, int pageSize, string searchText)
        {
            var response = await _httpClient.GetJsonAsync<PagedResponse<IEnumerable<PhoneNumber>>>(
                $"/api/NumberRoutes/EligiblePhoneNumbers/{clientId}?PageNumber={pageNumber}&PageSize={pageSize}&SearchText={searchText}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.TotalRecords);
        }

        public async Task<IEnumerable<PhoneNumber>> GetEligiblePhoneNumbers(int clientId)
        {
            var response = await _httpClient.GetJsonAsync<Response<IEnumerable<PhoneNumber>>>(
                $"/api/NumberRoutes/EligiblePhoneNumbers/{clientId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<(IEnumerable<UserLite>, int)> GetEligibleFirstUsers(int clientId, int pageNumber, int pageSize, string searchText)
        {
            var response = await _httpClient.GetJsonAsync<PagedResponse<IEnumerable<UserLite>>>(
                $"/api/NumberRoutes/EligibleFirstUsers/{clientId}?PageNumber={pageNumber}&PageSize={pageSize}&SearchText={searchText}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.TotalRecords);
        }
        public async Task<IEnumerable<UserLite>> GetEligibleFirstUsers()
        {
            var response = await _httpClient.GetJsonAsync<Response<IEnumerable<UserLite>>>(
                $"/api/NumberRoutes/EligibleFirstUsers");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<Response> BulkAssignCallerIdPool(int clientId, List<int> numberRouteIds, int callerIdPoolId)
            => await _httpClient.PutJsonAsync<Response>(
                NumberRoutesEndpoints.BulkAssignCallerIdPool(clientId, callerIdPoolId), numberRouteIds);

        public async Task<Response> BulkAssignCallFlow(int clientId, List<int> numberRouteIds, int callFlowId)
            => await _httpClient.PutJsonAsync<Response>(
                NumberRoutesEndpoints.BulkAssignCallFlow(clientId, callFlowId), numberRouteIds);

        public async Task<Response> CreateNumberRoutes(int clientId, BulkCreateNumberRouteModel numberRoutes)
            => await _httpClient.PostJsonAsync<Response>(NumberRoutesEndpoints.CreateMultipleNumberRoutes(clientId),
                numberRoutes);
    }
}
