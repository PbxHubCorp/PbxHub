using Microsoft.AspNetCore.Components;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MudBlazor;
using PbxHub.Common.AutoAttendant;
using PbxHub.Common.Shared;

namespace PbxHub.Admin.Components.Shared
{
    public partial class EligibleAutoAttendantList
    {
        [Parameter] public List<AutoAttendant> AutoAttendants { get; set; }

        [Parameter] public int TotalItems { get; set; }

        [Parameter] public bool IsMultiple { get; set; }

        [Parameter] public HashSet<AutoAttendant> SelectedAutoAttendants { get; set; }

        [Parameter] public EventCallback<ListParameters> OnReloadTable { get; set; }

        [Parameter] public EventCallback<HashSet<AutoAttendant>> OnSelectedAutoAttendants { get; set; }

        private MudTable<AutoAttendant> table;
        private string SearchText = null;

        protected override void OnParametersSet()
        {
            if (SelectedAutoAttendants == null)
            {
                SelectedAutoAttendants = new HashSet<AutoAttendant>();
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
            await OnReloadTable.InvokeAsync(
                new ListParameters
                {
                    PageNumber = state.Page + 1,
                    PageSize = state.PageSize,
                    SearchTerm = SearchText
                }
            );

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
            if (IsMultiple == false)
            {
                if (selectedAutoAttendants.Count > 0)
                {
                    var autoAttendant = selectedAutoAttendants.Last();
                    SelectedAutoAttendants.Clear();
                    SelectedAutoAttendants.Add(autoAttendant);
                }
                else
                {
                    SelectedAutoAttendants.Clear();
                }
            }
            else
            {
                SelectedAutoAttendants = selectedAutoAttendants;
            }

            await OnSelectedAutoAttendants.InvokeAsync(SelectedAutoAttendants);
        }
    }
}
