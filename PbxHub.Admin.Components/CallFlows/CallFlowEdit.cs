using Microsoft.AspNetCore.Components;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using MudBlazor;
using PbxHub.Common.CallFlows;
using PbxHub.Common.Shared;
using PbxHub.Common.ToolTip;

namespace PbxHub.Admin.Components.CallFlows
{
    public partial class CallFlowEdit
    {
        [Parameter]
        public CallFlow CallFlowModel { get; set; }

        [Parameter]
        public List<PbxTimeZone> PbxTimeZones { get; set; }

        [Parameter]
        public EventCallback<string> OnNewStep { get; set; }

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

        [Parameter]
        public List<ToolTip> ToolTips { get; set; }

        private Dictionary<string, List<Step>> Steps { get; set; }
        private List<Extension> Extensions { get; set; }

        protected override void OnParametersSet()
        {
            if (CallFlowModel != null)
            {
                Arranges(CallFlowModel.steps, CallFlowModel.extensions);
            }
            base.OnParametersSet();
        }

        private string GetToolTip(string name)
        {
            if (ToolTips == null)
            {
                return string.Empty;
            }

            var tooltip = ToolTips.Find(x => x.name.ToLower() == name.ToLower());

            if (tooltip == null)
            {
                return string.Empty;
            }
            else
            {
                return tooltip.description;
            }
        }

        protected void Arranges(List<Step> steps, List<Extension> extensions)
        {
            Steps = new Dictionary<string, List<Step>>();
            Extensions = new List<Extension>();

            extensions = (extensions.OrderByDirection(SortDirection.Ascending, e => e.name)).ToList();
            var extension = extensions.Find(e => e.name.ToLower() == "start");
            Extensions.Add(extension);

            foreach(var ex in extensions)
            {
                if (ex.name.ToLower() == "start")
                {
                    continue;
                }
                Extensions.Add(ex);
            }

            foreach(var ex in Extensions)
            {
                var exSteps = steps
                    .FindAll(s => s.stepExtensionName.ToLower() == ex.name)
                    .OrderByDirection(SortDirection.Ascending, st => st.stepNumber)
                    .ToList();

                Steps[ex.name] = exSteps;
            }
        }

        private async Task OnNewStepHandler(string extensionName)
        {
            await OnNewStep.InvokeAsync(extensionName);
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