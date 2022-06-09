using Microsoft.AspNetCore.Components;
using System;
using System.Net.Http;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using PbxHub.Admin.App.Routes;
using PbxHub.Common.Sounds;
using PbxHub.Shared;
using PbxHub.Shared.Wrappers;
using PbxHub.Common.VoiceMails;

namespace PbxHub.Admin.App.Services
{
    public interface IVoiceMailsService
    {
        Task ArchiveVoiceMailAsync(Guid soundKey);
        public Task<PagedResponse<List<VoiceMail>>> GetVoiceMailsAsync(int userId, VoiceMailListParameters param);
        Task<Response<SoundData>> GetSoundDataAsync(Guid soundKey);
    }

    public class VoiceMailsService : IVoiceMailsService
    {
        private readonly HttpClient _httpClient;

        public VoiceMailsService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<PagedResponse<List<VoiceMail>>> GetVoiceMailsAsync(
            int userId, VoiceMailListParameters param)
            => await _httpClient.GetJsonAsync<PagedResponse<List<VoiceMail>>>(
                VoiceMailsEndpoints.GetVoiceMails(userId, param));

        public async Task ArchiveVoiceMailAsync(
            Guid soundKey)
            => await _httpClient.PutJsonAsync(VoiceMailsEndpoints.ArchiveVoiceMail(soundKey), soundKey);

        public async Task<Response<SoundData>> GetSoundDataAsync(Guid soundKey)
            => await _httpClient.GetJsonAsync<Response<SoundData>>(VoiceMailsEndpoints.GetSoundData(soundKey));
    }
}
