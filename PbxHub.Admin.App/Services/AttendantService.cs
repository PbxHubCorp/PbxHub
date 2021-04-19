using System.Collections.Generic;
using Microsoft.AspNetCore.Components;
using System.Threading.Tasks;
using System.Net.Http;
using PbxHub.Common;

namespace PbxHub.Admin.App.Services
{
    public interface IAttendantService
    {
        Task<IEnumerable<Attendant>> GetAttendantsByClientId(int id);
        Task<Attendant> GetById(int id);
    }
    public class AttendantService : IAttendantService
    {
        private readonly HttpClient _httpClient;
        public AttendantService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }
        public async Task<IEnumerable<Attendant>> GetAttendantsByClientId(int id)
        {
            string json = System.IO.File.ReadAllText("wwwroot/mockups/attendants.json");
            return Newtonsoft.Json.JsonConvert.DeserializeObject<Attendant[]>(json);
            /*return await _httpClient.GetJsonAsync<Attendant[]>($"/api/Client/GetAttendants/{id}");*/
        }

        public async Task<Attendant> GetById(int id)
        {
            string json = System.IO.File.ReadAllText("wwwroot/mockups/attendants.json");
            Attendant[] attendants = Newtonsoft.Json.JsonConvert.DeserializeObject<Attendant[]>(json);
            for(int i = 0; i < attendants.Length; i++)
            {
                if (attendants[i].attendantId == id)
                {
                    return attendants[i];
                }
            }

            return null;
            /*return Newtonsoft.Json.JsonConvert.DeserializeObject<Attendant[]>(json);*/
            /*return await _httpClient.GetJsonAsync<Attendant[]>($"/api/Client/GetAttendants/{id}");*/
        }
    }
}
