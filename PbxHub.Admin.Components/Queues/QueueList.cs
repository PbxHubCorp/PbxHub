using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using PbxHub.Admin.Components.PopUpBoxes;
using PbxHub.Common;

namespace PbxHub.Admin.Components.Queues
{
    public partial class QueueList
    {
        [Parameter]
        public List<Queue> Queues { get; set; }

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

        private int QueueId { get; set; }
        private ConfirmMessageBox DeleteConfirmation { get; set; }

        private void OnDeleteHandler(int queueId)
        {
            QueueId = queueId;
            DeleteConfirmation.Show();
        }

        private async Task ConfirmDelete(bool deleteConfirmed)
        {
            if (deleteConfirmed)
            {
                await OnDeleteQueue.InvokeAsync(QueueId);
            }
        }
    }
}
