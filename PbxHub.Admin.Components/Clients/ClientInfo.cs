using Microsoft.AspNetCore.Components;
using PbxHub.Common;

namespace PbxHub.Admin.Components.Clients
{
    public partial class ClientInfo : ComponentBase
    {
        [Parameter]
        public Client ClientModel { get; set; }
    }
}
