using System.Collections.Generic;
using Fluxor;
using PbxHub.Common.Campaigns;

namespace PbxHub.Admin.App.Pages.Campaigns.Store
{
    public record CampaignState(
        int ClientId,
        List<Campaign> Campaigns,
        bool IsLoading = false
    );

    public class CampaignFeature : Feature<CampaignState>
    {
        public override string GetName() => "Dial Plan Campaigns";

        protected override CampaignState GetInitialState() => new(default, new());
    }

    #region Actions

    public record CampaignGetAllAction(int ClientId)
    {
        public record Success(List<Campaign> Campaigns);

        public record Failure(string ErrorMessage);
    }

    public record CampaignAddEditAction(AddEditCampaignCommand Model)
    {
        public record Success();

        public record Failure(string ErrorMessage);
    }

    public record CampaignDeleteAction(Campaign Campaign)
    {
        public record Success();

        public record Failure(string ErrorMessage);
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
        ) => state with { IsLoading = false };

        #endregion

        #region AddEditCampaign

        [ReducerMethod]
        public static CampaignState OnAddEditCampaign(
            CampaignState state,
            CampaignAddEditAction _
        ) => state with { IsLoading = true };

        [ReducerMethod]
        public static CampaignState OnAddEditCampaignSuccess(
            CampaignState state,
            CampaignAddEditAction.Success _
        ) => state with { IsLoading = false };

        [ReducerMethod]
        public static CampaignState OnAddEditCampaignFailure(
            CampaignState state,
            CampaignAddEditAction.Failure _
        ) => state with { IsLoading = false };

        #endregion

        #region Delete

        [ReducerMethod]
        public static CampaignState OnDeleteCampaignAction(
            CampaignState state,
            CampaignDeleteAction _
        ) => state with { IsLoading = true };
        
        [ReducerMethod]
        public static CampaignState OnDeleteCampaignAction(
            CampaignState state,
            CampaignDeleteAction.Success _
        ) => state with { IsLoading = false };

        [ReducerMethod]
        public static CampaignState OnDeleteCampaignAction(
            CampaignState state,
            CampaignDeleteAction.Failure _
        ) => state with { IsLoading = false };


        #endregion
    }
}