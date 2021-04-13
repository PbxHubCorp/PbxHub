using Microsoft.AspNetCore.Components;
using PbxHub.Common;

namespace PbxHub.Admin.Components.Queues
{
    public partial class QueueEdit : ComponentBase
    {
        [Parameter]
        public Queue QueueModel { get; set; }
    }
}
