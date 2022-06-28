using System;
using Microsoft.AspNetCore.Components;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Net.Http;
using Microsoft.AspNetCore.WebUtilities;
using PbxHub.Admin.App.Extensions;
using PbxHub.Admin.App.Routes;
using PbxHub.Common.Reporting;
using PbxHub.Shared;
using PbxHub.Shared.Wrappers;

namespace PbxHub.Admin.App.Services
{
    public interface IReportingService
    {
        #region Report

        public Task<PagedResponse<List<Report>>> GetReportsAsync(
            int clientId, ListParameters param);

        public Task<Response<Report>> CreateReportAsync(
            int clientId, Report report, List<int> emailRecipientUserIds);

        public Task<Response<Report>> GetReportAsync(
            int reportId);

        public Task<Response<Report>> UpdateReportAsync(
            int reportId, Report report, List<int> emailRecipientUserIds);

        public Task DeleteReportAsync(
            int reportId);

        public Task<Response<PagedList<ReportFileInfo>>> GetReportFilesAsync(Guid reportGuid, ListParameters listParameters);
        public Task<Response<FileMetaData>> DownloadReportAsync(Guid reportGuid);
        
        public Task<Response> TriggerReportAsync(Guid reportGuid);

        public Task<Response<List<int>>> GetReportEmailUsersAsync(Guid reportGuid);

        #endregion

        #region ReportFilter

        public Task<PagedResponse<List<Filter>>> GetFiltersAsync(
            int clientId, ListParameters param);

        public Task<Response<Filter>> CreateFilterAsync(
            int clientId, Filter filter);

        public Task DeleteFilterAsync(
            int filterId);

        #endregion

        #region CallStateFilter

        public Task<Response<CallStateFilter>> CreateCallStateFilterAsync(
            int clientId, CallStateFilter callState);

        public Task<Response<CallStateFilter>> GetCallStateFilterAsync(
            int stateId);

        public Task<Response<CallStateFilter>> UpdateCallStateFilterAsync(
            int stateId, CallStateFilter callState);

        public Task DeleteCallStateFilterAsync(
            int stateId);

        #endregion

        #region UserStateFilter

        public Task<Response<UserStateFilter>> CreateUserStateFilterAsync(
            int clientId, UserStateFilter callState);

        public Task<Response<UserStateFilter>> GetUserStateFilterAsync(
            int stateId);

        public Task<Response<UserStateFilter>> UpdateUserStateFilterAsync(
            int stateId, UserStateFilter userState);

        public Task DeleteUserStateFilterAsync(
            int stateId);

        #endregion
    }

    public class ReportingService : IReportingService
    {
        private readonly HttpClient _httpClient;

        public ReportingService(
            HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        #region Report

        public async Task<PagedResponse<List<Report>>> GetReportsAsync(
            int clientId, ListParameters param)
            => await _httpClient.GetJsonAsync<PagedResponse<List<Report>>>(
                ClientsEndpoints.GetReports(clientId, param));

        public async Task<Response<Report>> CreateReportAsync(
            int clientId, Report report, List<int> emailRecipientUserIds)
            => await _httpClient.PostJsonAsync<Response<Report>>(
                ReportsEndpoints.Create(clientId), new{ report, emailRecipientUserIds});

        public async Task<Response<Report>> GetReportAsync(
            int reportId)
            => await _httpClient.GetJsonAsync<Response<Report>>(
                ReportsEndpoints.Get(reportId));

        public async Task<Response<Report>> UpdateReportAsync(
            int reportId, Report report, List<int> emailRecipientUserIds)
            => await _httpClient.PutJsonAsync<Response<Report>>(
                ReportsEndpoints.Update(reportId), new { report, emailRecipientUserIds});

        public async Task DeleteReportAsync(
            int reportId)
            => await _httpClient.DeleteAsync(
                ReportsEndpoints.Delete(reportId));

        public async Task<Response<PagedList<ReportFileInfo>>> GetReportFilesAsync(Guid reportGuid, ListParameters listParameters)
        {
            var query = QueryHelpers.AddQueryString($"{ReportsEndpoints.GetReportFiles}/{reportGuid}",
                listParameters.ToQueryParameters());
            return await _httpClient.GetJsonAsync<Response<PagedList<ReportFileInfo>>>(query);
        }

        public async Task<Response<FileMetaData>> DownloadReportAsync(Guid reportGuid)
            => await _httpClient.GetJsonAsync<Response<FileMetaData>>($"{ReportsEndpoints.Download}/{reportGuid}");

        public async Task<Response> TriggerReportAsync(Guid reportGuid)
            => await _httpClient.GetJsonAsync<Response>($"{ReportsEndpoints.TriggerReport}/{reportGuid}");

        public async Task<Response<List<int>>> GetReportEmailUsersAsync(Guid reportGuid)
            => await _httpClient.GetJsonAsync<Response<List<int>>>($"{ReportsEndpoints.GetEmailUserIds}/{reportGuid}");
    

        #endregion

        #region ReportFilter

        public async Task<PagedResponse<List<Filter>>> GetFiltersAsync(
            int clientId, ListParameters param)
            => await _httpClient.GetJsonAsync<PagedResponse<List<Filter>>>(
                ClientsEndpoints.GetReportFilters(clientId, param));

        public async Task<Response<Filter>> CreateFilterAsync(
            int clientId, Filter filter)
            => await _httpClient.PostJsonAsync<Response<Filter>>(
                FiltersEndpoints.Create(clientId), filter);

        public async Task DeleteFilterAsync(
            int filterId)
            => await _httpClient.DeleteAsync(
                FiltersEndpoints.Delete(filterId));

        #endregion

        #region CallStateFilter

        public async Task<Response<CallStateFilter>> CreateCallStateFilterAsync(
            int clientId, CallStateFilter callState)
            => await _httpClient.PostJsonAsync<Response<CallStateFilter>>(
                CallStateFiltersEndpoints.Create(clientId), callState);

        public async Task<Response<CallStateFilter>> GetCallStateFilterAsync(
            int stateId)
            => await _httpClient.GetJsonAsync<Response<CallStateFilter>>(
                CallStateFiltersEndpoints.Get(stateId));

        public async Task<Response<CallStateFilter>> UpdateCallStateFilterAsync(
            int stateId, CallStateFilter callState)
            => await _httpClient.PutJsonAsync<Response<CallStateFilter>>(
                CallStateFiltersEndpoints.Update(stateId), callState);

        public async Task DeleteCallStateFilterAsync(
            int stateId)
            => await _httpClient.DeleteAsync(
                CallStateFiltersEndpoints.Delete(stateId));

        #endregion

        #region UserStateFilter

        public async Task<Response<UserStateFilter>> CreateUserStateFilterAsync(
            int clientId, UserStateFilter userState)
            => await _httpClient.PostJsonAsync<Response<UserStateFilter>>(
                UserStateFiltersEndpoints.Create(clientId), userState);

        public async Task<Response<UserStateFilter>> GetUserStateFilterAsync(
            int stateId)
            => await _httpClient.GetJsonAsync<Response<UserStateFilter>>(
                UserStateFiltersEndpoints.Get(stateId));

        public async Task<Response<UserStateFilter>> UpdateUserStateFilterAsync(
            int stateId, UserStateFilter userState)
            => await _httpClient.PutJsonAsync<Response<UserStateFilter>>(
                UserStateFiltersEndpoints.Update(stateId), userState);

        public async Task DeleteUserStateFilterAsync(
            int stateId)
            => await _httpClient.DeleteAsync(
                UserStateFiltersEndpoints.Delete(stateId));

        #endregion
    }
}
