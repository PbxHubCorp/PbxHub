using System.Collections.Generic;
using Microsoft.AspNetCore.Components;
using System.Threading.Tasks;
using System.Net.Http;
using PbxHub.Common;

namespace PbxHub.Admin.App.Services
{
    public interface IAttendantService
    {
        Task<IEnumerable<PbxTimeZone>> GetTimeZones();        
        Task<AutoAttendant> GetAutoAttendant(int autoAttendantId);
        Task<AutoAttendant> GetTemplate(int clientId);
        Task<AutoAttendant> CreateAutoAttendant(AutoAttendant autoAttendant);
        Task<AutoAttendant> EditAutoAttendant(int autoAttendantId, AutoAttendant autoAttendant);
        Task Delete(int autoAttendantId);
    }

    public class AttendantService : IAttendantService
    {
        private readonly HttpClient HttpClient;

        public AttendantService(HttpClient httpClient)
        {
            HttpClient = httpClient;
        }

        public async Task<IEnumerable<PbxTimeZone>> GetTimeZones()
        {
            return await HttpClient.GetJsonAsync<PbxTimeZone[]>($"/api/AutoAttendants/GetTimezones");
        }

        public async Task<AutoAttendant> GetAutoAttendant(int autoAttendantId)
        {
            return await HttpClient.GetJsonAsync<AutoAttendant>($"/api/AutoAttendants/{autoAttendantId}");
        }

        public async Task<AutoAttendant> GetTemplate(int clientId)
        {
            return await HttpClient.GetJsonAsync<AutoAttendant>($"/api/AutoAttendants/GetTemplate/{clientId}");
        }

        public async Task<AutoAttendant> CreateAutoAttendant(AutoAttendant autoAttendant)
        {
            return await HttpClient.PostJsonAsync<AutoAttendant>($"/api/AutoAttendants", autoAttendant);
        }

        public async Task<AutoAttendant> EditAutoAttendant(int autoAttendantId, AutoAttendant autoAttendant)
        {
            return await HttpClient.PutJsonAsync<AutoAttendant>($"/api/AutoAttendants/{autoAttendantId}", autoAttendant);
        }

        public async Task Delete(int autoAttendantId)
        {
            await HttpClient.DeleteAsync($"/api/AutoAttendants/{autoAttendantId}");
        }
    }
}