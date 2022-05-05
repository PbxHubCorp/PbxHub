using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MudBlazor;
using PbxHub.Admin.App.Dialogs.Shared;
using PbxHub.Admin.App.Helpers;
using PbxHub.Admin.App.Services;
using PbxHub.Admin.App.Shared;
using PbxHub.Common.CallerIdPools;
using PbxHub.Common.Campaigns;
using PbxHub.Common.Clients;
using PbxHub.Common.Queues;
using PbxHub.Common.Sounds;

namespace PbxHub.Admin.App.Pages.Campaigns
{
    public partial class AddEditCampaignComponent
    {
        [CascadingParameter]
        public MainLayout Layout { get; set; }
        
        [CascadingParameter]
        public Error Error { get; set; }

        [CascadingParameter]
        private Task<AuthenticationState> AuthenticationStateTask { get; set; }

        [Parameter] public int ClientId { get; set; }
        [Parameter] public int CampaignId { get; set; } = 0;
        
        [Inject] private NavigationManager Nav { get; set; }
        [Inject] private IDialogService DialogService { get; set; }
        [Inject] private ICampaignService CampaignService { get; set; }
        [Inject] private IClientsService ClientsService { get; set; }
        public AddEditCampaignCommand AddEditModel { get; set; } = new();

        private bool IsLoading = true;
        private MudForm Form { get; set; }
        private readonly AddEditCampaignValidator AddEditCampaignValidator = new();
        private static DialogOptions DefaultDialogOptions =>  new() { MaxWidth = MaxWidth.Medium, FullWidth = true };
        private bool _isFeatureEnabled;
        private Client _client = new();
        
        protected override async Task OnInitializedAsync()
        {
            await GetClientInfoAsync();
        }
        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (!firstRender) return;

            var user = (await AuthenticationStateTask).User;
            _isFeatureEnabled = FeaturePermissions.CanAccessDialer(IdentityHelpers.GetUserRole(user), _client);
            
            if (_isFeatureEnabled)
            {
                await GetModel();       
            }
            IsLoading = false;

            StateHasChanged();
        }

        private async Task GetClientInfoAsync()
        {
            try
            {
                _client = (await ClientsService.GetClientAsync(ClientId)).Data;
            }
            catch (Exception e)
            {
                Error.ProcessError(e);
            }
        }

        private async Task GetModel()
        {
            if (CampaignId > 0)
            {
                try
                {
                    var response = await CampaignService.GetByIdAsync(ClientId, CampaignId);
                    if (!response.Succeeded)
                    {
                        await Layout.AddNotification(response.Error, NotificationType.Error);
                    }

                    AddEditModel = AddEditCampaignCommand.FromModel(response.Data);
                }
                catch (Exception e)
                {
                    await Layout.AddNotification("A server error occurred. Unable to get campaign!",
                        NotificationType.Error);
                    Error.ProcessError(e);
                }
            }
            else
            {
                AddEditModel = AddEditCampaignCommand.Create(ClientId);
            }

            IsLoading = false;
            await InvokeAsync(StateHasChanged);
        }

        private async Task OnSubmitHandler()
        {
            await Form.Validate();
            if (!Form.IsValid) return;

            IsLoading = true;
            
            try
            {
                var response = await CampaignService.SaveAsync(ClientId, AddEditModel);
                if (!response.Succeeded)
                {
                    await Layout.AddNotification(response.Error, NotificationType.Error);
                }
                else
                {
                    await Layout.AddNotification("Campaign saved successfully!", NotificationType.Success);
                    
                }
            }
            catch (Exception e)
            {
                await Layout.AddNotification("A server error occurred. Unable to save campaign!", NotificationType.Error);
                Error.ProcessError(e);
            }

            IsLoading = false;
            await InvokeAsync(StateHasChanged);
        }

        private Task OnCancelHandler()
        {
            Nav.NavigateTo($"{Nav.BaseUri}client/{ClientId}/campaigns/");
            return Task.CompletedTask;
        }

        private async Task OnSelectSoundFile()
        {
            var parameters = new DialogParameters
                { ["ClientId"] = AddEditModel.ClientId, ["CurrentSound"] = AddEditModel.SoundFile?.soundId };
            var dialog = DialogService.Show<SelectSoundFileDlg>(null, parameters, DefaultDialogOptions);
            var result = await dialog.Result;

            if (result.Cancelled) return;

            AddEditModel.SoundFile = (GreetingSound)result.Data;
        }

        private async Task OnSelectCallerIdPool()
        {
            var callerIdPoolIds = new List<int>();
            if (AddEditModel.CallerIdPool != null)
            {
                callerIdPoolIds.Add(AddEditModel.CallerIdPool.poolId);
            }

            var parameters = new DialogParameters
                { ["ClientId"] = AddEditModel.ClientId, ["CallerIds"] = callerIdPoolIds, ["IsMultiple"] = false };
            var dialog = DialogService.Show<SelectCallerIdPoolsDlg>(null, parameters, DefaultDialogOptions);
            var result = await dialog.Result;

            if (result.Cancelled) return;

            AddEditModel.CallerIdPool = (CallerIdPool)result.Data;
        }

        private async Task OnSelectQueue()
        {
            var queueIds = new List<int>();
            if (AddEditModel.Queue != null)
            {
                queueIds.Add(AddEditModel.Queue.queueId);
            }

            var parameters = new DialogParameters
                { ["ClientId"] = AddEditModel.ClientId, ["CurrentQueues"] = queueIds, ["IsMultiple"] = false };
            var dialog = DialogService.Show<SelectQueuesDlg>(null, parameters);
            var result = await dialog.Result;

            if (result.Cancelled) return;


            AddEditModel.Queue = (Queue)result.Data;
            StateHasChanged();
        }
    }
}