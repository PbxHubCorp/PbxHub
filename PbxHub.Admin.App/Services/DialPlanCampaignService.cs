using Microsoft.AspNetCore.Components;
using PbxHub.Common.DialPlanCampaigns;
using PbxHub.Admin.App.Wrapped;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

namespace PbxHub.Admin.App.Services
{
    public interface IDialPlanCampaignService
    {
        public Task<Response<List<DialPlanCampaign>>> GetDialPlanCampaigns(int clientId);
    }

    public class DialPlanCampaignService : IDialPlanCampaignService
    {
        private const string DialPlanCampaignApiUrlBase = @"/api/DialPlanCampaigns";
        private readonly HttpClient _httpClient;

        public DialPlanCampaignService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<Response<List<DialPlanCampaign>>> GetDialPlanCampaigns(int clientId)
            => await _httpClient.GetJsonAsync<Response<List<DialPlanCampaign>>>($"{DialPlanCampaignApiUrlBase}/{clientId}");
    }

    #region MockService
    public class MockDialPlanCampaignService : IDialPlanCampaignService
    {
        public MockDialPlanCampaignService() { }

        public async Task<Response<List<DialPlanCampaign>>> GetDialPlanCampaigns(int clientId)
        {
            await Task.Delay(1500);
            var mockCampaigns = new List<DialPlanCampaign>()
            {
                new DialPlanCampaign() {ClientId = clientId, DialPlanId = 56 },
                new DialPlanCampaign() {ClientId = clientId, DialPlanId = 103 },
            };

            return new Response<List<DialPlanCampaign>>() { Data = mockCampaigns, Succeeded = true, Message = "It works!" };
        }
    }
    #endregion
}
