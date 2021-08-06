using Microsoft.AspNetCore.Components;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Net.Http;
using PbxHub.Admin.App.Wrapped;
using PbxHub.Admin.App.Exceptions;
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
            var response = await HttpClient.GetJsonAsync<Response<IEnumerable<RootPhoneNumber>>>($"/api/RootPhoneNumbers");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<RootPhoneNumber> Create(PhoneNumber phoneNumber)
        {
            var response = await HttpClient.PostJsonAsync<Response<RootPhoneNumber>>($"/api/RootPhoneNumbers", phoneNumber);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task Delete(int id)
        {
            await HttpClient.DeleteAsync($"/api/RootPhoneNumbers/{id}");
        }
    }
}