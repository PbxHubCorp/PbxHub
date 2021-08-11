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
        Task<(IEnumerable<RootPhoneNumber>, int)> GetList(int pageNumber, int pageSize, string searchText);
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

        public async Task<(IEnumerable<RootPhoneNumber>, int)> GetList(int pageNumber, int pageSize, string searchText)
        {
            var response = await HttpClient.GetJsonAsync<PagedResponse<IEnumerable<RootPhoneNumber>>>($"/api/RootPhoneNumbers?PageNumber={pageNumber}&PageSize={pageSize}&SearchText={searchText}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.TotalRecords);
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