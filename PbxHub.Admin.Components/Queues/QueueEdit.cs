using Microsoft.AspNetCore.Components;
using PbxHub.Common;
using System.Collections.Generic;

namespace PbxHub.Admin.Components.Queues
{
    public partial class QueueEdit : ComponentBase
    {
        [Parameter]
        public Queue QueueModel { get; set; }

        [Parameter]
        public IEnumerable<QueueMember> QueueMembers { get; set; } = new List<QueueMember>();
    }
}
