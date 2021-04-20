using Microsoft.AspNetCore.Components;
using PbxHub.Common;
using System.Collections.Generic;

namespace PbxHub.Admin.Components.Queues
{
    public partial class QueueSetting : ComponentBase
    {
        [Parameter]
        public Queue QueueModel { get; set; }
    }
}
