using Microsoft.AspNetCore.Components;
using System;
using System.Threading.Tasks;
using MudBlazor;
using PbxHub.Common.MonitorStorageLocations;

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

        private MudForm form { get; set; }
        private bool ValidSuccess { get; set; }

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
