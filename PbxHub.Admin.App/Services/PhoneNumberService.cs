using System.Collections.Generic;
using Microsoft.AspNetCore.Components;
using System.Threading.Tasks;
using System.Net.Http;
using PbxHub.Common;

namespace PbxHub.Admin.App.Services
{   

    public interface IPhoneNumberService
    {
        Task<IEnumerable<PhoneNumber>> GetAll();
        Task<IEnumerable<PhoneNumber>> GetPhoneNumbersByClientId(int id);
        Task<PhoneNumber> GetById(int id);
        Task Update(int id, PhoneNumber model);
        Task Delete(int id);
    }

    public class PhoneNumberService : IPhoneNumberService
    {
        private readonly HttpClient _httpClient;

        public PhoneNumberService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<IEnumerable<PhoneNumber>> GetAll()
        {
            return await _httpClient.GetJsonAsync<PhoneNumber[]>("/api/PhoneNumber");
        }

        public async Task<IEnumerable<PhoneNumber>> GetPhoneNumbersByClientId(int id)
        {
            return await _httpClient.GetJsonAsync<PhoneNumber[]>($"/api/Client/GetPhoneNumbers/{id}");
        }

        public async Task<PhoneNumber> GetById(int id)
        {
            return await _httpClient.GetJsonAsync<PhoneNumber>($"/api/PhoneNumber/{id}");
        }

        public async Task Update(int id, PhoneNumber model)
        {
            await _httpClient.PutJsonAsync($"/api/PhoneNumber/{id}", model);
        }

        public async Task Delete(int id)
        {
            await _httpClient.DeleteAsync($"/api/PhoneNumber/{id}");
        }
    }
}
