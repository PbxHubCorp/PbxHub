using Microsoft.AspNetCore.Components;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Net.Http;
using PbxHub.Admin.App.Wrapped;
using PbxHub.Admin.App.Exceptions;
using PbxHub.Common.AutoAttendant;
using PbxHub.Common.Shared;
using PbxHub.Common.Sounds;

namespace PbxHub.Admin.App.Services
{
    public interface IAutoAttendantsService
    {
        Task<(AutoAttendant, string)> CreateAutoAttendant(int clientId, AutoAttendant autoAttendant);
        Task<AutoAttendant> GetAutoAttendant(int autoAttendantId);
        Task<(AutoAttendant, string)> UpdateAutoAttendant(int autoAttendantId, AutoAttendant autoAttendant);
        Task DeleteAutoAttendant(int autoAttendantId);
        Task<AutoAttendant> GetTemplateAutoAttendant(int clientId);
        Task<GreetingSound> AssignSound(int autoAttendantId, GreetingType type, SoundFile soundFile);
        Task<(IEnumerable<DigitRoute>, int)> GetDigitRoutes(int autoAttendantId, int pageNumber, int pageSize);
        Task<IEnumerable<DigitRoute>> GetDigitRoutes(int autoAttendantId);
        Task<(IEnumerable<DigitRoute>, int)> GetTemplateDigitRoutes(int pageNumber, int pageSize);
        Task<IEnumerable<DigitRoute>> GetTemplateDigitRoutes();
        Task<(IEnumerable<DigitRoute>, string)> UpdateDigitRoutes(int autoAttendantId, List<DigitRoute> routes);
    }

    public class AutoAttendantsService : IAutoAttendantsService
    {
        private readonly HttpClient _httpClient;

        public AutoAttendantsService(
            HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<(AutoAttendant, string)> CreateAutoAttendant(int clientId, AutoAttendant autoAttendant)
        {
            var response = await _httpClient.PostJsonAsync<Response<AutoAttendant>>(
                $"/api/AutoAttendants/{clientId}",
                autoAttendant);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.Message);
        }

        public async Task<AutoAttendant> GetAutoAttendant(int autoAttendantId)
        {
            var response = await _httpClient.GetJsonAsync<Response<AutoAttendant>>(
                $"/api/AutoAttendants/{autoAttendantId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<(AutoAttendant, string)> UpdateAutoAttendant(int autoAttendantId, AutoAttendant autoAttendant)
        {
            var response = await _httpClient.PutJsonAsync<Response<AutoAttendant>>(
                $"/api/AutoAttendants/{autoAttendantId}",
                autoAttendant);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.Message);
        }

        public async Task DeleteAutoAttendant(int autoAttendantId)
        {
            await _httpClient.DeleteAsync(
                $"/api/AutoAttendants/{autoAttendantId}");
        }

        public async Task<AutoAttendant> GetTemplateAutoAttendant(int clientId)
        {
            var response = await _httpClient.GetJsonAsync<Response<AutoAttendant>>(
                $"/api/AutoAttendants/Template/{clientId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<GreetingSound> AssignSound(int autoAttendantId, GreetingType type, SoundFile soundFile)
        {
            var response = await _httpClient.PutJsonAsync<Response<GreetingSound>>(
                $"/api/AutoAttendants/AssignSound/{autoAttendantId}?type={type}", soundFile);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<(IEnumerable<DigitRoute>, int)> GetDigitRoutes(int autoAttendantId, int pageNumber, int pageSize)
        {
            var response = await _httpClient.GetJsonAsync<PagedResponse<IEnumerable<DigitRoute>>>(
                $"/api/AutoAttendants/DigitRoutes/{autoAttendantId}?PageNumber={pageNumber}&PageSize={pageSize}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.TotalRecords);
        }

        public async Task<IEnumerable<DigitRoute>> GetDigitRoutes(int autoAttendantId)
        {
            var response = await _httpClient.GetJsonAsync<PagedResponse<IEnumerable<DigitRoute>>>(
                $"/api/AutoAttendants/DigitRoutes/{autoAttendantId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<(IEnumerable<DigitRoute>, int)> GetTemplateDigitRoutes(int pageNumber, int pageSize)
        {
            var response = await _httpClient.GetJsonAsync<PagedResponse<IEnumerable<DigitRoute>>>(
                $"/api/AutoAttendants/TemplateDigitRoutes?PageNumber={pageNumber}&PageSize={pageSize}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.TotalRecords);
        }

        public async Task<IEnumerable<DigitRoute>> GetTemplateDigitRoutes()
        {
            var response = await _httpClient.GetJsonAsync<PagedResponse<IEnumerable<DigitRoute>>>(
                $"/api/AutoAttendants/TemplateDigitRoutes");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<(IEnumerable<DigitRoute>, string)> UpdateDigitRoutes(int autoAttendantId, List<DigitRoute> routes)
        {
            var response = await _httpClient.PutJsonAsync<Response<List<DigitRoute>>>(
                $"/api/AutoAttendants/UpdateDigitRoutes/{autoAttendantId}",
                routes);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.Message);
        }
    }
}
