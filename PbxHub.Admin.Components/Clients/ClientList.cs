using System.Collections.Generic;
using Microsoft.AspNetCore.Components;
using PbxHub.Common;

namespace PbxHub.Admin.Components.Clients
{
    public partial class ClientList : ComponentBase
    {
        [Parameter]
        public IEnumerable<Client> Clients { get; set; } = new List<Client>();
    }
}
