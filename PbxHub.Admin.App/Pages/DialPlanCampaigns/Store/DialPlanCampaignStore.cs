using Fluxor;
using PbxHub.Common.DialPlanCampaigns;
using PbxHub.Admin.Components.Common.StateManagement;
using System.Collections.Generic;

namespace PbxHub.Admin.App.Pages.DialPlanCampaigns.Store
{
    public record DialPlanCampaignState(
        int ClientId,
        List<DialPlanCampaignVm> DialPlanCampaigns,
        bool IsLoading = false,
        string? CurrentErrorMessage = null
    ) : RootState(IsLoading, CurrentErrorMessage);

    public class DialPlanCampaignFeature : Feature<DialPlanCampaignState>
    {
        public override string GetName() => "Dial Plan Campaigns";

        protected override DialPlanCampaignState GetInitialState() => new(default, new());
    }

    #region Actions
    public record DialPlanCampaignGetAllAction(int ClientId);

    public record DialPlanCampaignGetAllSuccessAction(List<DialPlanCampaignVm> DialPlanCampaigns);

    public record DialPlanCampaignGetAllFailureAction(string ErrorMessage) : FailureAction(ErrorMessage);

    #endregion

    public static class DialPlanCampaignsReducers
    {
        [ReducerMethod]
        public static DialPlanCampaignState OnGetCampaigns(
            DialPlanCampaignState state,
            DialPlanCampaignGetAllAction action
        ) => state with { IsLoading = true, ClientId = action.ClientId };

        [ReducerMethod]
        public static DialPlanCampaignState OnGetCampaignsSuccess(
            DialPlanCampaignState state,
            DialPlanCampaignGetAllSuccessAction action
        ) => state with { IsLoading = false, DialPlanCampaigns = action.DialPlanCampaigns };

        [ReducerMethod]
        public static DialPlanCampaignState OnGetCampaignsFailure(
            DialPlanCampaignState state,
            DialPlanCampaignGetAllFailureAction action
        ) => state with { IsLoading = false, CurrentErrorMessage = action.ErrorMessage };
    }
}