using System.Collections.Generic;
using System.Threading.Tasks;
using System.Net.Http;
using Microsoft.AspNetCore.Components;
using PbxHub.Admin.App.Exceptions;
using PbxHub.Admin.App.Wrapped;
using PbxHub.Common;

namespace PbxHub.Admin.App.Services
{
    public interface IAttendantService
    {
        Task<AutoAttendant> Create(int clientId, AutoAttendant autoAttendant);
        Task<AutoAttendant> Get(int autoAttendantId);
        Task<AutoAttendant> Update(int autoAttendantId, AutoAttendant autoAttendant);
        Task Delete(int autoAttendantId);
        Task<AutoAttendant> GetTemplate(int clientId);
        Task<IEnumerable<PbxTimeZone>> GetTimeZones();
    }

    public class AttendantService : IAttendantService
    {
        private readonly HttpClient HttpClient;

        public AttendantService(HttpClient httpClient)
        {
            HttpClient = httpClient;
        }

        public async Task<AutoAttendant> Create(int clientId, AutoAttendant autoAttendant)
        {
            var response = await HttpClient.PostJsonAsync<Response<AutoAttendant>>($"/api/AutoAttendants/{clientId}", autoAttendant);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<AutoAttendant> Get(int autoAttendantId)
        {
            var response = await HttpClient.GetJsonAsync<Response<AutoAttendant>>($"/api/AutoAttendants/{autoAttendantId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<AutoAttendant> Update(int autoAttendantId, AutoAttendant autoAttendant)
        {
            var response = await HttpClient.PutJsonAsync<Response<AutoAttendant>>($"/api/AutoAttendants/{autoAttendantId}", autoAttendant);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task Delete(int autoAttendantId)
        {
            await HttpClient.DeleteAsync($"/api/AutoAttendants/{autoAttendantId}");
        }

        public async Task<AutoAttendant> GetTemplate(int clientId)
        {
            var response = await HttpClient.GetJsonAsync<Response<AutoAttendant>>($"/api/AutoAttendants/Template/{clientId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<IEnumerable<PbxTimeZone>> GetTimeZones()
        {
            var response = await HttpClient.GetJsonAsync<Response<IEnumerable<PbxTimeZone>>>($"/api/AutoAttendants/Timezones");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }
    }
}