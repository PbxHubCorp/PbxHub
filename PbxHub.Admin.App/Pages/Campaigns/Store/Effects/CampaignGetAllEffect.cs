using System;
using System.Threading.Tasks;
using Fluxor;
using Microsoft.AspNetCore.Components;
using PbxHub.Admin.App.Helpers;
using PbxHub.Admin.App.Services;

namespace PbxHub.Admin.App.Pages.Campaigns.Store.Effects
{
    public class CampaignGetAllEffect : Effect<CampaignGetAllAction>
    {
        private readonly ICampaignService _campaignService;

        public CampaignGetAllEffect(ICampaignService campaignService)
        {
            _campaignService = campaignService;
        }

        public override async Task HandleAsync(CampaignGetAllAction action, IDispatcher dispatcher)
        {
            try
            {
                var response = await _campaignService.GetCampaignsForClientAsync(action.ClientId);

                dispatcher.Dispatch(response.Succeeded
                    ? new CampaignGetAllAction.Success(response.Data)
                    : new CampaignGetAllAction.Failure(response.Error));
            }
            catch (Exception e)
            {
                dispatcher.Dispatch(new CampaignGetAllAction.Failure("A server error occurred. Unable to get campaigns!"));
            }
        }
    }

    public class CampaignGetAllFailureEffect : Effect<CampaignGetAllAction.Failure>
    {
        private readonly NavigationManager _navManager;

        public CampaignGetAllFailureEffect(NavigationManager navManager)
            => _navManager = navManager;

        public override Task HandleAsync(CampaignGetAllAction.Failure action, IDispatcher dispatcher)
        {
            _navManager.NavigateTo($"{_navManager.BaseUri}error/500");
            dispatcher.Dispatch(new NotificationsAction.Add(action.ErrorMessage, NotificationType.Error));
            return Task.CompletedTask;
        }
    }
}