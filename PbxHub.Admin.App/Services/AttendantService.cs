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
        Task<AutoAttendant> CreateAutoAttendant(int clientId, AutoAttendant autoAttendant);
        Task<AutoAttendant> EditAutoAttendant(AutoAttendant autoAttendant);
        Task Delete(int autoAttendantId, int clientId);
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
            return await HttpClient.GetJsonAsync<PbxTimeZone[]>($"/api/AutoAttendant/GetTimezones");
        }

        public async Task<AutoAttendant> GetAutoAttendant(int autoAttendantId)
        {
            return await HttpClient.GetJsonAsync<AutoAttendant>($"/api/AutoAttendant/GetAutoAttendant/{autoAttendantId}");
        }

        public async Task<AutoAttendant> GetTemplate(int clientId)
        {
            return await HttpClient.GetJsonAsync<AutoAttendant>($"/api/AutoAttendant/GetTemplate/{clientId}");
        }

        public async Task<AutoAttendant> CreateAutoAttendant(int clientId, AutoAttendant autoAttendant)
        {
            return await HttpClient.PostJsonAsync<AutoAttendant>($"/api/AutoAttendant/CreateAutoAttendant/{clientId}", autoAttendant);
        }

        public async Task<AutoAttendant> EditAutoAttendant(AutoAttendant autoAttendant)
        {
            return await HttpClient.PutJsonAsync<AutoAttendant>($"/api/AutoAttendant/EditAutoAttendant", autoAttendant);
        }

        public async Task Delete(int autoAttendantId, int clientId)
        {
            await HttpClient.DeleteAsync($"/api/AutoAttendant/{autoAttendantId}/{clientId}");
        }
    }
}
