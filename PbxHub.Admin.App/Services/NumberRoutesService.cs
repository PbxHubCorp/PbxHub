using Microsoft.AspNetCore.Components;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Net.Http;
using Microsoft.AspNetCore.WebUtilities;
using PbxHub.Admin.App.Extensions;
using PbxHub.Admin.App.Wrapped;
using PbxHub.Admin.App.Routes;
using PbxHub.Common.NumberRoutes;
using PbxHub.Common.Users;
using PbxHub.Common.Shared;

namespace PbxHub.Admin.App.Services
{
    public interface INumberRoutesService
    {
        public Task<Response<NumberRoute>> CreateNumberRouteAsync(
            int clientId, NumberRoute numberRoute);

        Task<Response> CreateNumberRoutes(int clientId, BulkCreateNumberRouteModel numberRoutes);

        public Task<Response<NumberRoute>> GetNumberRouteAsync(
            int numberRouteId);

        public Task<Response<NumberRoute>> UpdateNumberRouteAsync(
            int numberRouteId, NumberRoute numberRoute);

        public Task DeleteNumberRouteAsync(
            int numberRouteId);

        public Task<PagedResponse<List<PhoneNumber>>> GetPhoneNumbersAsync(
            int clientId, ListParameters param);

        public Task<PagedResponse<List<UserLite>>> GetFirstUsersAsync(
            int clientId, ListParameters param);

        public Task<Response> BulkAssignCallerIdPoolAsync(
            int clientId, List<int> numberRouteIds, int callerIdPoolId);

        public Task<Response> BulkAssignCallFlowAsync(
            int clientId, List<int> numberRouteIds, int id);

        Task<Response<PagedList<PhoneNumber>>> GetDefaultEligiblePhoneNumbersAsync(int clientId,
            ListParameters listParameters);

        Task<Response<PagedList<PhoneNumber>>> GetCallerIdEligiblePhoneNumbersAsync(
            int clientId, ListParameters listParameters, long callerId);
    }

    public class NumberRoutesService : INumberRoutesService
    {
        private readonly HttpClient _httpClient;

        public NumberRoutesService(
            HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<Response<NumberRoute>> CreateNumberRouteAsync(
            int clientId, NumberRoute numberRoute)
            => await _httpClient.PostJsonAsync<Response<NumberRoute>>(
                NumberRoutesEndpoints.Create(clientId), numberRoute);

        public async Task<Response<NumberRoute>> GetNumberRouteAsync(
            int numberRouteId)
            => await _httpClient.GetJsonAsync<Response<NumberRoute>>(
                NumberRoutesEndpoints.Get(numberRouteId));

        public async Task<Response<NumberRoute>> UpdateNumberRouteAsync(
            int numberRouteId, NumberRoute numberRoute)
            => await _httpClient.PutJsonAsync<Response<NumberRoute>>(
                NumberRoutesEndpoints.Update(numberRouteId), numberRoute);

        public async Task DeleteNumberRouteAsync(
            int numberRouteId)
            => await _httpClient.DeleteAsync(
                NumberRoutesEndpoints.Delete(numberRouteId));

        public async Task<PagedResponse<List<PhoneNumber>>> GetPhoneNumbersAsync(
            int clientId, ListParameters param)
            => await _httpClient.GetJsonAsync<PagedResponse<List<PhoneNumber>>>(
                NumberRoutesEndpoints.GetEligiblePhoneNumbers(clientId, param));

        public async Task<PagedResponse<List<UserLite>>> GetFirstUsersAsync(
            int clientId, ListParameters param)
            => await _httpClient.GetJsonAsync<PagedResponse<List<UserLite>>>(
                NumberRoutesEndpoints.GetEligibleFirstUsers(clientId, param));

        public async Task<Response> BulkAssignCallerIdPoolAsync(
            int clientId, List<int> numberRouteIds, int callerIdPoolId)
            => await _httpClient.PutJsonAsync<Response>(
                NumberRoutesEndpoints.BulkAssignCallerIdPool(clientId, callerIdPoolId), numberRouteIds);

        public async Task<Response> BulkAssignCallFlowAsync(
            int clientId, List<int> numberRouteIds, int callFlowId)
            => await _httpClient.PutJsonAsync<Response>(
                NumberRoutesEndpoints.BulkAssignCallFlow(clientId, callFlowId), numberRouteIds);

        public async Task<Response> CreateNumberRoutes(int clientId, BulkCreateNumberRouteModel numberRoutes)
            => await _httpClient.PostJsonAsync<Response>(NumberRoutesEndpoints.CreateMultipleNumberRoutes(clientId),
                numberRoutes);

        public async Task<Response<PagedList<PhoneNumber>>> GetDefaultEligiblePhoneNumbersAsync(
            int clientId, ListParameters listParameters)
            => await _httpClient.GetJsonAsync<Response<PagedList<PhoneNumber>>>(
                QueryHelpers.AddQueryString(NumberRoutesEndpoints.GetEligibleDefaultRouteNumbers(clientId),
                    listParameters.ToQueryParameters()));

        public async Task<Response<PagedList<PhoneNumber>>> GetCallerIdEligiblePhoneNumbersAsync(
            int clientId, ListParameters listParameters, long callerId)
        {
            var queryParameters = listParameters.ToQueryParameters();
            queryParameters.Add("callerId", callerId.ToString());

            var requestUri =
                QueryHelpers.AddQueryString(NumberRoutesEndpoints.GetEligibleCallerIdRouteNumbers(clientId),
                    queryParameters);
            return await _httpClient.GetJsonAsync<Response<PagedList<PhoneNumber>>>(requestUri);
        }
    }
}