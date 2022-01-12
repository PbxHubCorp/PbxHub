using System;
using System.Threading.Tasks;
using Fluxor;
using Microsoft.AspNetCore.Components;
using PbxHub.Admin.App.Services;

namespace PbxHub.Admin.App.Pages.Campaigns.Store.Effects
{
    public class CampaignCreateEffect : Effect<CampaignCreateAction>
    {
        private readonly ICampaignService _campaignService;

        public CampaignCreateEffect(ICampaignService campaignService)
        {
            _campaignService = campaignService;
        }
        
        public override async Task HandleAsync(CampaignCreateAction action, IDispatcher dispatcher)
        {
            try
            {
                await Task.CompletedTask;
                throw new NotImplementedException();
            }
            catch (Exception e)
            {
                dispatcher.Dispatch(new CampaignCreateAction.Failure(e.Message));
            }
        }
    }
}