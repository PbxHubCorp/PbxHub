using Microsoft.AspNetCore.Components;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using MudBlazor;
using PbxHub.Common.AutoAttendant;
using PbxHub.Common.ToolTip;
using PbxHub.Common.Shared;
using PbxHub.Shared;

namespace PbxHub.Admin.Components.AutoAttendants
{
    public partial class AutoAttendantList
    {
        [Parameter] public int ClientId { get; set; }

        [Parameter] public List<AutoAttendant> Attendants { get; set; }

        [Parameter] public int TotalItems { get; set; }

        [Parameter] public EventCallback<AutoAttendant> OnEditAttendant { get; set; }

        [Parameter] public EventCallback<AutoAttendant> OnDeleteAttendant { get; set; }

        [Parameter] public EventCallback<ListParameters> OnReloadTable { get; set; }

        [Parameter] public List<ToolTip> ToolTips { get; set; }

        private MudTable<AutoAttendant> table;
        private string SearchText = null;
        private int _clientId;

        protected override void OnInitialized()
        {
            _clientId = ClientId;
            base.OnInitialized();
        }

        protected override void OnParametersSet()
        {
            if (_clientId != ClientId)
            {
                _clientId = ClientId;
                _ = table.ReloadServerData();
            }
            base.OnParametersSet();
        }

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

        private async Task OnEditHandler(AutoAttendant attendant)
        {
            await OnEditAttendant.InvokeAsync(attendant);
        }

        private async Task OnDeleteHandler(AutoAttendant attendant)
        {
            await OnDeleteAttendant.InvokeAsync(attendant);
            _ = table.ReloadServerData();
        }

        private void OnSearchHandler(string text)
        {
            SearchText = text;
            _ = table.ReloadServerData();
        }

        private async Task<TableData<AutoAttendant>> OnReloadTableHandler(TableState state)
        {
            await OnReloadTable.InvokeAsync(
                new ListParameters
                {
                    PageNumber = state.Page + 1,
                    PageSize = state.PageSize,
                    SearchText = SearchText
                }
            );

            switch (state.SortLabel)
            {
                case "plan_name":
                    Attendants = (Attendants.OrderByDirection(state.SortDirection, o => o.planName)).ToList();
                    break;
                case "open_type":
                    Attendants = (Attendants.OrderByDirection(state.SortDirection, o => o.ttsOpenGreetingType)).ToList();
                    break;
                case "closed_type":
                    Attendants = (Attendants.OrderByDirection(state.SortDirection, o => o.ttsClosedGreetingType)).ToList();
                    break;
            }

            return new TableData<AutoAttendant> { TotalItems = TotalItems, Items = Attendants };
        }
    }
}
