using Microsoft.AspNetCore.Components;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MudBlazor;
using PbxHub.Common.Shared;

namespace PbxHub.Admin.App.Components.Shared
{
    public partial class PbxTimeZoneList
    {
        [Parameter] public List<PbxTimeZone> PbxTimeZones { get; set; }

        [Parameter] public int TotalItems { get; set; }

        [Parameter] public PbxTimeZone SelectedPbxTimeZone { get; set; }

        [Parameter] public EventCallback<ListParameters> OnReloadTable { get; set; }

        [Parameter] public EventCallback<PbxTimeZone> OnSelectedPbxTimeZone { get; set; }

        private HashSet<PbxTimeZone> SelectedPbxTimeZones { get; set; }
        private MudTable<PbxTimeZone> table;
        private string SearchText = null;

        protected override void OnParametersSet()
        {
            if (SelectedPbxTimeZones == null)
            {
                SelectedPbxTimeZones = new HashSet<PbxTimeZone>();
            }

            if (SelectedPbxTimeZone != null)
            {
                SelectedPbxTimeZones.Clear();
                SelectedPbxTimeZones.Add(SelectedPbxTimeZone);
            }

            base.OnParametersSet();
        }

        private void OnSearch(string text)
        {
            SearchText = text;
            table.ReloadServerData();
        }

        private async Task<TableData<PbxTimeZone>> Reload(TableState state)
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
                case "standard_name":
                    PbxTimeZones = (PbxTimeZones.OrderByDirection(state.SortDirection, o => o.standardName)).ToList();
                    break;
            }

            return new TableData<PbxTimeZone> { TotalItems = TotalItems, Items = PbxTimeZones };
        }

        private async Task OnSelectedItemsChanged(HashSet<PbxTimeZone> selectedPbxTimeZones)
        {
            if (selectedPbxTimeZones.Count > 0)
            {
                SelectedPbxTimeZone = selectedPbxTimeZones.Last();
                SelectedPbxTimeZones.Clear();
                SelectedPbxTimeZones.Add(SelectedPbxTimeZone);
            }
            else
            {
                SelectedPbxTimeZones.Clear();
                SelectedPbxTimeZone = null;
            }

            await OnSelectedPbxTimeZone.InvokeAsync(SelectedPbxTimeZone);
        }
    }
}
