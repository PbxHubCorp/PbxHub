using System.Collections.Generic;
using Fluxor;
using PbxHub.Admin.Components.Common.StateManagement;
using PbxHub.Common.Campaigns;

namespace PbxHub.Admin.App.Pages.Campaigns.Store
{
    public record CampaignState(
        int ClientId,
        List<CampaignVm> Campaigns,
        bool IsLoading = false,
        string? CurrentErrorMessage = null
    ) : RootState(IsLoading, CurrentErrorMessage);

    public class CampaignFeature : Feature<CampaignState>
    {
        public override string GetName() => "Dial Plan Campaigns";

        protected override CampaignState GetInitialState() => new(default, new());
    }

    #region Actions
    public record CampaignGetAllAction(int ClientId);

    public record CampaignGetAllSuccessAction(List<CampaignVm> Campaigns);

    public record CampaignGetAllFailureAction(string ErrorMessage) : FailureAction(ErrorMessage);

    #endregion

    public static class CampaignsReducers
    {
        [ReducerMethod]
        public static CampaignState OnGetCampaigns(
            CampaignState state,
            CampaignGetAllAction action
        ) => state with { IsLoading = true, ClientId = action.ClientId };

        [ReducerMethod]
        public static CampaignState OnGetCampaignsSuccess(
            CampaignState state,
            CampaignGetAllSuccessAction action
        ) => state with { IsLoading = false, Campaigns = action.Campaigns };

        [ReducerMethod]
        public static CampaignState OnGetCampaignsFailure(
            CampaignState state,
            CampaignGetAllFailureAction action
        ) => state with { IsLoading = false, CurrentErrorMessage = action.ErrorMessage };
    }
}