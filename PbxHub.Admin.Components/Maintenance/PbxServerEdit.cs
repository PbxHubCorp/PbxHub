using Microsoft.AspNetCore.Components;
using System;
using System.Threading.Tasks;
using MudBlazor;
using PbxHub.Common.PbxServers;

namespace PbxHub.Admin.Components.Maintenance
{
    public partial class PbxServerEdit
    {
        [Parameter]
        public PbxServer ServerModel { get; set; }

        [Parameter]
        public EventCallback<PbxServer> OnSaveServer { get; set; }

        [Parameter]
        public EventCallback OnDiscardServer { get; set; }

        private MudForm form { get; set; }
        private bool ValidSuccess { get; set; }
        private DateTime LastStartDateTime { get; set; }

        protected override void OnParametersSet()
        {
            if (ServerModel != null)
            {
                if (ServerModel.lastStartDateTime == null || ServerModel.lastStartDateTime.Value.ToString() == "0001-01-01T00:00:00")
                {
                    LastStartDateTime = DateTime.UtcNow;
                }
                else
                {
                    DateTime entryDate;
                    DateTime.TryParse(ServerModel.lastStartDateTime.Value.ToString(), out entryDate);
                    LastStartDateTime = entryDate;
                }
            }
            base.OnParametersSet();
        }

        private async Task OnSubmitHandler()
        {
            await form.Validate();
            if (ValidSuccess)
            {
                await OnSaveServer.InvokeAsync(ServerModel);
            }
        }

        private async Task OnDiscardHandler()
        {
            await OnDiscardServer.InvokeAsync();
        }
    }
}
