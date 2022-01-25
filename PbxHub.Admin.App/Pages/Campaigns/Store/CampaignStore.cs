using System.Collections.Generic;
using Fluxor;
using PbxHub.Common.Campaigns;

namespace PbxHub.Admin.App.Pages.Campaigns.Store
{
    public record CampaignState(
        int ClientId,
        List<Campaign> Campaigns,
        AddEditCampaignCommand AddEditModel,
        CampaignViewStatus Status = CampaignViewStatus.IsLoading 
    );

    public enum CampaignViewStatus
    {
        IsLoading,
        IsInitialized,
        IsEditing
    }

    public class CampaignFeature : Feature<CampaignState>
    {
        public override string GetName() => "Dial Plan Campaigns";

        protected override CampaignState GetInitialState() => new(default, new(), null);
    }

    #region Actions

    public record CampaignGetAllAction(int ClientId)
    {
        public record Success(List<Campaign> Campaigns);

        public record Failure(string ErrorMessage);
    }

    public abstract record CampaignAddEditAction()
    {
        public record Add();
        public record Edit(Campaign context);

        public record Save(AddEditCampaignCommand Model);

        public record Cancel();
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
        ) => state with { Status = CampaignViewStatus.IsLoading, ClientId = action.ClientId };

        [ReducerMethod]
        public static CampaignState OnGetCampaignsSuccess(
            CampaignState state,
            CampaignGetAllAction.Success action
        ) => state with { Status = CampaignViewStatus.IsInitialized, Campaigns = action.Campaigns };

        [ReducerMethod]
        public static CampaignState OnGetCampaignsFailure(
            CampaignState state,
            CampaignGetAllAction.Failure action
        ) => state with { Status = CampaignViewStatus.IsInitialized };

        #endregion

        #region AddEditCampaign
        
        [ReducerMethod]
        public static CampaignState OnAddEditCampaignAdd(
            CampaignState state,
            CampaignAddEditAction.Add _
        ) => state with { Status = CampaignViewStatus.IsEditing, AddEditModel = AddEditCampaignCommand.Create(state.ClientId) };
        
        [ReducerMethod]
        public static CampaignState OnAddEditCampaignEdit(
            CampaignState state,
            CampaignAddEditAction.Edit action
        ) => state with { Status = CampaignViewStatus.IsEditing, AddEditModel = AddEditCampaignCommand.FromModel(action.context)};
        
        [ReducerMethod]
        public static CampaignState OnAddEditCampaignSave(
            CampaignState state,
            CampaignAddEditAction.Save _
        ) => state with { Status = CampaignViewStatus.IsEditing };
        
        [ReducerMethod]
        public static CampaignState OnAddEditCampaignCancel(
            CampaignState state,
            CampaignAddEditAction.Cancel _
        ) => state with { Status = CampaignViewStatus.IsInitialized, AddEditModel = null };

        [ReducerMethod]
        public static CampaignState OnAddEditCampaignSuccess(
            CampaignState state,
            CampaignAddEditAction.Success _
        ) => state with { Status = CampaignViewStatus.IsInitialized, AddEditModel = null};

        [ReducerMethod]
        public static CampaignState OnAddEditCampaignFailure(
            CampaignState state,
            CampaignAddEditAction.Failure _
        ) => state with { Status = CampaignViewStatus.IsInitialized, AddEditModel = null };

        #endregion

        #region Delete

        [ReducerMethod]
        public static CampaignState OnDeleteCampaignAction(
            CampaignState state,
            CampaignDeleteAction _
        ) => state with { Status = CampaignViewStatus.IsLoading};
        
        [ReducerMethod]
        public static CampaignState OnDeleteCampaignAction(
            CampaignState state,
            CampaignDeleteAction.Success _
        ) => state with { Status = CampaignViewStatus.IsInitialized };

        [ReducerMethod]
        public static CampaignState OnDeleteCampaignAction(
            CampaignState state,
            CampaignDeleteAction.Failure _
        ) => state with { Status = CampaignViewStatus.IsInitialized };


        #endregion
    }
}