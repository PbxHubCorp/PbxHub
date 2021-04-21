using Microsoft.AspNetCore.Components;
using PbxHub.Common;
using System.Threading.Tasks;

namespace PbxHub.Admin.Components.Clients
{
    public partial class ClientEdit
    {
        [Parameter]
        public EventCallback<Client> OnSaveClient { get; set; }

        [Parameter]
        public EventCallback OnDiscardClient { get; set; }

        [Parameter]
        public Client ClientModel { get; set; }

        protected async Task OnSaveHandler()
        {
            await OnSaveClient.InvokeAsync(ClientModel);
        }

        protected async Task OnDiscardHandler()
        {
            await OnDiscardClient.InvokeAsync();
        }
    }
}
