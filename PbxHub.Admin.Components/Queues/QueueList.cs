using System.Collections.Generic;
using Microsoft.AspNetCore.Components;
using PbxHub.Common;

namespace PbxHub.Admin.Components.Queues
{
    public partial class QueueList
    {
        [Parameter]
        public List<Queue> Queues { get; set; } = new List<Queue>();

        [Parameter]
        public string SearchText { get; set; }

        [Parameter]
        public EventCallback<int> OnDeleteQueue { get; set; }

        private static Dictionary<string, string> HEADER_TABLE_QUEUE = new Dictionary<string, string>()
        {
            { "queueName", "Name" }, 
            { "appendCallerIdnameWith", "CallerID" }, 
            { "didStr", "DID" }, 
            { "queueTypeId", "QueueType" }, 
            { "allowFollowMe", "Allow Follow Me" }, 
            { "allowCallWaiting", "Allow Call Waiting" }
        };

        private void OnDeleteHandler(int queueId)
        {
        }
    }
}
