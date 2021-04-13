using System.Collections.Generic;
using Microsoft.AspNetCore.Components;
using PbxHub.Common;

namespace PbxHub.Admin.Components.Queues
{
    public partial class QueueList : ComponentBase
    {
        [Parameter]
        public IEnumerable<Queue> Queues { get; set; } = new List<Queue>();
    }
}
