using Microsoft.AspNetCore.Components;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MudBlazor;
using PbxHub.Common.Reporting;
using PbxHub.Common.Shared;
using PbxHub.Shared;

namespace PbxHub.Admin.Components.Reporting
{
    public partial class EligibleFilterList
    {
        [Parameter] public List<Filter> Filters { get; set; }

        [Parameter] public int TotalItems { get; set; }

        [Parameter] public bool IsMultiple { get; set; }

        [Parameter] public HashSet<Filter> SelectedFilters { get; set; }

        [Parameter] public EventCallback<ListParameters> OnReloadTable { get; set; }

        [Parameter] public EventCallback<HashSet<Filter>> OnSelectedFilters { get; set; }

        private MudTable<Filter> table;
        private string SearchText = null;

        protected override void OnParametersSet()
        {
            if (SelectedFilters == null)
            {
                SelectedFilters = new HashSet<Filter>();
            }

            base.OnParametersSet();
        }

        private void OnSearchHandler(string text)
        {
            SearchText = text;
            table.ReloadServerData();
        }

        private async Task<TableData<Filter>> Reload(TableState state)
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
                case "filter_name":
                    Filters = (Filters.OrderByDirection(state.SortDirection, o => o.filterName)).ToList();
                    break;
            }

            return new TableData<Filter> { TotalItems = TotalItems, Items = Filters };
        }

        private async Task OnSelectedItemsChanged(HashSet<Filter> selectedFilters)
        {
            if (IsMultiple == false)
            {
                if (selectedFilters.Count > 0)
                {
                    var filter = selectedFilters.Last();
                    selectedFilters.Clear();
                    SelectedFilters.Add(filter);
                }
                else
                {
                    SelectedFilters.Clear();
                }
            }
            else
            {
                SelectedFilters = selectedFilters;
            }

            await OnSelectedFilters.InvokeAsync(SelectedFilters);
        }
    }
}
