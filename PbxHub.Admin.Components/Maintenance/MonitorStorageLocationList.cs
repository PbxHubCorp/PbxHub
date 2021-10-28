using Microsoft.AspNetCore.Components;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using MudBlazor;
using PbxHub.Common.MonitorStorageLocations;

namespace PbxHub.Admin.Components.Maintenance
{
    public partial class MonitorStorageLocationList
    {
        [Parameter]
        public List<MonitorStorageLocation> MonitorStorageLocations { get; set; }

        [Parameter]
        public int TotalItems { get; set; }

        [Parameter]
        public EventCallback<MonitorStorageLocation> OnDeleteLocation { get; set; }

        [Parameter]
        public EventCallback<(int, int, string)> OnReloadTable { get; set; }

        private MudTable<MonitorStorageLocation> table;
        private string SearchText = null;

        private async Task OnDeleteHandler(MonitorStorageLocation location)
        {
            await OnDeleteLocation.InvokeAsync(location);
            _ = table.ReloadServerData();
        }

        private void OnSearch(string text)
        {
            SearchText = text;
            table.ReloadServerData();
        }

        private async Task<TableData<MonitorStorageLocation>> Reload(TableState state)
        {
            await OnReloadTable.InvokeAsync((state.Page + 1, state.PageSize, SearchText));

            switch (state.SortLabel)
            {
                case "location_name":
                    MonitorStorageLocations = (MonitorStorageLocations.OrderByDirection(state.SortDirection, o => o.monitorStorageLocationName)).ToList();
                    break;
            }

            return new TableData<MonitorStorageLocation> { TotalItems = TotalItems, Items = MonitorStorageLocations };
        }
    }
}
