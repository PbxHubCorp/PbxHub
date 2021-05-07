using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using PbxHub.Common;

namespace PbxHub.Admin.Components.Clients
{
    public partial class ClientList
    {
        [Parameter]
        public List<Client> Clients { get; set; }

        [Parameter]
        public string SearchText { get; set; }

        [Parameter]
        public EventCallback<int> OnClientDeleted { get; set; }        

        private async Task DeleteClient(int clientId)
        {
            await OnClientDeleted.InvokeAsync(clientId);
        }
    }
}
