using System.Collections.Generic;
using Microsoft.AspNetCore.Components;
using System.Threading.Tasks;
using System.Net.Http;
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
            return await HttpClient.PostJsonAsync<AutoAttendant>($"/api/AutoAttendants/{clientId}", autoAttendant);
        }

        public async Task<AutoAttendant> Get(int autoAttendantId)
        {
            return await HttpClient.GetJsonAsync<AutoAttendant>($"/api/AutoAttendants/{autoAttendantId}");
        }

        public async Task<AutoAttendant> Update(int autoAttendantId, AutoAttendant autoAttendant)
        {
            return await HttpClient.PutJsonAsync<AutoAttendant>($"/api/AutoAttendants/{autoAttendantId}", autoAttendant);
        }

        public async Task Delete(int autoAttendantId)
        {
            await HttpClient.DeleteAsync($"/api/AutoAttendants/{autoAttendantId}");
        }

        public async Task<AutoAttendant> GetTemplate(int clientId)
        {
            return await HttpClient.GetJsonAsync<AutoAttendant>($"/api/AutoAttendants/Template/{clientId}");
        }

        public async Task<IEnumerable<PbxTimeZone>> GetTimeZones()
        {
            return await HttpClient.GetJsonAsync<PbxTimeZone[]>($"/api/AutoAttendants/Timezones");
        }
    }
}