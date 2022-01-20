using System;
using System.Threading.Tasks;
using Fluxor;
using PbxHub.Admin.App.Extensions;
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
                dispatcher.Dispatch(new CampaignGetAllAction.Success(response.UnWrap()));
            }
            catch (Exception ex)
            {
                dispatcher.Dispatch(new NotificationsAction.Add(ex.Message, NotificationType.Error));
                dispatcher.Dispatch(new CampaignGetAllAction.Failure(ex.Message));
            }
        }

        
    }
}
