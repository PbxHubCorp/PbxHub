using Microsoft.AspNetCore.Components;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using MudBlazor;
using PbxHub.Common.MonitorStorageLocations;
using PbxHub.Common.ToolTip;
using PbxHub.Common.Shared;
using PbxHub.Shared;

namespace PbxHub.Admin.Components.Maintenance
{
    public partial class MonitorStorageLocationList
    {
        [Parameter] public List<MonitorStorageLocation> MonitorStorageLocations { get; set; }

        [Parameter] public int TotalItems { get; set; }

        [Parameter] public EventCallback<MonitorStorageLocation> OnEditLocation { get; set; }

        [Parameter] public EventCallback<MonitorStorageLocation> OnDeleteLocation { get; set; }

        [Parameter] public EventCallback<ListParameters> OnReloadTable { get; set; }

        [Parameter] public List<ToolTip> ToolTips { get; set; }

        private MudTable<MonitorStorageLocation> table;
        private string SearchText = null;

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

        private async Task OnEditHandler(MonitorStorageLocation location)
        {
            await OnEditLocation.InvokeAsync(location);
        }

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
                case "location_name":
                    MonitorStorageLocations = (MonitorStorageLocations.OrderByDirection(state.SortDirection, o => o.monitorStorageLocationName)).ToList();
                    break;
                case "server_ip":
                    MonitorStorageLocations = (MonitorStorageLocations.OrderByDirection(state.SortDirection, o => o.monitorServerIp)).ToList();
                    break;
                case "heartbeat_ip":
                    MonitorStorageLocations = (MonitorStorageLocations.OrderByDirection(state.SortDirection, o => o.heartBeatServerIp)).ToList();
                    break;
                case "entry_date":
                    MonitorStorageLocations = (MonitorStorageLocations.OrderByDirection(state.SortDirection, o => o.entryDate)).ToList();
                    break;
                case "enabled":
                    MonitorStorageLocations = (MonitorStorageLocations.OrderByDirection(state.SortDirection, o => o.enabled)).ToList();
                    break;
            }

            return new TableData<MonitorStorageLocation> { TotalItems = TotalItems, Items = MonitorStorageLocations };
        }
    }
}
