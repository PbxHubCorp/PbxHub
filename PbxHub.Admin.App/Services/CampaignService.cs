using System;
using Microsoft.AspNetCore.Components;
using PbxHub.Common.Campaigns;
using PbxHub.Admin.App.Wrapped;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using PbxHub.Admin.App.Extensions;
using PbxHub.Admin.App.Routes;

namespace PbxHub.Admin.App.Services
{
    public interface ICampaignService
    {
        public Task<PagedResponse<List<Campaign>>> GetCampaignsAsync(int clientId,
            CampaignListParameters campaignListParameters);

        public Task<Response<int>> SaveAsync(int clientId, AddEditCampaignCommand model);
        public Task<Response> DeleteAsync(Campaign campaign);
    }

    public class CampaignService : ICampaignService
    {
        private readonly HttpClient _httpClient;

        public CampaignService(HttpClient httpClient) => _httpClient = httpClient;

        public async Task<PagedResponse<List<Campaign>>> GetCampaignsAsync(int clientId,
            CampaignListParameters parameters)
            => await _httpClient.GetJsonAsync<PagedResponse<List<Campaign>>>(
                CampaignsEndpoints.GetAll(clientId, parameters));

        public async Task<Response<int>> SaveAsync(int clientId, AddEditCampaignCommand model)
            => await _httpClient.PostJsonAsync<Response<int>>(CampaignsEndpoints.Save(clientId), model);

        public async Task<Response> DeleteAsync(Campaign campaign)
            => await _httpClient
                .DeleteAsync(CampaignsEndpoints.Delete(campaign.ClientId, campaign.Id))
                .ToResponse();
    }
}