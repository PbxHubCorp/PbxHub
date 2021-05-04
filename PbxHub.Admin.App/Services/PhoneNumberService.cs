using System.Collections.Generic;
using Microsoft.AspNetCore.Components;
using System.Threading.Tasks;
using System.Net.Http;
using PbxHub.Common;

namespace PbxHub.Admin.App.Services
{
    public interface IPhoneNumberService
    {
        Task<PhoneNumber> GetById(int id);
        Task Update(int id, PhoneNumber phoneNumber);
        Task Delete(int id);
        Task<IEnumerable<User>> GetEligibleUsers(int id);
        Task<PhoneNumber> CreatePhoneNumber(PhoneNumber phoneNumber);
    }

    public class PhoneNumberService : IPhoneNumberService
    {
        private readonly HttpClient _httpClient;

        public PhoneNumberService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<PhoneNumber> GetById(int id)
        {
            return await _httpClient.GetJsonAsync<PhoneNumber>($"/api/PhoneNumber/{id}");
        }

        public async Task Update(int id, PhoneNumber phoneNumber)
        {
            await _httpClient.PutJsonAsync($"/api/PhoneNumber/{id}", phoneNumber);
        }

        public async Task Delete(int id)
        {
            await _httpClient.DeleteAsync($"/api/PhoneNumber/{id}");
        }

        public async Task<IEnumerable<User>> GetEligibleUsers(int id)
        {
            return await _httpClient.GetJsonAsync<User[]>($"/api/PhoneNumber/GetEligibleUsers/{id}");
        }

        public async Task<PhoneNumber> CreatePhoneNumber(PhoneNumber phoneNumber)
        {
            return await _httpClient.PostJsonAsync<PhoneNumber>($"/api/PhoneNumber", phoneNumber);
        }
    }
}
