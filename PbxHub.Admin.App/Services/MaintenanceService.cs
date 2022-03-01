using Microsoft.AspNetCore.Components;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Net.Http;
using PbxHub.Admin.App.Routes;
using PbxHub.Admin.App.Wrapped;
using PbxHub.Common.MonitorStorageLocations;
using PbxHub.Common.NumberRoutes;
using PbxHub.Common.PbxServers;
using PbxHub.Common.StaticPeers;
using PbxHub.Common.Shared;

namespace PbxHub.Admin.App.Services
{
    public interface IMaintenanceService
    {
        #region RootPhoneNumber

        public Task<PagedResponse<List<RootPhoneNumber>>> GetRootPhoneNumbersAsync(
            ListParameters param);

        public Task<Response<RootPhoneNumber>> CreateRootPhoneNumberAsync(
            PhoneNumber phoneNumber);

        public Task<Response<RootPhoneNumber>> UpdateRootPhoneNumberAsync(
            PhoneNumber phoneNumber);

        public Task DeleteRootPhoneNumberAsync(
            int id);

        #endregion

        #region PbxServer

        public Task<PagedResponse<List<PbxServer>>> GetPbxServersAsync(
            ListParameters param);

        public Task<Response<PbxServer>> CreatePbxServerAsync(
            PbxServer server);

        public Task<Response<PbxServer>> GetPbxServerAsync(
            string machineName);

        public Task<Response<PbxServer>> UpdatePbxServerAsync(
            string machineName, PbxServer server);

        public Task DeletePbxServerAsync(
            string machineName);

        #endregion

        #region StaticPeer

        public Task<PagedResponse<List<StaticPeer>>> GetStaticPeersAsync(
            ListParameters param);

        public Task<Response<StaticPeer>> CreateStaticPeerAsync(
            StaticPeer staticPeer);

        public Task<Response<StaticPeer>> GetStaticPeerAsync(
            int staticPeerId);

        public Task<Response<StaticPeer>> UpdateStaticPeerAsync(
            int staticPeerId, StaticPeer staticPeer);

        public Task DeleteStaticPeerAsync(
            int staticPeerId);

        #endregion

        #region MonitorStorageLocation

        public Task<PagedResponse<List<MonitorStorageLocation>>> GetMonitorsAsync(
            ListParameters param);

        public Task<Response<MonitorStorageLocation>> CreateMonitorAsync(
            MonitorStorageLocation monitor);

        public Task<Response<MonitorStorageLocation>> GetMonitorAsync(
            int monitorId);

        public Task<Response<MonitorStorageLocation>> UpdateMonitorAsync(
            int monitorId, MonitorStorageLocation monitor);

        public Task DeleteMonitorAsync(
            int monitorId);

        #endregion
    }

    public class MaintenanceService : IMaintenanceService
    {
        private readonly HttpClient _httpClient;

        public MaintenanceService(
            HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        #region RootPhoneNumber

        public async Task<PagedResponse<List<RootPhoneNumber>>> GetRootPhoneNumbersAsync(
            ListParameters param)
            => await _httpClient.GetJsonAsync<PagedResponse<List<RootPhoneNumber>>>(
                RootPhoneNumbersEndpoints.GetList(param));

        public async Task<Response<RootPhoneNumber>> CreateRootPhoneNumberAsync(
            PhoneNumber phoneNumber)
            => await _httpClient.PostJsonAsync<Response<RootPhoneNumber>>(
                RootPhoneNumbersEndpoints.Create(), phoneNumber);

        public async Task<Response<RootPhoneNumber>> UpdateRootPhoneNumberAsync(
            PhoneNumber phoneNumber)
            => await _httpClient.PutJsonAsync<Response<RootPhoneNumber>>(
                RootPhoneNumbersEndpoints.Update(), phoneNumber);

        public async Task DeleteRootPhoneNumberAsync(
            int id)
            => await _httpClient.DeleteAsync(
                RootPhoneNumbersEndpoints.Delete(id));

        #endregion

        #region PbxServer

        public async Task<PagedResponse<List<PbxServer>>> GetPbxServersAsync(
            ListParameters param)
            => await _httpClient.GetJsonAsync<PagedResponse<List<PbxServer>>>(
                PbxServersEndpoints.GetList(param));

        public async Task<Response<PbxServer>> CreatePbxServerAsync(
            PbxServer server)
            => await _httpClient.PostJsonAsync<Response<PbxServer>>(
                PbxServersEndpoints.Create(), server);

        public async Task<Response<PbxServer>> GetPbxServerAsync(
            string machineName)
            => await _httpClient.GetJsonAsync<Response<PbxServer>>(
                PbxServersEndpoints.Get(machineName));

        public async Task<Response<PbxServer>> UpdatePbxServerAsync(
            string machineName, PbxServer server)
            => await _httpClient.PutJsonAsync<Response<PbxServer>>(
                PbxServersEndpoints.Update(machineName), server);

        public async Task DeletePbxServerAsync(
            string machineName)
            => await _httpClient.DeleteAsync(
                PbxServersEndpoints.Delete(machineName));

        #endregion

        #region StaticPeer

        public async Task<PagedResponse<List<StaticPeer>>> GetStaticPeersAsync(
            ListParameters param)
            => await _httpClient.GetJsonAsync<PagedResponse<List<StaticPeer>>>(
                StaticPeersEndpoints.GetList(param));

        public async Task<Response<StaticPeer>> CreateStaticPeerAsync(
            StaticPeer staticPeer)
            => await _httpClient.PostJsonAsync<Response<StaticPeer>>(
                StaticPeersEndpoints.Create(), staticPeer);

        public async Task<Response<StaticPeer>> GetStaticPeerAsync(
            int staticPeerId)
            => await _httpClient.GetJsonAsync<Response<StaticPeer>>(
                StaticPeersEndpoints.Get(staticPeerId));

        public async Task<Response<StaticPeer>> UpdateStaticPeerAsync(
            int staticPeerId, StaticPeer staticPeer)
            => await _httpClient.PutJsonAsync<Response<StaticPeer>>(
                StaticPeersEndpoints.Update(staticPeerId), staticPeer);

        public async Task DeleteStaticPeerAsync(
            int staticPeerId)
            => await _httpClient.DeleteAsync(
                StaticPeersEndpoints.Delete(staticPeerId));

        #endregion

        #region MonitorStorageLocation

        public async Task<PagedResponse<List<MonitorStorageLocation>>> GetMonitorsAsync(
            ListParameters param)
            => await _httpClient.GetJsonAsync<PagedResponse<List<MonitorStorageLocation>>>(
                MonitorsEndPoints.GetList(param));

        public async Task<Response<MonitorStorageLocation>> CreateMonitorAsync(
            MonitorStorageLocation monitor)
            => await _httpClient.PostJsonAsync<Response<MonitorStorageLocation>>(
                MonitorsEndPoints.Create(), monitor);

        public async Task<Response<MonitorStorageLocation>> GetMonitorAsync(
            int monitorId)
            => await _httpClient.GetJsonAsync<Response<MonitorStorageLocation>>(
                MonitorsEndPoints.Get(monitorId));

        public async Task<Response<MonitorStorageLocation>> UpdateMonitorAsync(
            int monitorId, MonitorStorageLocation monitor)
            => await _httpClient.PutJsonAsync<Response<MonitorStorageLocation>>(
                MonitorsEndPoints.Update(monitorId), monitor);

        public async Task DeleteMonitorAsync(
            int monitorId)
            => await _httpClient.DeleteAsync(
                MonitorsEndPoints.Delete(monitorId));

        #endregion
    }
}
