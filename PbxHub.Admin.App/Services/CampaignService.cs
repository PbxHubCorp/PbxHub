using Microsoft.AspNetCore.Components;
using PbxHub.Common.Campaigns;
using PbxHub.Admin.App.Wrapped;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using PbxHub.Admin.App.Routes;

namespace PbxHub.Admin.App.Services
{
    public interface ICampaignService
    {
        public Task<Response<List<CampaignVm>>> GetCampaignsForClientAsync(int clientId);
        public Task<Response<int>> SaveAsync(int clientId, AddEditCampaignCommand model);
    }

    public class CampaignService : ICampaignService
    {
        private readonly HttpClient _httpClient;

        public CampaignService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<Response<List<CampaignVm>>> GetCampaignsForClientAsync(int clientId)
            => await _httpClient.GetJsonAsync<Response<List<CampaignVm>>>(CampaignsEndpoints.GetAll(clientId));

        public async Task<Response<int>> SaveAsync(int clientId, AddEditCampaignCommand model)
            => await _httpClient.PostJsonAsync<Response<int>>(CampaignsEndpoints.Save(clientId), model);
    }

    #region MockService

    public class MockCampaignService : ICampaignService
    {
        public MockCampaignService()
        {
        }

        public async Task<Response<List<CampaignVm>>> GetCampaignsForClientAsync(int clientId)
        {
            await Task.Delay(1500);
            var mockCampaigns = new List<CampaignVm>()
            {
                new CampaignVm() { ClientId = clientId, DialPlanId = 56 },
                new CampaignVm() { ClientId = clientId, DialPlanId = 103 },
            };

            return new Response<List<CampaignVm>>() { Data = mockCampaigns, Succeeded = true, Message = "It works!" };
        }

        public Task<Response<int>> SaveAsync(int clientId, AddEditCampaignCommand model)
        {
            throw new System.NotImplementedException();
        }
    }
    #endregion
}