using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using MudBlazor;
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

        private MudMessageBox MBox { get; set; }
        private Queue SelectedQueue { get; set; }

        private async Task OnDeleteHandlerAsync(int queueId)
        {
            SelectedQueue = Queues.Find(x => x.queueId == queueId);
            bool? result = await MBox.Show();
            if (result != null)
            {
                await OnDeleteQueue.InvokeAsync(queueId);
            }
        }
    }
}
