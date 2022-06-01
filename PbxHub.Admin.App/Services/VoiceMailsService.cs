using Microsoft.AspNetCore.Components;
using System;
using System.Net.Http;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PbxHub.Admin.App.Routes;
using PbxHub.Shared;
using PbxHub.Shared.Wrappers;
using PbxHub.Common.VoiceMails;

namespace PbxHub.Admin.App.Services
{
    public interface IVoiceMailsService
    {
        public Task<PagedResponse<List<VoiceMail>>> GetVoiceMailsAsync(int userId, ListParameters param);
    }

    public class VoiceMailsService : IVoiceMailsService
    {
        private readonly HttpClient _httpClient;

        public VoiceMailsService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<PagedResponse<List<VoiceMail>>> GetVoiceMailsAsync(
            int userId, ListParameters param)
            => await _httpClient.GetJsonAsync<PagedResponse<List<VoiceMail>>>(
                VoiceMailsEndpoints.GetVoiceMails(userId, param));
    }
}
