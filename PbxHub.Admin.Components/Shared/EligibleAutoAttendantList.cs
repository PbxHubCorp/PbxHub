using Microsoft.AspNetCore.Components;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MudBlazor;
using PbxHub.Common.AutoAttendant;

namespace PbxHub.Admin.Components.Shared
{
    public partial class EligibleAutoAttendantList
    {
        [Parameter]
        public List<AutoAttendant> AutoAttendants { get; set; }

        [Parameter]
        public int TotalItems { get; set; }

        [Parameter]
        public AutoAttendant SelectedAutoAttendant { get; set; }

        [Parameter]
        public EventCallback<(int, int, string)> OnReloadTable { get; set; }

        [Parameter]
        public EventCallback<AutoAttendant> OnSelectedAutoAttendant { get; set; }

        private HashSet<AutoAttendant> SelectedAutoAttendants { get; set; }
        private MudTable<AutoAttendant> table;
        private string SearchText = null;

        protected override void OnParametersSet()
        {
            if (SelectedAutoAttendants == null)
            {
                SelectedAutoAttendants = new HashSet<AutoAttendant>();
            }

            if (SelectedAutoAttendant != null)
            {
                SelectedAutoAttendants.Clear();
                SelectedAutoAttendants.Add(SelectedAutoAttendant);
            }

            base.OnParametersSet();
        }

        private void OnSearchHandler(string text)
        {
            SearchText = text;
            table.ReloadServerData();
        }

        private async Task<TableData<AutoAttendant>> Reload(TableState state)
        {
            await OnReloadTable.InvokeAsync((state.Page + 1, state.PageSize, SearchText));

            switch (state.SortLabel)
            {
                case "plan_name":
                    AutoAttendants = (AutoAttendants.OrderByDirection(state.SortDirection, o => o.planName)).ToList();
                    break;
            }

            return new TableData<AutoAttendant> { TotalItems = TotalItems, Items = AutoAttendants };
        }

        private async Task OnSelectedItemsChanged(HashSet<AutoAttendant> selectedAutoAttendants)
        {
            if (selectedAutoAttendants.Count > 0)
            {
                SelectedAutoAttendant = selectedAutoAttendants.Last();
                SelectedAutoAttendants.Clear();
                SelectedAutoAttendants.Add(SelectedAutoAttendant);
            }
            else
            {
                SelectedAutoAttendants.Clear();
                SelectedAutoAttendant = null;
            }

            await OnSelectedAutoAttendant.InvokeAsync(SelectedAutoAttendant);
        }
    }
}
