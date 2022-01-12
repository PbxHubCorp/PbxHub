using System;
using System.Threading.Tasks;
using Fluxor;
using PbxHub.Admin.App.Extensions;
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
                dispatcher.Dispatch(new CampaignGetAllSuccessAction(response.UnWrap()));
            }
            catch (Exception e)
            {
                //TODO: add pub/sub for layout notification see Main.Layout.AddNotification
                dispatcher.Dispatch(new CampaignGetAllFailureAction(e.Message));
            }
        }

        
    }
}
