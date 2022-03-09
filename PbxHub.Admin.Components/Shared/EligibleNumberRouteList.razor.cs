using Microsoft.AspNetCore.Components;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MudBlazor;
using PbxHub.Common.NumberRoutes;
using PbxHub.Common.Shared;

namespace PbxHub.Admin.Components.Shared
{
    public partial class EligibleNumberRouteList
    {
        [Parameter] public List<NumberRoute> NumberRoutes { get; set; }

        [Parameter] public int TotalItems { get; set; }

        [Parameter] public bool IsMultiple { get; set; }

        [Parameter] public HashSet<NumberRoute> SelectedNumbers { get; set; }

        [Parameter] public EventCallback<ListParameters> OnReloadTable { get; set; }

        [Parameter] public EventCallback<HashSet<NumberRoute>> OnSelectedNumbers { get; set; }

        private MudTable<NumberRoute> table;
        private string SearchText = null;

        protected override void OnParametersSet()
        {
            if (SelectedNumbers == null)
            {
                SelectedNumbers = new HashSet<NumberRoute>();
            }

            base.OnParametersSet();
        }

        private void OnSearchHandler(string text)
        {
            SearchText = text;
            table.ReloadServerData();
        }

        private async Task<TableData<NumberRoute>> Reload(TableState state)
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
                case "number":
                    NumberRoutes = (NumberRoutes.OrderByDirection(state.SortDirection, o => o.phoneNumber)).ToList();
                    break;
            }

            return new TableData<NumberRoute> { TotalItems = TotalItems, Items = NumberRoutes };
        }

        private async Task OnSelectedItemsChanged(HashSet<NumberRoute> selectedNumbers)
        {
            if (IsMultiple == false)
            {
                if (selectedNumbers.Count > 0)
                {
                    var number = selectedNumbers.Last();
                    SelectedNumbers.Clear();
                    SelectedNumbers.Add(number);
                }
                else
                {
                    SelectedNumbers.Clear();
                }
            }
            else
            {
                SelectedNumbers = selectedNumbers;
            }

            await OnSelectedNumbers.InvokeAsync(SelectedNumbers);
        }
    }
}
