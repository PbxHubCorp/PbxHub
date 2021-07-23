using System.Collections.Generic;
using Microsoft.AspNetCore.Components;
using System.Threading.Tasks;
using System.Net.Http;
using PbxHub.Common;

namespace PbxHub.Admin.App.Services
{
    public interface IMaintenanceService
    {
        Task<IEnumerable<RootPhoneNumber>> GetRootPhoneNumbers();
        Task<RootPhoneNumber> AddClientRootPhoneNumber(PhoneNumber phoneNumber);
        Task DeleteClientRootPhoneNumber(int id);
    }

    public class MaintenanceService : IMaintenanceService
    {
        private readonly HttpClient HttpClient;

        public MaintenanceService(HttpClient httpClient)
        {
            HttpClient = httpClient;
        }

        public async Task<IEnumerable<RootPhoneNumber>> GetRootPhoneNumbers()
        {
            return await HttpClient.GetJsonAsync<RootPhoneNumber[]>($"/api/RootPhoneNumber/GetRootPhoneNumbers");
        }

        public async Task<RootPhoneNumber> AddClientRootPhoneNumber(PhoneNumber phoneNumber)
        {
            return await HttpClient.PostJsonAsync<RootPhoneNumber>($"/api/RootPhoneNumber/AddClientRootPhoneNumber", phoneNumber);
        }

        public async Task DeleteClientRootPhoneNumber(int id)
        {
            await HttpClient.DeleteAsync($"/api/RootPhoneNumber/DeleteClientRootPhoneNumber/{id}");
        }
    }
}