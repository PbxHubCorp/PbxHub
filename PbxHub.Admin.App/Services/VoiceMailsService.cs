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
        public Task<PagedResponse<List<VoiceMail>>> GetVoiceMailsAsync(int userId, VoiceMailListParameters param);
        Task ToggleArchiveVoiceMailAsync(Guid soundKey, VoiceMail voiceMail);
        Task<Response<SoundData>> GetSoundDataAsync(Guid soundKey);
        Task MarkAsPlayedAsync(Guid soundKey, VoiceMail voiceMail);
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

        public async Task ToggleArchiveVoiceMailAsync(
            Guid soundKey, VoiceMail voiceMail)
            => await _httpClient.PutJsonAsync(VoiceMailsEndpoints.ToggleArchiveVoiceMail(soundKey), voiceMail);

        public async Task<Response<SoundData>> GetSoundDataAsync(Guid soundKey)
            => await _httpClient.GetJsonAsync<Response<SoundData>>(VoiceMailsEndpoints.GetSoundData(soundKey));

        public async Task MarkAsPlayedAsync(
            Guid soundKey, VoiceMail voiceMail)
            => await _httpClient.PutJsonAsync(VoiceMailsEndpoints.MarkAsPlayed(soundKey), voiceMail);
    }
}
