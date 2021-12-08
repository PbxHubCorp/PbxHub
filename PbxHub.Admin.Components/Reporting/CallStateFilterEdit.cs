using Microsoft.AspNetCore.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MudBlazor;
using PbxHub.Common.Reporting;
using PbxHub.Common.ToolTip;

namespace PbxHub.Admin.Components.Reporting
{
    public partial class CallStateFilterEdit
    {
        [Parameter]
        public CallStateFilter CallStateModel { get; set; }

        [Parameter]
        public EventCallback<CallStateFilter> OnSaveCallStateFilter { get; set; }

        [Parameter]
        public EventCallback OnDiscardCallStateFilter { get; set; }

        [Parameter]
        public EventCallback OnSelectUsers { get; set; }

        [Parameter]
        public EventCallback OnSelectQueues { get; set; }

        [Parameter]
        public EventCallback OnSelectCallFlows { get; set; }

        [Parameter]
        public EventCallback OnSelectNumbers { get; set; }

        [Parameter]
        public EventCallback OnSelectCallerIds { get; set; }

        [Parameter]
        public EventCallback OnSelectFields { get; set; }

        [Parameter]
        public EventCallback OnSelectSegmentFields { get; set; }

        [Parameter]
        public List<ToolTip> ToolTips { get; set; }

        private MudForm form { get; set; }
        private bool ValidSuccess { get; set; }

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

        private async Task OnSubmitHandler()
        {
            await form.Validate();
            if (ValidSuccess)
            {
                await OnSaveCallStateFilter.InvokeAsync(CallStateModel);
            }
        }

        private async Task OnDiscardHandler()
        {
            await OnDiscardCallStateFilter.InvokeAsync();
        }

        private async Task OnSelectUsersHandler()
        {
            await OnSelectUsers.InvokeAsync();
        }

        private async Task OnSelectQueuesHandler()
        {
            await OnSelectQueues.InvokeAsync();
        }

        private async Task OnSelectCallFlowsHandler()
        {
            await OnSelectCallFlows.InvokeAsync();
        }

        private async Task OnSelectNumbersHandler()
        {
            await OnSelectNumbers.InvokeAsync();
        }

        private async Task OnSelectCallerIdsHandler()
        {
            await OnSelectCallerIds.InvokeAsync();
        }

        private async Task OnSelectFieldsHandler()
        {
            await OnSelectFields.InvokeAsync();
        }

        private async Task OnSelectSegmentFieldsHandler()
        {
            await OnSelectSegmentFields.InvokeAsync();
        }
    }
}
