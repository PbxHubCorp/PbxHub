using Microsoft.AspNetCore.Components;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using MudBlazor;
using PbxHub.Common.StaticPeers;
using PbxHub.Common.ToolTip;
using PbxHub.Common.Shared;
using PbxHub.Shared;

namespace PbxHub.Admin.Components.Maintenance
{
    public partial class StaticPeerList
    {
        [Parameter] public List<StaticPeer> StaticPeers { get; set; }

        [Parameter] public int TotalItems { get; set; }

        [Parameter] public EventCallback<StaticPeer> OnEditStaticPeer { get; set; }

        [Parameter] public EventCallback<StaticPeer> OnDeleteStaticPeer { get; set; }

        [Parameter] public EventCallback<ListParameters> OnReloadTable { get; set; }

        [Parameter] public List<ToolTip> ToolTips { get; set; }

        private MudTable<StaticPeer> table;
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

        private async Task OnEditHandler(StaticPeer staticPeer)
        {
            await OnEditStaticPeer.InvokeAsync(staticPeer);
        }

        private async Task OnDeleteHandler(StaticPeer staticPeer)
        {
            await OnDeleteStaticPeer.InvokeAsync(staticPeer);
            _ = table.ReloadServerData();
        }

        private void OnSearch(string text)
        {
            SearchText = text;
            table.ReloadServerData();
        }

        private async Task<TableData<StaticPeer>> Reload(TableState state)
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
                case "peer_name":
                    StaticPeers = (StaticPeers.OrderByDirection(state.SortDirection, o => o.staticPeerName)).ToList();
                    break;
                case "peer_address":
                    StaticPeers = (StaticPeers.OrderByDirection(state.SortDirection, o => o.address)).ToList();
                    break;
                case "port":
                    StaticPeers = (StaticPeers.OrderByDirection(state.SortDirection, o => o.port)).ToList();
                    break;
                case "bind_server":
                    StaticPeers = (StaticPeers.OrderByDirection(state.SortDirection, o => o.bindServer)).ToList();
                    break;
                case "provider":
                    StaticPeers = (StaticPeers.OrderByDirection(state.SortDirection, o => o.providerPrefix)).ToList();
                    break;
                case "enabled":
                    StaticPeers = (StaticPeers.OrderByDirection(state.SortDirection, o => o.enabled)).ToList();
                    break;
            }

            return new TableData<StaticPeer> { TotalItems = TotalItems, Items = StaticPeers };
        }
    }
}
