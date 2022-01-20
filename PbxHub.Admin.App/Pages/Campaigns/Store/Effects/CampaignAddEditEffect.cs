using System;
using System.Threading.Tasks;
using Fluxor;
using PbxHub.Admin.App.Helpers;
using PbxHub.Admin.App.Services;

namespace PbxHub.Admin.App.Pages.Campaigns.Store.Effects
{
    public class CampaignAddEditEffect : Effect<CampaignAddEditAction>
    {
        private readonly IState<CampaignState> _state;
        private readonly ICampaignService _campaignService;

        public CampaignAddEditEffect(IState<CampaignState> state, ICampaignService campaignService)
        {
            _state = state;
            _campaignService = campaignService;
        }

        public override async Task HandleAsync(CampaignAddEditAction action, IDispatcher dispatcher)
        {
            try
            {
                var response = await _campaignService.SaveAsync(_state.Value.ClientId, action.Model);

                dispatcher.Dispatch(response.Succeeded
                    ? new CampaignAddEditAction.Success()
                    : new CampaignAddEditAction.Failure(response.Error));
            }
            catch (Exception e)
            {
                dispatcher.Dispatch(new NotificationsAction.Add(e.Message, NotificationType.Error));
                dispatcher.Dispatch(new CampaignAddEditAction.Failure(e.Message));
            }
        }
    }

    public class CampaignAddEditSuccessEffect : Effect<CampaignAddEditAction.Success>
    {
        private readonly IState<CampaignState> _state;

        public CampaignAddEditSuccessEffect(IState<CampaignState> state)
        {
            _state = state;
        }
        public override Task HandleAsync(CampaignAddEditAction.Success action, IDispatcher dispatcher)
        {
            dispatcher.Dispatch(new NotificationsAction.Add("Campaign saved successfully!", NotificationType.Success));
            dispatcher.Dispatch(new CampaignGetAllAction(_state.Value.ClientId));
            return Task.CompletedTask;
        }
    }

    public class CampaignAddEditFailureEffect : Effect<CampaignAddEditAction.Failure>
    {
        public override Task HandleAsync(CampaignAddEditAction.Failure failure, IDispatcher dispatcher)
        {
            dispatcher.Dispatch(new NotificationsAction.Add(failure.ErrorMessage, NotificationType.Error));
            return Task.CompletedTask;
        }
    }
}