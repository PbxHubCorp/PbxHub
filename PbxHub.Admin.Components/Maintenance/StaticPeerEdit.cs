using Microsoft.AspNetCore.Components;
using System.Threading.Tasks;
using System.Collections.Generic;
using MudBlazor;
using PbxHub.Common.StaticPeers;
using PbxHub.Common.ToolTip;

namespace PbxHub.Admin.Components.Maintenance
{
    public partial class StaticPeerEdit
    {
        [Parameter]
        public StaticPeer StaticPeerModel { get; set; }

        [Parameter]
        public EventCallback<StaticPeer> OnSaveStaticPeer { get; set; }

        [Parameter]
        public EventCallback OnDiscardStaticPeer { get; set; }

        [Parameter]
        public List<ToolTip> ToolTips { get; set; }

        private MudForm form { get; set; }
        private bool ValidSuccess { get; set; }

        protected override void OnParametersSet()
        {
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
                await OnSaveStaticPeer.InvokeAsync(StaticPeerModel);
            }
        }

        private async Task OnDiscardHandler()
        {
            await OnDiscardStaticPeer.InvokeAsync();
        }
    }
}
