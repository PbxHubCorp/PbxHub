using Microsoft.AspNetCore.Components;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Net.Http;
using PbxHub.Admin.App.Routes;
using PbxHub.Common.AutoAttendant;
using PbxHub.Common.Shared;
using PbxHub.Common.Sounds;
using PbxHub.Shared;
using PbxHub.Shared.Wrappers;

namespace PbxHub.Admin.App.Services
{
    public interface IAutoAttendantsService
    {
        public Task<Response<AutoAttendant>> CreateAutoAttendantAsync(
            int clientId, AutoAttendant autoAttendant);

        public Task<Response<AutoAttendant>> GetAutoAttendantAsync(
            int autoAttendantId);

        public Task<Response<AutoAttendant>> UpdateAutoAttendantAsync(
            int autoAttendantId, AutoAttendant autoAttendant);

        public Task DeleteAutoAttendantAsync(
            int autoAttendantId);

        public Task<Response<AutoAttendant>> GetTemplateAutoAttendantAsync(
            int clientId);

        public Task<Response<GreetingSound>> AssignSoundAsync(
            int autoAttendantId, GreetingType type, SoundFile soundFile);

        public Task<PagedResponse<List<DigitRoute>>> GetDigitRoutesAsync(
            int autoAttendantId, ListParameters param);

        public Task<PagedResponse<List<DigitRoute>>> GetDigitRoutesAsync(
            int autoAttendantId);

        public Task<PagedResponse<List<DigitRoute>>> GetTemplateDigitRoutesAsync(
            ListParameters param);

        public Task<PagedResponse<List<DigitRoute>>> GetTemplateDigitRoutesAsync();

        public Task<Response<List<DigitRoute>>> UpdateDigitRoutesAsync(
            int autoAttendantId, List<DigitRoute> routes);

        Task<Response<AutoAttendantDefaults>> GetDefaultsAsync(int clientId);
        Task<Response<DigitRouteDefaults>> GetDigitRouteDefaultsAsync(int clientId);
    }

    public class AutoAttendantsService : IAutoAttendantsService
    {
        private readonly HttpClient _httpClient;

        public AutoAttendantsService(
            HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<Response<AutoAttendant>> CreateAutoAttendantAsync(
            int clientId, AutoAttendant autoAttendant)
            => await _httpClient.PostJsonAsync<Response<AutoAttendant>>(
                AutoAttendantsEndpoints.Create(clientId), autoAttendant);

        public async Task<Response<AutoAttendant>> GetAutoAttendantAsync(
            int autoAttendantId)
            => await _httpClient.GetJsonAsync<Response<AutoAttendant>>(
                AutoAttendantsEndpoints.Get(autoAttendantId));

        public async Task<Response<AutoAttendant>> UpdateAutoAttendantAsync(
            int autoAttendantId, AutoAttendant autoAttendant)
            => await _httpClient.PutJsonAsync<Response<AutoAttendant>>(
                AutoAttendantsEndpoints.Update(autoAttendantId), autoAttendant);

        public async Task DeleteAutoAttendantAsync(
            int autoAttendantId)
            => await _httpClient.DeleteAsync(
                AutoAttendantsEndpoints.Delete(autoAttendantId));

        public async Task<Response<AutoAttendant>> GetTemplateAutoAttendantAsync(
            int clientId)
            => await _httpClient.GetJsonAsync<Response<AutoAttendant>>(
                AutoAttendantsEndpoints.GetTemplate(clientId));

        public async Task<Response<GreetingSound>> AssignSoundAsync(
            int autoAttendantId, GreetingType type, SoundFile soundFile)
            => await _httpClient.PutJsonAsync<Response<GreetingSound>>(
                AutoAttendantsEndpoints.AssignSound(autoAttendantId, type), soundFile);

        public async Task<PagedResponse<List<DigitRoute>>> GetDigitRoutesAsync(
            int autoAttendantId, ListParameters param)
            => await _httpClient.GetJsonAsync<PagedResponse<List<DigitRoute>>>(
                AutoAttendantsEndpoints.GetDigitRoutes(autoAttendantId, param));

        public async Task<PagedResponse<List<DigitRoute>>> GetDigitRoutesAsync(
            int autoAttendantId)
            => await _httpClient.GetJsonAsync<PagedResponse<List<DigitRoute>>>(
                AutoAttendantsEndpoints.GetDigitRoutes(autoAttendantId));

        public async Task<PagedResponse<List<DigitRoute>>> GetTemplateDigitRoutesAsync(
            ListParameters param)
            => await _httpClient.GetJsonAsync<PagedResponse<List<DigitRoute>>>(
                AutoAttendantsEndpoints.GetTemplateDigitRoutes(param));

        public async Task<PagedResponse<List<DigitRoute>>> GetTemplateDigitRoutesAsync()
            => await _httpClient.GetJsonAsync<PagedResponse<List<DigitRoute>>>(
                AutoAttendantsEndpoints.GetTemplateDigitRoutes());

        public async Task<Response<List<DigitRoute>>> UpdateDigitRoutesAsync(
            int autoAttendantId, List<DigitRoute> routes)
            => await _httpClient.PutJsonAsync<Response<List<DigitRoute>>>(
                AutoAttendantsEndpoints.UpdateDigitRoutes(autoAttendantId), routes);

        public async Task<Response<AutoAttendantDefaults>> GetDefaultsAsync(int clientId)
            => await _httpClient.GetJsonAsync<Response<AutoAttendantDefaults>>($"/api/AutoAttendants/Defaults/{clientId}"); // todo if works, move to endpoint class

        public async Task<Response<DigitRouteDefaults>> GetDigitRouteDefaultsAsync(int clientId)
            => await _httpClient.GetJsonAsync<Response<DigitRouteDefaults>>($"/api/AutoAttendants/DigitRouteDefaults/{clientId}");
    }
}
