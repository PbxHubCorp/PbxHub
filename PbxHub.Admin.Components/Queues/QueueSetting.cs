using Microsoft.AspNetCore.Components;
using PbxHub.Common;
using System.Collections.Generic;

namespace PbxHub.Admin.Components.Queues
{
    public partial class QueueSetting
    {
        [Parameter]
        public Queue QueueModel { get; set; }

        [Parameter]
        public List<QueueType> QueueTypes { get; set; } = new List<QueueType>();
    }
}
