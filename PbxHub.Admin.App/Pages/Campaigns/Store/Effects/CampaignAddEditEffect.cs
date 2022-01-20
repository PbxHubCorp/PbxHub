using System;
using System.Threading.Tasks;
using Fluxor;
using Microsoft.AspNetCore.Components;
using PbxHub.Admin.App.Services;

namespace PbxHub.Admin.App.Pages.Campaigns.Store.Effects
{
    public class CampaignAddEditEffect : Effect<CampaignAddEditAction>
    {
        private readonly IState<CampaignState> _state;
        private readonly ICampaignService _campaignService;

        public CampaignAddEditEffect(IState<CampaignState> state , ICampaignService campaignService)
        {
            _state = state;
            _campaignService = campaignService;
        }
        
        public override async Task HandleAsync(CampaignAddEditAction action, IDispatcher dispatcher)
        {
            try
            {
                await _campaignService.SaveAsync(_state.Value.ClientId, action.Model);
            }
            catch (Exception e)
            {
                dispatcher.Dispatch(new CampaignAddEditAction.Failure(e.Message));
            }
        }
    }
}