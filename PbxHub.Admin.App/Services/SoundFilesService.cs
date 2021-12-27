using Microsoft.AspNetCore.Components;
using System;
using System.Text.Json;
using System.Threading.Tasks;
using System.Net.Http;
using PbxHub.Admin.App.Wrapped;
using PbxHub.Admin.App.Exceptions;
using PbxHub.Common.Sounds;


namespace PbxHub.Admin.App.Services
{
    public interface ISoundFilesService
    {
        Task<(SoundFile, string)> UploadSoundFile(int clientId, MultipartFormDataContent content);
        Task<SoundFile> GetSoundFile(int id);
        Task<SoundData> GetSoundData(string soundId);
        Task GetSoundFileData(string soundId);
        Task DeleteSoundFile(string soundId);
        Task<HttpResponseMessage> DownloadSoundFile(string soundId);
    }

    public class SoundFilesService : ISoundFilesService
    {
        private readonly HttpClient _httpClient;

        public SoundFilesService(
            HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<(SoundFile, string)> UploadSoundFile(int clientId, MultipartFormDataContent content)
        {
            var response = await _httpClient.PostAsync(
                $"/api/SoundFiles/Upload/{clientId}",
                content);

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception();
            }

            var result = JsonSerializer.Deserialize<Response<SoundFile>>(
                await response.Content.ReadAsStringAsync(),
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });


            if (!result.Succeeded)
            {
                throw new ResponseException(result.Error);
            }

            return (result.Data, result.Message);
        }

        public async Task<SoundFile> GetSoundFile(int id)
        {
            var response = await _httpClient.GetJsonAsync<Response<SoundFile>>(
                $"/api/SoundFiles/{id}");

            if (!response.Succeeded)
            {
                return null;
            }

            return response.Data;
        }

        public async Task<SoundData> GetSoundData(string soundId)
        {
            var response = await _httpClient.GetJsonAsync<Response<SoundData>>(
                $"/api/SoundFiles/SoundData/{soundId}");

            if (!response.Succeeded)
            {
                return null;
            }

            return response.Data;
        }

        public async Task GetSoundFileData(string soundId)
        {
            var response = await _httpClient.GetAsync(
                $"/api/SoundFiles/SoundFile/{soundId}");
        }

        public async Task DeleteSoundFile(string soundId)
        {
            await _httpClient.DeleteAsync(
                $"/api/SoundFiles/{soundId}");
        }

        public async Task<HttpResponseMessage> DownloadSoundFile(string soundId)
        {
            var response = await _httpClient.GetAsync(
                $"/api/SoundFiles/Download/{soundId}");

            return response;
        }
    }
}
