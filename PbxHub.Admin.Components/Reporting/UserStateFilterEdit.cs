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
    public partial class UserStateFilterEdit
    {
        [Parameter]
        public UserStateFilter UserStateModel { get; set; }

        [Parameter]
        public EventCallback<UserStateFilter> OnSaveUserStateFilter { get; set; }

        [Parameter]
        public EventCallback OnDiscardUserStateFilter { get; set; }

        [Parameter]
        public EventCallback OnSelectUsers { get; set; }

        [Parameter]
        public EventCallback OnSelectQueues { get; set; }

        [Parameter]
        public EventCallback OnSelectNumbers { get; set; }

        [Parameter]
        public EventCallback OnSelectCallerIds { get; set; }

        [Parameter]
        public List<ToolTip> ToolTips { get; set; }

        private MudForm form { get; set; }
        private bool ValidSuccess { get; set; }

        protected override void OnParametersSet()
        {
            if (UserStateModel == null)
            {
                return;
            }

            if (UserStateModel.filterMode == null)
            {
                UserStateModel.filterMode = new FilterMode();
            }

            if (UserStateModel.states == null)
            {
                UserStateModel.states = new StateFilter();
            }

            if (UserStateModel.callCounts == null)
            {
                UserStateModel.callCounts = new CallCountFilter();
            }

            if (UserStateModel.missedCallCount == null)
            {
                UserStateModel.missedCallCount = new CallCountState();
            }

            if (UserStateModel.answeredCallCount == null)
            {
                UserStateModel.answeredCallCount = new CallCountState();
            }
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

        private async Task OnSubmitHandler()
        {
            await form.Validate();
            if (ValidSuccess)
            {
                await OnSaveUserStateFilter.InvokeAsync(UserStateModel);
            }
        }

        private async Task OnDiscardHandler()
        {
            await OnDiscardUserStateFilter.InvokeAsync();
        }

        private async Task OnSelectUsersHandler()
        {
            await OnSelectUsers.InvokeAsync();
        }

        private async Task OnSelectQueuesHandler()
        {
            await OnSelectQueues.InvokeAsync();
        }

        private async Task OnSelectNumbersHandler()
        {
            await OnSelectNumbers.InvokeAsync();
        }

        private async Task OnSelectCallerIdsHandler()
        {
            await OnSelectCallerIds.InvokeAsync();
        }
    }
}
