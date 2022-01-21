using System;
using System.Threading.Tasks;
using Fluxor;
using PbxHub.Admin.App.Helpers;
using PbxHub.Admin.App.Services;

namespace PbxHub.Admin.App.Pages.Campaigns.Store.Effects
{
    public class CampaignDeleteEffect : Effect<CampaignDeleteAction>
    {
        private readonly ICampaignService _campaignService;

        public CampaignDeleteEffect(ICampaignService campaignService)
        {
            _campaignService = campaignService;
        }
        
        public override async Task HandleAsync(CampaignDeleteAction action, IDispatcher dispatcher)
        {
            try
            {
                var response = await _campaignService.DeleteAsync(action.Campaign);
                
                dispatcher.Dispatch(response.Succeeded
                    ? new CampaignDeleteAction.Success() 
                    : new CampaignDeleteAction.Failure(response.Error));
   
            }
            catch (Exception e)
            {
                dispatcher.Dispatch(new CampaignDeleteAction.Failure("A server error occurred. Failed to remove Campaign!"));
            }
        }
    }

    public class CampaignDeleteSuccessEffect : Effect<CampaignDeleteAction.Success>
    {
        private readonly IState<CampaignState> _state;

        public CampaignDeleteSuccessEffect(IState<CampaignState> state)
        {
            _state = state;
        }
        
        public override Task HandleAsync(CampaignDeleteAction.Success action, IDispatcher dispatcher)
        {
            dispatcher.Dispatch(new NotificationsAction.Add("Campaign removed successfully!", NotificationType.Success));
            dispatcher.Dispatch(new CampaignGetAllAction(_state.Value.ClientId));
            return Task.CompletedTask;
        }
    }

    public class CampaignDeleteFailureEffect : Effect<CampaignDeleteAction.Failure>
    {
        public override Task HandleAsync(CampaignDeleteAction.Failure action, IDispatcher dispatcher)
        {
            dispatcher.Dispatch(new NotificationsAction.Add(action.ErrorMessage, NotificationType.Error));
            return Task.CompletedTask;
        }
    }
}