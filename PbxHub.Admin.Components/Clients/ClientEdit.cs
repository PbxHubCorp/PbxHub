using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using MudBlazor;
using PbxHub.Common;

namespace PbxHub.Admin.Components.Clients
{
    public partial class ClientEdit
    {
        [Parameter]
        public Client ClientModel { get; set; }

        [Parameter]
        public PermissionLevel Permission { get; set; }

        [Parameter]
        public bool Processing { get; set; }

        [Parameter]
        public EventCallback<Client> OnSaveClient { get; set; }

        [Parameter]
        public EventCallback OnDiscardClient { get; set; }

        private MudForm form { get; set; }
        private bool ValidSuccess { get; set; }

        private async Task OnSaveHandler()
        {
            form.Validate();
            if (ValidSuccess)
            {
                await OnSaveClient.InvokeAsync(ClientModel);
            }
        }

        private async Task OnDiscardHandler()
        {
            await OnDiscardClient.InvokeAsync();
        }

        private string ValidateHistories(int value)
        {
            if (value >= 0 && value <= 365)
            {
                return null;
            }
            return "The history is value of 0~365!";
        }
    }
}
