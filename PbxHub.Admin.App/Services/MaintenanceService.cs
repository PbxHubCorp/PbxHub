using Microsoft.AspNetCore.Components;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Net.Http;
using PbxHub.Admin.App.Wrapped;
using PbxHub.Admin.App.Exceptions;
using PbxHub.Common.MonitorStorageLocations;
using PbxHub.Common.NumberRoutes;
using PbxHub.Common.PbxServers;
using PbxHub.Common.StaticPeers;

namespace PbxHub.Admin.App.Services
{
    public interface IMaintenanceService
    {
        #region RootPhoneNumber

        Task<(IEnumerable<RootPhoneNumber>, int)> GetRootPhoneNumbers(int pageNumber, int pageSize, string searchText);
        Task<(RootPhoneNumber, string)> CreateRootPhoneNumber(PhoneNumber phoneNumber);
        Task<(RootPhoneNumber, string)> UpdateRootPhoneNumber(PhoneNumber phoneNumber);
        Task DeleteRootPhoneNumber(int id);

        #endregion

        #region PbxServer

        Task<(IEnumerable<PbxServer>, int)> GetPbxServers(int pageNumber, int pageSize, string searchText);
        Task<(PbxServer, string)> CreatePbxServer(PbxServer server);
        Task<PbxServer> GetPbxServer(string machineName);
        Task<(PbxServer, string)> UpdatePbxServer(string machineName, PbxServer server);
        Task DeletePbxServer(string machineName);

        #endregion

        #region StaticPeer

        Task<(IEnumerable<StaticPeer>, int)> GetStaticPeers(int pageNumber, int pageSize, string searchText);
        Task<(StaticPeer, string)> CreateStaticPeer(StaticPeer staticPeer);
        Task<StaticPeer> GetStaticPeer(int staticPeerId);
        Task<(StaticPeer, string)> UpdateStaticPeer(int staticPeerId, StaticPeer staticPeer);
        Task DeleteStaticPeer(int staticPeerId);

        #endregion

        #region MonitorStorageLocation

        Task<(IEnumerable<MonitorStorageLocation>, int)> GetMonitorStorageLocations(int pageNumber, int pageSize, string searchText);
        Task<(MonitorStorageLocation, string)> CreateMonitorStorageLocation(MonitorStorageLocation monitorStorageLocation);
        Task<MonitorStorageLocation> GetMonitorStorageLocation(int monitorStorageLocationId);
        Task<(MonitorStorageLocation, string)> UpdateMonitorStorageLocation(int monitorStorageLocationId, MonitorStorageLocation monitorStorageLocation);
        Task DeleteMonitorStorageLocation(int monitorStorageLocationId);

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

        public async Task<(IEnumerable<RootPhoneNumber>, int)> GetRootPhoneNumbers(int pageNumber, int pageSize, string searchText)
        {
            var response = await _httpClient.GetJsonAsync<PagedResponse<IEnumerable<RootPhoneNumber>>>(
                $"/api/RootPhoneNumbers?PageNumber={pageNumber}&PageSize={pageSize}&SearchText={searchText}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.TotalRecords);
        }

        public async Task<(RootPhoneNumber, string)> CreateRootPhoneNumber(PhoneNumber phoneNumber)
        {
            var response = await _httpClient.PostJsonAsync<Response<RootPhoneNumber>>(
                $"/api/RootPhoneNumbers",
                phoneNumber);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.Message);
        }

        public async Task<(RootPhoneNumber, string)> UpdateRootPhoneNumber(PhoneNumber phoneNumber)
        {
            var response = await _httpClient.PutJsonAsync<Response<RootPhoneNumber>>(
                $"/api/RootPhoneNumbers",
                phoneNumber);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.Message);
        }

        public async Task DeleteRootPhoneNumber(int id)
        {
            await _httpClient.DeleteAsync(
                $"/api/RootPhoneNumbers/{id}");
        }

        #endregion

        #region PbxServer

        public async Task<(IEnumerable<PbxServer>, int)> GetPbxServers(int pageNumber, int pageSize, string searchText)
        {
            var response = await _httpClient.GetJsonAsync<PagedResponse<IEnumerable<PbxServer>>>(
                $"/api/PbxServers?PageNumber ={pageNumber}&PageSize={pageSize}&SearchText={searchText}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.TotalRecords);
        }

        public async Task<(PbxServer, string)> CreatePbxServer(PbxServer server)
        {
            var response = await _httpClient.PostJsonAsync<Response<PbxServer>>(
                $"/api/PbxServers",
                server);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.Message);
        }

        public async Task<PbxServer> GetPbxServer(string machineName)
        {
            var response = await _httpClient.GetJsonAsync<Response<PbxServer>>(
                $"/api/PbxServers/{machineName}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<(PbxServer, string)> UpdatePbxServer(string machineName, PbxServer server)
        {
            var response = await _httpClient.PutJsonAsync<Response<PbxServer>>(
                $"/api/PbxServers/{machineName}",
                server);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.Message);
        }

        public async Task DeletePbxServer(string machineName)
        {
            await _httpClient.DeleteAsync(
                $"/api/PbxServers/{machineName}");
        }

        #endregion

        #region StaticPeer

        public async Task<(IEnumerable<StaticPeer>, int)> GetStaticPeers(int pageNumber, int pageSize, string searchText)
        {
            var response = await _httpClient.GetJsonAsync<PagedResponse<IEnumerable<StaticPeer>>>(
                $"/api/StaticPeers?PageNumber ={pageNumber}&PageSize={pageSize}&SearchText={searchText}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.TotalRecords);
        }

        public async Task<(StaticPeer, string)> CreateStaticPeer(StaticPeer staticPeer)
        {
            var response = await _httpClient.PostJsonAsync<Response<StaticPeer>>(
                $"/api/StaticPeers",
                staticPeer);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.Message);
        }

        public async Task<StaticPeer> GetStaticPeer(int staticPeerId)
        {
            var response = await _httpClient.GetJsonAsync<Response<StaticPeer>>(
                $"/api/StaticPeers/{staticPeerId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<(StaticPeer, string)> UpdateStaticPeer(int staticPeerId, StaticPeer staticPeer)
        {
            var response = await _httpClient.PutJsonAsync<Response<StaticPeer>>(
                $"/api/StaticPeers/{staticPeerId}",
                staticPeer);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.Message);
        }

        public async Task DeleteStaticPeer(int staticPeerId)
        {
            await _httpClient.DeleteAsync(
                $"/api/StaticPeers/{staticPeerId}");
        }

        #endregion

        #region MonitorStorageLocation

        public async Task<(IEnumerable<MonitorStorageLocation>, int)> GetMonitorStorageLocations(int pageNumber, int pageSize, string searchText)
        {
            var response = await _httpClient.GetJsonAsync<PagedResponse<IEnumerable<MonitorStorageLocation>>>(
                $"/api/MonitorStorageLocaions?PageNumber ={pageNumber}&PageSize={pageSize}&SearchText={searchText}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.TotalRecords);
        }

        public async Task<(MonitorStorageLocation, string)> CreateMonitorStorageLocation(MonitorStorageLocation monitorStorageLocation)
        {
            var response = await _httpClient.PostJsonAsync<Response<MonitorStorageLocation>>(
                $"/api/MonitorStorageLocaions",
                monitorStorageLocation);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.Message);
        }

        public async Task<MonitorStorageLocation> GetMonitorStorageLocation(int monitorStorageLocationId)
        {
            var response = await _httpClient.GetJsonAsync<Response<MonitorStorageLocation>>(
                $"/api/MonitorStorageLocaions/{monitorStorageLocationId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<(MonitorStorageLocation, string)> UpdateMonitorStorageLocation(int monitorStorageLocationId, MonitorStorageLocation monitorStorageLocation)
        {
            var response = await _httpClient.PutJsonAsync<Response<MonitorStorageLocation>>(
                $"/api/MonitorStorageLocaions/{monitorStorageLocationId}",
                monitorStorageLocation);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.Message);
        }

        public async Task DeleteMonitorStorageLocation(int monitorStorageLocationId)
        {
            await _httpClient.DeleteAsync(
                $"/api/MonitorStorageLocaions/{monitorStorageLocationId}");
        }

        #endregion
    }
}
