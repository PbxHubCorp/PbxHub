using System.Collections.Generic;
using Microsoft.AspNetCore.Components;
using System.Threading.Tasks;
using System.Net.Http;
using PbxHub.Admin.App.Wrapped;
using PbxHub.Common;

namespace PbxHub.Admin.App.Services
{
    public interface IAttendantService
    {
        Task<Response<AutoAttendant>> Create(int clientId, AutoAttendant autoAttendant);
        Task<Response<AutoAttendant>> Get(int autoAttendantId);
        Task<Response<AutoAttendant>> Update(int autoAttendantId, AutoAttendant autoAttendant);
        Task Delete(int autoAttendantId);
        Task<Response<AutoAttendant>> GetTemplate(int clientId);
        Task<Response<IEnumerable<PbxTimeZone>>> GetTimeZones();
    }

    public class AttendantService : IAttendantService
    {
        private readonly HttpClient HttpClient;

        public AttendantService(HttpClient httpClient)
        {
            HttpClient = httpClient;
        }

        public async Task<Response<AutoAttendant>> Create(int clientId, AutoAttendant autoAttendant)
        {
            return await HttpClient.PostJsonAsync<Response<AutoAttendant>>($"/api/AutoAttendants/{clientId}", autoAttendant);
        }

        public async Task<Response<AutoAttendant>> Get(int autoAttendantId)
        {
            return await HttpClient.GetJsonAsync<Response<AutoAttendant>>($"/api/AutoAttendants/{autoAttendantId}");
        }

        public async Task<Response<AutoAttendant>> Update(int autoAttendantId, AutoAttendant autoAttendant)
        {
            return await HttpClient.PutJsonAsync<Response<AutoAttendant>>($"/api/AutoAttendants/{autoAttendantId}", autoAttendant);
        }

        public async Task Delete(int autoAttendantId)
        {
            await HttpClient.DeleteAsync($"/api/AutoAttendants/{autoAttendantId}");
        }

        public async Task<Response<AutoAttendant>> GetTemplate(int clientId)
        {
            return await HttpClient.GetJsonAsync<Response<AutoAttendant>>($"/api/AutoAttendants/Template/{clientId}");
        }

        public async Task<Response<IEnumerable<PbxTimeZone>>> GetTimeZones()
        {
            return await HttpClient.GetJsonAsync<Response<IEnumerable<PbxTimeZone>>>($"/api/AutoAttendants/Timezones");
        }
    }
}