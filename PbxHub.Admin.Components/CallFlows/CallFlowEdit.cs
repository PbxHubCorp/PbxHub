using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using MudBlazor;
using PbxHub.Admin.Components.PopUpBoxes;
using PbxHub.Common;

namespace PbxHub.Admin.Components.CallFlows
{
    public partial class CallFlowEdit
    {
        [Parameter]
        public CallFlow CallFlowModel { get; set; }

        [Parameter]
        public List<Step> Steps { get; set; }

        [Parameter]
        public List<Extension> Extensions { get; set; }

        [Parameter]
        public List<PbxTimeZone> PbxTimeZones { get; set; }

        [Parameter]
        public List<DestinationType> DestinationTypes { get; set; }

        [Parameter]
        public List<User> VoicemailUsers { get; set; }

        [Parameter]
        public EventCallback<int> OnDeleteStep { get; set; }

        [Parameter]
        public EventCallback<Step> OnCreateStep { get; set; }

        [Parameter]
        public EventCallback<Extension> OnCreateExtension { get; set; }

        [Parameter]
        public EventCallback<List<Extension>> OnSaveExtensions { get; set; }

        [Parameter]
        public EventCallback<string> OnDeleteExtension { get; set; }

        [Parameter]
        public EventCallback<CallFlow> OnSaveCallFlow { get; set; }

        [Inject]
        public IDialogService DialogService { get; set; }

        private MudMessageBox MBox1 { get; set; }
        private MudMessageBox MBox2 { get; set; }
        private Step SelectedStep { get; set; }
        private Extension SelectedExtesion { get; set; }

        private async Task DeleteStep(Step step)
        {
            if (step == null)
            {
                return;
            }

            if (step.stepExtensionName.ToLower() == "start")
            {
                List<Step> startSteps = CallFlowModel.steps.FindAll(x => x.stepExtensionName.ToLower() == "start");
                if (startSteps.Count == 1)
                {
                    return;
                }
            }

            SelectedStep = step;
            bool? result = await MBox1.Show();
            if (result != null)
            {
                await OnDeleteStep.InvokeAsync(step.id);
            }
        }

        private async Task DeleteExtension(Extension extension)
        {
            if (extension == null)
            {
                return;
            }

            SelectedExtesion = extension;
            bool? result = await MBox2.Show();
            if (result != null)
            {
                await OnDeleteExtension.InvokeAsync(extension.name);
            }
        }

        private async Task ShowNewStepDlg()
        {
            var parameters = new DialogParameters { ["Extensions"] = CallFlowModel.extensions, ["StepModel"] = new Step(), ["DestinationTypes"] = DestinationTypes, ["VoicemailUsers"] = VoicemailUsers };
            var dialog = DialogService.Show<NewStepDlg>(null, parameters);
            var result = await dialog.Result;
            if (!result.Cancelled)
            {
                Step step = (Step)result.Data;
                await OnCreateStep.InvokeAsync(step);
            }
        }

        private async Task ShowEditStepDlg(Step step)
        {
            if (step.applicationName.ToLower() == "queue")
            {
                var parameters = new DialogParameters { ["Title"] = $"Step {step.stepNumber} {step.stepExtensionName}", ["Step"] = step };
                var dialog = DialogService.Show<EditStepQueueDlg>(null, parameters);
                var result = await dialog.Result;
                if (!result.Cancelled)
                {

                }
            }
            if (step.applicationName.ToLower() == "time check")
            {
                var parameters = new DialogParameters { ["Title"] = $"Step {step.stepNumber} {step.stepExtensionName}", ["Step"] = step };
                var dialog = DialogService.Show<EditStepTimecheckDlg>(null, parameters);
                var result = await dialog.Result;
                if (!result.Cancelled)
                {

                }
            }
            if (step.applicationName.ToLower() == "voicemail")
            {
                var parameters = new DialogParameters { ["Title"] = $"Step {step.stepNumber} {step.stepExtensionName}", ["Step"] = step };
                var dialog = DialogService.Show<EditStepVoicemailDlg>(null, parameters);
                var result = await dialog.Result;
                if (!result.Cancelled)
                {

                }
            }
        }

        private async Task ShowEditExtensionDlg(Extension extension, bool isEdit = false)
        {
            var parameters = new DialogParameters { ["ExtensionName"] = extension.name };
            var dialog = DialogService.Show<EditExtensionDlg>(null, parameters);
            var result = await dialog.Result;
            if (!result.Cancelled)
            {
                extension.name = (string)result.Data;
                if (isEdit)
                {
                    await OnSaveExtensions.InvokeAsync(CallFlowModel.extensions);
                }
                else
                {
                    await OnCreateExtension.InvokeAsync(extension);
                }
            }
        }

        private async Task OnSubmitHandler()
        {
            await OnSaveCallFlow.InvokeAsync(CallFlowModel);
        }

        private async Task ShowEditNameDlg()
        {
            var parameters = new DialogParameters { ["CallFlowModel"] = CallFlowModel, ["PbxTimeZones"] = PbxTimeZones };
            var dialog = DialogService.Show<EditNameDlg>(null, parameters);
            var result = await dialog.Result;
            if (!result.Cancelled)
            {
                StateHasChanged();
            }
        }
    }
}
