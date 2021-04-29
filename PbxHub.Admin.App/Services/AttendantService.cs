using System.Collections.Generic;
using Microsoft.AspNetCore.Components;
using System.Threading.Tasks;
using System.Net.Http;
using PbxHub.Common;

namespace PbxHub.Admin.App.Services
{
    public interface IAttendantService
    {
        Task<IEnumerable<AutoAttendant>> GetAttendantsByClientId(int clientId);
        Task<AutoAttendant> GetById(int id);
        Task<IEnumerable<DestinationType>> GetDestinationTypes(int clientId);
    }
    public class AttendantService : IAttendantService
    {
        private readonly HttpClient _httpClient;
        public AttendantService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }
        public async Task<IEnumerable<AutoAttendant>> GetAttendantsByClientId(int clientId)
        {
            return await _httpClient.GetJsonAsync<AutoAttendant[]>($"/api/AutoAttendant/GetAutoAttendants/{clientId}");
        }

        public async Task<AutoAttendant> GetById(int id)
        {
            return await _httpClient.GetJsonAsync<AutoAttendant>($"/api/AutoAttendant/GetAutoAttendant/{id}");
        }

        public async Task<IEnumerable<DestinationType>> GetDestinationTypes(int clientId)
        {
            return await _httpClient.GetJsonAsync<DestinationType[]>($"/api/AutoAttendant/GetDestinationTypes/{clientId}");
        }
    }
}
