using Microsoft.AspNetCore.Components;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MudBlazor;
using PbxHub.Common.Queues;
using PbxHub.Common.ToolTip;

namespace PbxHub.Admin.Components.Queues
{
    public partial class QueueSetting
    {
        [Parameter]
        public Queue QueueModel { get; set; }

        [Parameter]
        public List<QueueType> QueueTypes { get; set; } = new List<QueueType>();

        [Parameter]
        public EventCallback OnShowDids { get; set; }

        [Parameter]
        public EventCallback<Queue> OnSaveQueue { get; set; }

        [Parameter]
        public List<ToolTip> ToolTips { get; set; }

        private MudForm form { get; set; }
        private bool ValidSuccess { get; set; }

        private string GetToolTip(string name)
        {
            if (ToolTips == null)
            {
                return string.Empty;
            }

            var tooltip = ToolTips.Find(x => x.name.ToLower() == name.ToLower());

            if (tooltip == null)
            {
                return string.Empty;
            }
            else
            {
                return tooltip.description;
            }
        }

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
            await form.Validate();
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

        private async Task OnShowDidListHandler()
        {
            await OnShowDids.InvokeAsync();
        }
    }
}