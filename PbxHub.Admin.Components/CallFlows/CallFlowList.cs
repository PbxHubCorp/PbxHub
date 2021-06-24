using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using MudBlazor;
using PbxHub.Common;

namespace PbxHub.Admin.Components.CallFlows
{
    public partial class CallFlowList
    {
        [Parameter]
        public int ClientId { get; set; }

        [Parameter]
        public List<CallFlow> CallFlows { get; set; }

        [Parameter]
        public string SearchText { get; set; }

        [Parameter]
        public EventCallback<int> OnDeleteCallFlow { get; set; }

        private List<CallFlow> FilteredCallFlows { get; set; }
        private MudMessageBox MBox { get; set; }
        private CallFlow SelectedCallFlow { get; set; }

        protected override void OnParametersSet()
        {
            if (SearchText != null && SearchText.Length > 0)
            {
                FilteredCallFlows = CallFlows.Where(callFlow => callFlow.name.ToLower().Contains(SearchText.ToLower())).ToList();
            }
            else
            {
                FilteredCallFlows = CallFlows;
            }
            base.OnParametersSet();
        }

        private async Task DeleteCallFlow(int id)
        {
            SelectedCallFlow = CallFlows.Find(x => x.id == id);
            bool? result = await MBox.Show();
            if (result != null)
            {
                await OnDeleteCallFlow.InvokeAsync(id);
            }
        }
    }
}
