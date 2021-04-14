using Microsoft.AspNetCore.Components;
using PbxHub.Common;

namespace PbxHub.Admin.Components.Queues
{
    public partial class QueueMemberPriorityDialog : ComponentBase
    {
        [Parameter]
        public QueueMember QueueMemberModel { get; set; }
    }
}
