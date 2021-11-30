using Microsoft.AspNetCore.Components;
using System.Collections.Generic;
using System.Threading.Tasks;
using MudBlazor;
using PbxHub.Common.MonitorStorageLocations;
using PbxHub.Common.ToolTip;

namespace PbxHub.Admin.Components.Maintenance
{
    public partial class MonitorStorageLocationEdit
    {
        [Parameter]
        public MonitorStorageLocation MonitorStorageLocationModel { get; set; }

        [Parameter]
        public EventCallback<MonitorStorageLocation> OnSaveMonitorStorageLocation { get; set; }

        [Parameter]
        public EventCallback OnDiscardMonitorStorageLocation { get; set; }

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
                await OnSaveMonitorStorageLocation.InvokeAsync(MonitorStorageLocationModel);
            }
        }

        private async Task OnDiscardHandler()
        {
            await OnDiscardMonitorStorageLocation.InvokeAsync();
        }
    }
}
