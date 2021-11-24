using Microsoft.AspNetCore.Components;
using System.Threading.Tasks;
using MudBlazor;
using PbxHub.Common.StaticPeers;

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

        private MudForm form { get; set; }
        private bool ValidSuccess { get; set; }

        protected override void OnParametersSet()
        {
            base.OnParametersSet();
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
