using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using PbxHub.Common;

namespace PbxHub.Admin.Components.Clients
{
    public partial class ClientList
    {
        [Parameter]
        public IEnumerable<Client> Clients { get; set; } = new List<Client>();

        [Parameter]
        public EventCallback<int> OnClientDeleted { get; set; }

        protected async Task DeleteClient(int clientId)
        {
            await OnClientDeleted.InvokeAsync(clientId);
        }
    }
}
