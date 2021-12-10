using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Net.Http;
using System.Text.Json;
using PbxHub.Admin.App.Helpers;
using PbxHub.Admin.App.Wrapped;
using PbxHub.Admin.App.Exceptions;
using PbxHub.Common.Auth;
using PbxHub.Common.Reporting;

namespace PbxHub.Admin.App.Services
{
    public interface IReportingService
    {
        #region Report

        Task<(IEnumerable<Report>, int)> GetReports(int clientId, int pageNumber, int pageSize, string searchText);
        Task<IEnumerable<Report>> GetReports(int clientId);
        Task<(Report, string)> CreateReport(int clientId, Report report);
        Task<Report> GetReport(int reportId);
        Task<(Report, string)> UpdateReport(int reportId, Report report);
        Task DeleteReport(int reportId);

        #endregion

        #region ReportFilter

        Task<(IEnumerable<Filter>, int)> GetFilters(int clientId, int pageNumber, int pageSize, string searchText);        
        Task<IEnumerable<Filter>> GetFilters(int clientId);
        Task<(Filter, string)> CreateFilter(int clientId, Filter filter);
        Task DeleteFilter(int filterId);

        #endregion

        #region CallStateFilter

        Task<(CallStateFilter, string)> CreateCallStateFilter(int clientId, CallStateFilter callState);        
        Task<CallStateFilter> GetCallStateFilter(int stateId);
        Task<(CallStateFilter, string)> UpdateCallStateFilter(int stateId, CallStateFilter callState);
        Task DeleteCallStateFilter(int stateId);

        #endregion

        #region UserStateFilter

        Task<(UserStateFilter, string)> CreateUserStateFilter(int clientId, UserStateFilter callState);        
        Task<UserStateFilter> GetUserStateFilter(int stateId);
        Task<(UserStateFilter, string)> UpdateUserStateFilter(int stateId, UserStateFilter userState);
        Task DeleteUserStateFilter(int stateId);

        #endregion

    }

    public class ReportingService : IReportingService
    {
        private readonly HttpClient _httpClient;
        private readonly AuthenticationStateProvider _authProvider;
        private readonly ILocalStorageService _localStorageService;
        private readonly IAuthService _authService;

        public ReportingService(
            HttpClient httpClient,
            AuthenticationStateProvider authProvider,
            ILocalStorageService localStorageService,
            IAuthService authService)
        {
            _httpClient = httpClient;
            _authProvider = authProvider;
            _localStorageService = localStorageService;
            _authService = authService;
        }

        private async Task TryRefreshToken()
        {
            var authState = await _authProvider.GetAuthenticationStateAsync();
            var user = authState.User;

            var exp = user.FindFirst(c => c.Type.Equals("exp"));

            if (exp == null)
            {
                return;
            }

            var expTime = DateTimeOffset.FromUnixTimeSeconds(Convert.ToInt64(exp.Value));

            var timeUTC = DateTime.UtcNow;

            var diff = expTime - timeUTC;
            if (diff.TotalMinutes <= 2)
            {
                var token = await _localStorageService.GetItem<string>(Constant.STORAGE_ITEM_TOKEN);
                var refreshToken = await _localStorageService.GetItem<string>(Constant.STORAGE_ITEM_REFRESHTOKEN);
                TokenRequest tokenRequest = new TokenRequest
                {
                    token = token,
                    refreshToken = refreshToken
                };
                await _authService.RefreshToken(tokenRequest);
            }
        }

        #region Report

        public async Task<(IEnumerable<Report>, int)> GetReports(int clientId, int pageNumber, int pageSize, string searchText)
        {
            await TryRefreshToken();

            var response = await _httpClient.GetJsonAsync<PagedResponse<IEnumerable<Report>>>(
                $"/api/Clients/Reports/{clientId}?PageNumber={pageNumber}&PageSize={pageSize}&SearchText={searchText}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.TotalRecords);
        }

        public async Task<IEnumerable<Report>> GetReports(int clientId)
        {
            await TryRefreshToken();

            var response = await _httpClient.GetJsonAsync<PagedResponse<IEnumerable<Report>>>(
                $"/api/Clients/Reports/{clientId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<(Report, string)> CreateReport(int clientId, Report report)
        {
            await TryRefreshToken();

            var response = await _httpClient.PostJsonAsync<Response<Report>>(
                $"/api/Reports/{clientId}",
                report);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.Message);
        }

        public async Task<Report> GetReport(int reportId)
        {
            await TryRefreshToken();

            var response = await _httpClient.GetJsonAsync<Response<Report>>(
                $"/api/Reports/{reportId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<(Report, string)> UpdateReport(int reportId, Report report)
        {
            await TryRefreshToken();

            var response = await _httpClient.PutJsonAsync<Response<Report>>(
                $"/api/Reports/{reportId}",
                report);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.Message);
        }

        public async Task DeleteReport(int reportId)
        {
            await TryRefreshToken();

            await _httpClient.DeleteAsync(
                $"/api/Reports/{reportId}");
        }

        #endregion

        #region Filter

        public async Task<(IEnumerable<Filter>, int)> GetFilters(int clientId, int pageNumber, int pageSize, string searchText)
        {
            await TryRefreshToken();

            var response = await _httpClient.GetJsonAsync<PagedResponse<IEnumerable<Filter>>>(
                $"/api/Clients/ReportFilters/{clientId}?PageNumber={pageNumber}&PageSize={pageSize}&SearchText={searchText}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.TotalRecords);
        }

        public async Task<IEnumerable<Filter>> GetFilters(int clientId)
        {
            await TryRefreshToken();

            var response = await _httpClient.GetJsonAsync<PagedResponse<IEnumerable<Filter>>>(
                $"/api/Clients/ReportFilters/{clientId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<(Filter, string)> CreateFilter(int clientId, Filter filter)
        {
            await TryRefreshToken();

            var response = await _httpClient.PostJsonAsync<Response<Filter>>(
                $"/api/Filters/{clientId}",
                filter);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.Message);
        }

        public async Task DeleteFilter(int filterId)
        {
            await TryRefreshToken();

            await _httpClient.DeleteAsync(
                $"/api/Filters/{filterId}");
        }

        #endregion

        #region CallStateFilter

        public async Task<(CallStateFilter, string)> CreateCallStateFilter(int clientId, CallStateFilter callState)
        {
            await TryRefreshToken();

            var response = await _httpClient.PostJsonAsync<Response<CallStateFilter>>(
                $"/api/CallStateFilters/{clientId}",
                callState);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.Message);
        }

        public async Task<CallStateFilter> GetCallStateFilter(int stateId)
        {
            await TryRefreshToken();

            var response = await _httpClient.GetJsonAsync<Response<CallStateFilter>>(
                $"/api/CallStateFilters/{stateId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<(CallStateFilter, string)> UpdateCallStateFilter(int stateId, CallStateFilter callState)
        {
            await TryRefreshToken();

            var response = await _httpClient.PutJsonAsync<Response<CallStateFilter>>(
                $"/api/CallStateFilters/{stateId}",
                callState);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.Message);
        }

        public async Task DeleteCallStateFilter(int stateId)
        {
            await TryRefreshToken();

            await _httpClient.DeleteAsync(
                $"/api/CallStateFilters/{stateId}");
        }

        #endregion

        #region UserStateFilter

        public async Task<(UserStateFilter, string)> CreateUserStateFilter(int clientId, UserStateFilter userState)
        {
            await TryRefreshToken();

            var response = await _httpClient.PostJsonAsync<Response<UserStateFilter>>(
                $"/api/UserStateFilters/{clientId}",
                userState);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.Message);
        }

        public async Task<UserStateFilter> GetUserStateFilter(int stateId)
        {
            await TryRefreshToken();

            var response = await _httpClient.GetJsonAsync<Response<UserStateFilter>>(
                $"/api/UserStateFilters/{stateId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<(UserStateFilter, string)> UpdateUserStateFilter(int stateId, UserStateFilter userState)
        {
            await TryRefreshToken();

            var response = await _httpClient.PutJsonAsync<Response<UserStateFilter>>(
                $"/api/UserStateFilters/{stateId}",
                userState);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.Message);
        }

        public async Task DeleteUserStateFilter(int stateId)
        {
            await TryRefreshToken();

            await _httpClient.DeleteAsync(
                $"/api/UserStateFilters/{stateId}");
        }

        #endregion
    }
}
