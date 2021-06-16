using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using MudBlazor;
using PbxHub.Admin.Components.PopUpBoxes;
using PbxHub.Common;

namespace PbxHub.Admin.Components.Queues
{
    public partial class QueueSetting
    {
        [CascadingParameter]
        public Queue QueueModel { get; set; }

        [CascadingParameter]
        public List<QueueType> QueueTypes { get; set; } = new List<QueueType>();

        [Parameter]
        public EventCallback<Queue> OnSaveQueue { get; set; }

        [Inject]
        public IDialogService DialogService { get; set; }

        private MudForm form { get; set; }
        private bool ValidSuccess { get; set; }

        private void SetQueueType()
        {
            if (QueueModel.queueTypeName == "None")
            {
                QueueModel.queueType.queueTypeId = 0;
                QueueModel.queueType.queueTypeName = "None";
            }
            else
            {
                QueueType type = QueueTypes.Find(x => x.queueTypeName == QueueModel.queueTypeName);
                QueueModel.queueType = type;
            }
        }

        private async Task OnSaveHandler()
        {
            form.Validate();
            if (ValidSuccess)
            {
                if (QueueModel.queueId < 1)
                {
                    Guid g = Guid.NewGuid();
                    QueueModel.queueKey = g.ToString();
                }
                SetQueueType();
                await OnSaveQueue.InvokeAsync(QueueModel);
            }            
        }

        private async Task ShowDidListDlg()
        {
            var parameters = new DialogParameters { ["Dids"] = QueueModel.didList == null ? new List<Did>() : QueueModel.didList };
            var dialog = DialogService.Show<DidListsDlg>(null, parameters);
            var result = await dialog.Result;
            if (!result.Cancelled && QueueModel != null)
            {
                HashSet<Did> data = (HashSet<Did>)result.Data;
                QueueModel.didList = data.ToList();
            }
        }
    }
}
