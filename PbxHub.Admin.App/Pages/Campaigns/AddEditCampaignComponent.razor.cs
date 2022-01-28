using System.Collections.Generic;
using System.Threading.Tasks;
using Fluxor.Blazor.Web.Components;
using Microsoft.AspNetCore.Components;
using MudBlazor;
using PbxHub.Admin.App.Dialogs.Shared;
using PbxHub.Common.CallerIdPools;
using PbxHub.Common.Campaigns;
using PbxHub.Common.Queues;
using PbxHub.Common.Sounds;

namespace PbxHub.Admin.App.Pages.Campaigns
{
    public class AddEditCampaignBase : FluxorComponent
    {
        [Inject] protected IDialogService DialogService { get; set; }

        [Parameter] public EventCallback<AddEditCampaignCommand> OnSubmit { get; set; }

        [Parameter] public EventCallback OnCancel { get; set; }

        [Parameter] public AddEditCampaignCommand AddEditModel { get; set; } = new();

        protected MudForm Form { get; set; }
        protected readonly AddEditCampaignValidator AddEditCampaignValidator = new();
        private static DialogOptions DefaultDialogOptions =>  new() { MaxWidth = MaxWidth.Medium, FullWidth = true };
        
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
            var parameters = new DialogParameters
                { ["ClientId"] = AddEditModel.ClientId, ["CurrentSound"] = AddEditModel.SoundFile };
            var dialog = DialogService.Show<SelectSoundFileDlg>(null, parameters, DefaultDialogOptions);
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

            var parameters = new DialogParameters
                { ["ClientId"] = AddEditModel.ClientId, ["CallerIds"] = callerIdPoolIds, ["IsMultiple"] = false };
            var dialog = DialogService.Show<SelectCallerIdPoolsDlg>(null, parameters, DefaultDialogOptions);
            var result = await dialog.Result;

            if (result.Cancelled) return;

            AddEditModel.CallerIdPool = (CallerIdPool)result.Data;
        }

        protected async Task OnSelectQueue()
        {
            var queueIds = new List<int>();
            if (AddEditModel.Queue != null)
            {
                queueIds.Add(AddEditModel.Queue.queueId);
            }

            var parameters = new DialogParameters
                { ["ClientId"] = AddEditModel.ClientId, ["QueueIds"] = queueIds, ["IsMultiple"] = false };
            var dialog = DialogService.Show<SelectQueuesDlg>(null, parameters);
            var result = await dialog.Result;

            if (result.Cancelled) return;


            AddEditModel.Queue = (Queue)result.Data;
            StateHasChanged();
        }
    }
}