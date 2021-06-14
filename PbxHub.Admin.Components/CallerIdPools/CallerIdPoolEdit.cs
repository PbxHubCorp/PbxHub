using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using MudBlazor;
using PbxHub.Common;

namespace PbxHub.Admin.Components.CallerIdPools
{
    public partial class CallerIdPoolEdit
    {
        [Parameter]
        public CallerIdPool CallerIdPoolModel { get; set; }

        [Parameter]
        public List<PoolType> PoolTypes { get; set; }

        [Parameter]
        public bool Processing { get; set; }

        [Parameter]
        public EventCallback<CallerIdPool> OnSaveCallerIdPool { get; set; }

        [Parameter]
        public EventCallback OnDiscardCallerIdPool { get; set; }

        private MudForm form { get; set; }
        private bool ValidSuccess { get; set; }

        private async Task OnSaveHandler()
        {
            form.Validate();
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
