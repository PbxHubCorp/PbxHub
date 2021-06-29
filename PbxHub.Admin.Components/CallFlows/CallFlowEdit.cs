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
        public EventCallback<Step> OnDeleteStep { get; set; }

        [Parameter]
        public EventCallback<Extension> OnDeleteExtension { get; set; }

        [Inject]
        public IDialogService DialogService { get; set; }

        private MudMessageBox MBox1 { get; set; }
        private MudMessageBox MBox2 { get; set; }
        private Step SelectedStep { get; set; }
        private Extension SelectedExtesion { get; set; }

        private async Task DeleteStep(Step step)
        {
            SelectedStep = step;
            bool? result = await MBox1.Show();
            if (result != null)
            {
                await OnDeleteStep.InvokeAsync(SelectedStep);
            }
        }

        private async Task DeleteExtension(Extension extension)
        {
            SelectedExtesion = extension;
            bool? result = await MBox2.Show();
            if (result != null)
            {
                await OnDeleteExtension.InvokeAsync(extension);
            }
        }

        private async Task ShowNewStepDlg()
        {
            var dialog = DialogService.Show<NewStepDlg>(null);
            var result = await dialog.Result;
            if (!result.Cancelled)
            {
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
    }
}
