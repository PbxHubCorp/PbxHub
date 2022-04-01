using Microsoft.AspNetCore.Components;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using MudBlazor;
using PbxHub.Common.PbxServers;
using PbxHub.Common.ToolTip;
using PbxHub.Common.Shared;
using PbxHub.Shared;

namespace PbxHub.Admin.Components.Maintenance
{
    public partial class PbxServerList
    {
        [Parameter] public List<PbxServer> PbxServers { get; set; }

        [Parameter] public int TotalItems { get; set; }

        [Parameter] public EventCallback<PbxServer> OnEditServer { get; set; }

        [Parameter] public EventCallback<PbxServer> OnDeleteServer { get; set; }

        [Parameter] public EventCallback<ListParameters> OnReloadTable { get; set; }

        [Parameter] public List<ToolTip> ToolTips { get; set; }

        private MudTable<PbxServer> table;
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

        private async Task OnEditHandler(PbxServer server)
        {
            await OnEditServer.InvokeAsync(server);
        }

        private async Task OnDeleteHandler(PbxServer server)
        {
            await OnDeleteServer.InvokeAsync(server);
            _ = table.ReloadServerData();
        }

        private void OnSearch(string text)
        {
            SearchText = text;
            table.ReloadServerData();
        }

        private async Task<TableData<PbxServer>> Reload(TableState state)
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
                case "host_name":
                    PbxServers = (PbxServers.OrderByDirection(state.SortDirection, o => o.hostName)).ToList();
                    break;
                case "ip_address":
                    PbxServers = (PbxServers.OrderByDirection(state.SortDirection, o => o.pbxIp)).ToList();
                    break;
                case "cdr_server":
                    PbxServers = (PbxServers.OrderByDirection(state.SortDirection, o => o.cdrserver)).ToList();
                    break;
                case "log_server":
                    PbxServers = (PbxServers.OrderByDirection(state.SortDirection, o => o.logServer)).ToList();
                    break;
                case "active":
                    PbxServers = (PbxServers.OrderByDirection(state.SortDirection, o => o.active)).ToList();
                    break;
            }

            return new TableData<PbxServer> { TotalItems = TotalItems, Items = PbxServers };
        }
    }
}
