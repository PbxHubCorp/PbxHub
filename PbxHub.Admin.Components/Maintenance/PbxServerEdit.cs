using Microsoft.AspNetCore.Components;
using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using MudBlazor;
using PbxHub.Common.PbxServers;
using PbxHub.Common.ToolTip;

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

        [Parameter]
        public List<ToolTip> ToolTips { get; set; }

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
                await OnSaveServer.InvokeAsync(ServerModel);
            }
        }

        private async Task OnDiscardHandler()
        {
            await OnDiscardServer.InvokeAsync();
        }
    }
}
