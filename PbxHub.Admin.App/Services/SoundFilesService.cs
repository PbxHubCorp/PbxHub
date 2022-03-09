using Microsoft.AspNetCore.Components;
using System.Threading.Tasks;
using System.Net.Http;
using PbxHub.Admin.App.Routes;
using PbxHub.Admin.App.Wrapped;
using PbxHub.Common.Sounds;

namespace PbxHub.Admin.App.Services
{
    public interface ISoundFilesService
    {
        public Task<Response<SoundFile>> UploadSoundFileAsync(
            int clientId, MultipartFormDataContent content);

        public Task<Response<SoundFile>> GetSoundFileAsync(
            int id);

        public Task<Response<SoundData>> GetSoundDataAsync(
            string soundId);

        public Task DeleteSoundFileAsync(
            string soundId);

        public Task<HttpResponseMessage> DownloadSoundFileAsync(
            string soundId);
    }

    public class SoundFilesService : ISoundFilesService
    {
        private readonly HttpClient _httpClient;

        public SoundFilesService(
            HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<Response<SoundFile>> UploadSoundFileAsync(
            int clientId, MultipartFormDataContent content)
            => await _httpClient.PostJsonAsync<Response<SoundFile>>(
                SoundFilesEndpoints.Upload(clientId), content);

        public async Task<Response<SoundFile>> GetSoundFileAsync(
            int id)
            => await _httpClient.GetJsonAsync<Response<SoundFile>>(
                SoundFilesEndpoints.Get(id));

        public async Task<Response<SoundData>> GetSoundDataAsync(
            string soundId)
            => await _httpClient.GetJsonAsync<Response<SoundData>>(
                SoundFilesEndpoints.GetData(soundId));

        public async Task DeleteSoundFileAsync(
            string soundId)
            => await _httpClient.DeleteAsync(
                SoundFilesEndpoints.Delete(soundId));

        public async Task<HttpResponseMessage> DownloadSoundFileAsync(
            string soundId)
            => await _httpClient.GetAsync(
                SoundFilesEndpoints.Download(soundId));
    }
}
