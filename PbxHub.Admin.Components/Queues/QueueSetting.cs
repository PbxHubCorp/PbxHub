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
        [Parameter]
        public Queue QueueModel { get; set; }

        [Parameter]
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
                QueueModel.queueTypeId = 0;
                QueueModel.queueTypeName = null;
            }
            else
            {
                QueueType type = QueueTypes.Find(x => x.queueTypeName == QueueModel.queueTypeName);
                QueueModel.queueTypeId = type.queueTypeId;
                QueueModel.queueTypeName = type.queueTypeName;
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
            var parameters = new DialogParameters { ["Dids"] = QueueModel.didList };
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
