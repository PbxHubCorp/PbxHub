using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using MudBlazor;
using PbxHub.Common;

namespace PbxHub.Admin.Components.CallerIdPools
{
    public partial class CallerIdPoolList
    {
        [Parameter]
        public int ClientId { get; set; }

        [Parameter]
        public List<CallerIdPool> CallerIdPools { get; set; }

        [Parameter]
        public string SearchText { get; set; }

        [Parameter]
        public bool Processing { get; set; }

        [Parameter]
        public EventCallback<int> OnDeleteCallerIdPool { get; set; }

        private List<CallerIdPool> FilteredPools { get; set; }
        private MudMessageBox MBox { get; set; }
        private CallerIdPool SelectedPool { get; set; }

        protected override void OnParametersSet()
        {
            if (SearchText != null && SearchText.Length > 0)
            {
                FilteredPools = CallerIdPools.Where(pool => pool.poolType.name.ToLower().Contains(SearchText.ToLower())).ToList();
            }
            else
            {
                FilteredPools = CallerIdPools;
            }
            base.OnParametersSet();
        }

        private async Task DeleteCallerIdPool(int poolId)
        {
            SelectedPool = CallerIdPools.Find(x => x.poolId == poolId);
            bool? result = await MBox.Show();
            if (result != null)
            {
                await OnDeleteCallerIdPool.InvokeAsync(poolId);
            }
        }
    }
}
