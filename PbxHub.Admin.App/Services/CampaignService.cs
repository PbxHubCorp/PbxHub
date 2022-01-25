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
        public Task<Response<List<Campaign>>> GetCampaignsForClientAsync(int clientId);
        public Task<Response<int>> SaveAsync(int clientId, AddEditCampaignCommand model);
        public Task<Response> DeleteAsync(Campaign campaign);
    }

    public class CampaignService : ICampaignService
    {
        private readonly HttpClient _httpClient;

        public CampaignService(HttpClient httpClient) => _httpClient = httpClient;

        public async Task<Response<List<Campaign>>> GetCampaignsForClientAsync(int clientId)
            => await _httpClient.GetJsonAsync<Response<List<Campaign>>>(CampaignsEndpoints.GetAll(clientId));

        public async Task<Response<int>> SaveAsync(int clientId, AddEditCampaignCommand model)
            => await _httpClient.PostJsonAsync<Response<int>>(CampaignsEndpoints.Save(clientId), model);

        public async Task<Response> DeleteAsync(Campaign campaign)
            => await _httpClient
                .DeleteAsync(CampaignsEndpoints.Delete(campaign.ClientId, campaign.Id))
                .ToResponse();
    }

    #region MockService

    public class MockCampaignService : ICampaignService
    {
        public MockCampaignService()
        {
        }

        public async Task<Response<List<Campaign>>> GetCampaignsForClientAsync(int clientId)
        {
            await Task.Delay(1500);
            var mockCampaigns = new List<Campaign>()
            {
                new Campaign() { ClientId = clientId, DialPlanId = 56 },
                new Campaign() { ClientId = clientId, DialPlanId = 103 },
            };

            return new Response<List<Campaign>>() { Data = mockCampaigns, Succeeded = true, Message = "It works!" };
        }

        public Task<Response<int>> SaveAsync(int clientId, AddEditCampaignCommand model)
        {
            throw new System.NotImplementedException();
        }

        public Task<Response> DeleteAsync(Campaign campaign)
        {
            throw new System.NotImplementedException();
        }
    }

    #endregion
}