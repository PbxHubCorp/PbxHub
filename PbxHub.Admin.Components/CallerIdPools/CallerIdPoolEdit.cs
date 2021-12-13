using Microsoft.AspNetCore.Components;
using System.Collections.Generic;
using System.Threading.Tasks;
using MudBlazor;
using PbxHub.Common.CallerIdPools;
using PbxHub.Common.ToolTip;

namespace PbxHub.Admin.Components.CallerIdPools
{
    public partial class CallerIdPoolEdit
    {
        [Parameter]
        public CallerIdPool CallerIdPoolModel { get; set; }

        [Parameter]
        public List<PoolType> PoolTypes { get; set; }

        [Parameter]
        public EventCallback<CallerIdPool> OnSaveCallerIdPool { get; set; }

        [Parameter]
        public EventCallback OnDiscardCallerIdPool { get; set; }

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

        private async Task OnSaveHandler()
        {
            await form .Validate();
            if (ValidSuccess)
            {
                PoolType poolType = PoolTypes.Find(x => x.name == CallerIdPoolModel.poolTypeName);
                CallerIdPoolModel.poolType = poolType;
                await OnSaveCallerIdPool.InvokeAsync(CallerIdPoolModel);
            }
        }

        private async Task OnDiscardHandler()
        {
            await OnDiscardCallerIdPool.InvokeAsync();
        }
    }
}