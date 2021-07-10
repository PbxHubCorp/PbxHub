using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using MudBlazor;
using PbxHub.Common;

namespace PbxHub.Admin.Components.CallFlows
{
    public partial class CallFlowEdit
    {
        [Parameter]
        public CallFlow CallFlowModel { get; set; }

        [Parameter]
        public List<PbxTimeZone> PbxTimeZones { get; set; }

        [Parameter]
        public List<DestinationType> DestinationTypes { get; set; }

        [Parameter]
        public List<User> VoicemailUsers { get; set; } = new List<User>();

        [Parameter]
        public List<AutoAttendant> AutoAttendants { get; set; } = new List<AutoAttendant>();

        [Parameter]
        public List<CallFlow> CallFlows { get; set; } = new List<CallFlow>();

        [Parameter]
        public List<Queue> Queues { get; set; } = new List<Queue>();

        [Parameter]
        public EventCallback<Step> OnCreateStep { get; set; }

        [Parameter]
        public EventCallback<Step> OnEditStep { get; set; }

        [Parameter]
        public EventCallback<int> OnDeleteStep { get; set; }
        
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

        private List<Step> Steps { get; set; }
        private List<Extension> Extensions { get; set; }
        private MudMessageBox MBox1 { get; set; }
        private MudMessageBox MBox2 { get; set; }
        private Step SelectedStep { get; set; }
        private Extension SelectedExtesion { get; set; }

        protected override void OnParametersSet()
        {
            if (CallFlowModel != null)
            {
                Steps = CallFlowModel.steps;
                Extensions = CallFlowModel.extensions;
            }
            base.OnParametersSet();
        }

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
            Step stepModel = new Step
            {
                application = CallFlowApplication.NoOp,
                applicationName = CallFlowApplication.NoOp.ToString(),
                stepNumber = 1,
                stepExtension = Extensions.Find(x => x.name.ToLower() == "start"),
            };
            var parameters = new DialogParameters {
                ["Extensions"] = CallFlowModel.extensions,
                ["StepModel"] = stepModel,
                ["DestinationTypes"] = DestinationTypes,
                ["VoicemailUsers"] = VoicemailUsers,
                ["AutoAttendants"] = AutoAttendants,
                ["CallFlows"] = CallFlows,
                ["Queues"] = Queues
            };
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
            if (step.application == CallFlowApplication.NoOp)
            {
                var parameters = new DialogParameters {
                    ["Title"] = $"Step {step.stepNumber} {step.stepExtensionName}",
                    ["Extensions"] = CallFlowModel.extensions,
                    ["StepModel"] = step,
                    ["DestinationTypes"] = DestinationTypes,
                    ["VoicemailUsers"] = VoicemailUsers,
                    ["AutoAttendants"] = AutoAttendants,
                    ["CallFlows"] = CallFlows,
                    ["Queues"] = Queues
                };
                var dialog = DialogService.Show<EditStepNoOpDlg>(null, parameters);
                var result = await dialog.Result;
                if (!result.Cancelled)
                {
                    step = (Step)result.Data;
                    await OnEditStep.InvokeAsync(step);
                }
            }

            if (step.application == CallFlowApplication.TimeCheck)
            {
                var parameters = new DialogParameters {
                    ["Title"] = $"Step {step.stepNumber} {step.stepExtensionName}",
                    ["Extensions"] = CallFlowModel.extensions,
                    ["StepModel"] = step
                };
                var dialog = DialogService.Show<EditStepTimecheckDlg>(null, parameters);
                var result = await dialog.Result;
                if (!result.Cancelled)
                {
                    step = (Step)result.Data;
                    await OnEditStep.InvokeAsync(step);
                }
            }

            if (step.application == CallFlowApplication.Destination)
            {
                var parameters = new DialogParameters {
                    ["Title"] = $"Step {step.stepNumber} {step.stepExtensionName}",
                    ["StepModel"] = step,
                    ["DestinationTypes"] = DestinationTypes,
                    ["VoicemailUsers"] = VoicemailUsers,
                    ["AutoAttendants"] = AutoAttendants,
                    ["CallFlows"] = CallFlows,
                    ["Queues"] = Queues
                };
                var dialog = DialogService.Show<EditStepDestinationDlg>(null, parameters);
                var result = await dialog.Result;
                if (!result.Cancelled)
                {
                    step = (Step)result.Data;
                    await OnEditStep.InvokeAsync(step);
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

        private async Task ShowEditNameDlg()
        {
            var parameters = new DialogParameters { ["CallFlowModel"] = CallFlowModel, ["PbxTimeZones"] = PbxTimeZones };
            var dialog = DialogService.Show<EditCallFlowNameDlg>(null, parameters);
            var result = await dialog.Result;
            if (!result.Cancelled)
            {
                StateHasChanged();
            }
        }

        private async Task OnSubmitHandler()
        {
            await OnSaveCallFlow.InvokeAsync(CallFlowModel);
        }

    }
}