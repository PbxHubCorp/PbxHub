using System.Collections.Generic;
using Microsoft.AspNetCore.Components;
using System.Threading.Tasks;
using System.Net.Http;
using PbxHub.Common;

namespace PbxHub.Admin.App.Services
{
    public interface IMaintenanceService
    {
        Task<IEnumerable<RootPhoneNumber>> GetList();
        Task<RootPhoneNumber> Create(PhoneNumber phoneNumber);
        Task Delete(int id);
    }

    public class MaintenanceService : IMaintenanceService
    {
        private readonly HttpClient HttpClient;

        public MaintenanceService(HttpClient httpClient)
        {
            HttpClient = httpClient;
        }

        public async Task<IEnumerable<RootPhoneNumber>> GetList()
        {
            return await HttpClient.GetJsonAsync<RootPhoneNumber[]>($"/api/RootPhoneNumbers");
        }

        public async Task<RootPhoneNumber> Create(PhoneNumber phoneNumber)
        {
            return await HttpClient.PostJsonAsync<RootPhoneNumber>($"/api/RootPhoneNumbers", phoneNumber);
        }

        public async Task Delete(int id)
        {
            await HttpClient.DeleteAsync($"/api/RootPhoneNumbers/{id}");
        }
    }
}