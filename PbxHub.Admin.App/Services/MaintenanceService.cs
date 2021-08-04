using System.Collections.Generic;
using Microsoft.AspNetCore.Components;
using System.Threading.Tasks;
using System.Net.Http;
using PbxHub.Admin.App.Wrapped;
using PbxHub.Common;

namespace PbxHub.Admin.App.Services
{
    public interface IMaintenanceService
    {
        Task<Response<IEnumerable<RootPhoneNumber>>> GetList();
        Task<Response<RootPhoneNumber>> Create(PhoneNumber phoneNumber);
        Task Delete(int id);
    }

    public class MaintenanceService : IMaintenanceService
    {
        private readonly HttpClient HttpClient;

        public MaintenanceService(HttpClient httpClient)
        {
            HttpClient = httpClient;
        }

        public async Task<Response<IEnumerable<RootPhoneNumber>>> GetList()
        {
            return await HttpClient.GetJsonAsync<Response<IEnumerable<RootPhoneNumber>>>($"/api/RootPhoneNumbers");
        }

        public async Task<Response<RootPhoneNumber>> Create(PhoneNumber phoneNumber)
        {
            return await HttpClient.PostJsonAsync<Response<RootPhoneNumber>>($"/api/RootPhoneNumbers", phoneNumber);
        }

        public async Task Delete(int id)
        {
            await HttpClient.DeleteAsync($"/api/RootPhoneNumbers/{id}");
        }
    }
}