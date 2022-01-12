using System.Collections.Generic;
using Fluxor;
using PbxHub.Admin.App.Pages.Campaigns.Models;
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

    public record CampaignGetAllAction(int ClientId)
    {
        public record Success(List<CampaignVm> Campaigns);
        public record Failure(string ErrorMessage) : FailureAction(ErrorMessage);
    }

    public record CampaignCreateAction(CreateCampaignModel Model)
    {
        public record Success();

        public record Failure(string ErrorMessage) : FailureAction(ErrorMessage);
    }

    #endregion

    public static class CampaignsReducers
    {
        #region GetAll

        [ReducerMethod]
        public static CampaignState OnGetCampaigns(
            CampaignState state,
            CampaignGetAllAction action
        ) => state with { IsLoading = true, ClientId = action.ClientId };

        [ReducerMethod]
        public static CampaignState OnGetCampaignsSuccess(
            CampaignState state,
            CampaignGetAllAction.Success action
        ) => state with { IsLoading = false, Campaigns = action.Campaigns };

        [ReducerMethod]
        public static CampaignState OnGetCampaignsFailure(
            CampaignState state,
            CampaignGetAllAction.Failure action
        ) => state with { IsLoading = false, CurrentErrorMessage = action.ErrorMessage };

        #endregion

        #region CreateCampaign

        [ReducerMethod]
        public static CampaignState OnCreateCampaign(
            CampaignState state,
            CampaignCreateAction _
        ) => state with { IsLoading = true };

        public static CampaignState OnCreateCampaign(
            CampaignState state,
            CampaignCreateAction.Success _
        ) => state with { IsLoading = false };

        public static CampaignState OnCreateCampaign(
            CampaignState state,
            CampaignCreateAction.Failure _
        ) => state with { IsLoading = false };

        #endregion
    }
}