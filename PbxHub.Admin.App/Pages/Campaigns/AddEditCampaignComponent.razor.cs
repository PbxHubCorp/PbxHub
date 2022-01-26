using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Fluxor.Blazor.Web.Components;
using Microsoft.AspNetCore.Components;
using MudBlazor;
using PbxHub.Admin.App.Dialogs.Shared;
using PbxHub.Common.CallerIdPools;
using PbxHub.Common.Campaigns;
using PbxHub.Common.Sounds;

namespace PbxHub.Admin.App.Pages.Campaigns
{
    public class AddEditCampaignBase : FluxorComponent
    {
        [Inject] protected IDialogService DialogService { get; set; }
        
        [Parameter]
        public EventCallback<AddEditCampaignCommand> OnSubmit { get; set; }
        
        [Parameter]
        public EventCallback OnCancel { get; set; }

        [Parameter] public AddEditCampaignCommand AddEditModel { get; set; } = new();

        protected MudForm Form { get; set; }
        protected readonly AddEditCampaignValidator AddEditCampaignValidator = new();
        
        protected override Task OnAfterRenderAsync(bool firstRender)
        {
            Init();

            return base.OnAfterRenderAsync(firstRender);
        }

        private void Init()
        {
        }
        
        protected async Task OnSubmitHandler()
        {
            await Form.Validate();

            if (Form.IsValid)
            {
                await OnSubmit.InvokeAsync(AddEditModel);
            }
        }

        protected async Task OnCancelHandler()
        {
            await OnCancel.InvokeAsync();
        }

        protected async Task OnSelectSoundFile()
        {
            var dialogOptions = new DialogOptions() { MaxWidth = MaxWidth.Medium, FullWidth = true };
            var parameters = new DialogParameters { ["ClientId"] = AddEditModel.ClientId, ["CurrentSound"] = AddEditModel.SoundFile};
            var dialog = DialogService.Show<SelectSoundFileDlg>(null, parameters, dialogOptions);
            var result = await dialog.Result;

            if (result.Cancelled) return;

            AddEditModel.SoundFile = (GreetingSound)result.Data;
        }

        protected async Task OnSelectCallerIdPool()
        {
            var callerIdPoolIds = new List<int>();
            if (AddEditModel.CallerIdPool != null)
            {
                callerIdPoolIds.Add(AddEditModel.CallerIdPool.poolId);
            }
            
            var dialogOptions = new DialogOptions() { MaxWidth = MaxWidth.Medium, FullWidth = true };
            var parameters = new DialogParameters { ["ClientId"] = AddEditModel.ClientId, ["CallerIds"] = callerIdPoolIds, ["IsMultiple"] = false };
            var dialog = DialogService.Show<SelectCallerIdPoolsDlg>(null, parameters, dialogOptions);
            var result = await dialog.Result;

            if (result.Cancelled) return;

            AddEditModel.CallerIdPool = (CallerIdPool)result.Data;
        }
    }
}