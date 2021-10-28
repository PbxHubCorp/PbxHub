using Microsoft.AspNetCore.Components;
using System.Collections.Generic;
using System.Threading.Tasks;
using MudBlazor;
using PbxHub.Common.CallFlows;
using PbxHub.Common.Shared;

namespace PbxHub.Admin.Components.CallFlows
{
    public partial class CallFlowEdit
    {
        [Parameter]
        public CallFlow CallFlowModel { get; set; }

        [Parameter]
        public List<PbxTimeZone> PbxTimeZones { get; set; }

        [Parameter]
        public EventCallback<Step> OnEditStep { get; set; }

        [Parameter]
        public EventCallback<Step> OnDeleteStep { get; set; }
        
        [Parameter]
        public EventCallback<Extension> OnEditExtension { get; set; }

        [Parameter]
        public EventCallback<Extension> OnDeleteExtension { get; set; }

        [Parameter]
        public EventCallback OnEditCallFlowName { get; set; }

        [Inject]
        public IDialogService DialogService { get; set; }

        private List<Step> Steps { get; set; }
        private List<Extension> Extensions { get; set; }

        protected override void OnParametersSet()
        {
            if (CallFlowModel != null)
            {
                Steps = CallFlowModel.steps;
                Extensions = CallFlowModel.extensions;
            }
            base.OnParametersSet();
        }

        private async Task OnEditStepHandler(Step step)
        {
            await OnEditStep.InvokeAsync(step);
        }

        private async Task OnDeleteStepHandler(Step step)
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

            await OnDeleteStep.InvokeAsync(step);
        }

        private async Task OnEditExtensionHandler(Extension extension)
        {
            await OnEditExtension.InvokeAsync(extension);
        }

        private async Task OnDeleteExtensionHandler(Extension extension)
        {
            if (extension == null)
            {
                return;
            }

            await OnDeleteExtension.InvokeAsync(extension);
        }

        private async Task OnEditNameHandler()
        {
            await OnEditCallFlowName.InvokeAsync();
        }
    }
}