using Fluxor;
using PbxHub.Admin.App.Extensions;
using PbxHub.Admin.App.Services;
using System;
using System.Threading.Tasks;

namespace PbxHub.Admin.App.Pages.DialPlanCampaigns.Store.Effects
{
    public class DialPlanCampaignGetAllEffect : Effect<DialPlanCampaignGetAllAction>
    {
        private readonly IDialPlanCampaignService _dialPlanCampaignService;

        public DialPlanCampaignGetAllEffect(IDialPlanCampaignService dialPlanCampaignService)
        {
            _dialPlanCampaignService = dialPlanCampaignService;
        }

        public override async Task HandleAsync(DialPlanCampaignGetAllAction action, IDispatcher dispatcher)
        {
            try
            {
                var response = await _dialPlanCampaignService.GetDialPlanCampaigns(action.ClientId);                
                dispatcher.Dispatch(new DialPlanCampaignGetAllSuccessAction(response.UnWrap()));
            }
            catch (Exception e)
            {
                //TODO: add pub/sub for layout notification see Main.Layout.AddNotification
                dispatcher.Dispatch(new DialPlanCampaignGetAllFailureAction(e.Message));
            }
        }

        
    }
}
