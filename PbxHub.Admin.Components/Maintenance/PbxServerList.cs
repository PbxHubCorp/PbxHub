using Microsoft.AspNetCore.Components;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using MudBlazor;
using PbxHub.Common;

namespace PbxHub.Admin.Components.Maintenance
{
    public partial class PbxServerList
    {
        [Parameter]
        public List<PbxServer> PbxServers { get; set; }

        [Parameter]
        public int TotalItems { get; set; }

        [Parameter]
        public EventCallback<string> OnDeleteServer { get; set; }

        [Parameter]
        public EventCallback<(int, int, string)> OnReloadTable { get; set; }

        private PbxServer SelectedServer { get; set; }
        private MudMessageBox MBox;
        private MudTable<PbxServer> table;
        private string SearchText = null;

        private async Task OnDeleteHandler(PbxServer server)
        {
            SelectedServer = server;
            bool? result = await MBox.Show();
            if (result != null)
            {
                await OnDeleteServer.InvokeAsync(server.hostName);
                _ = table.ReloadServerData();
            }
        }

        private void OnSearch(string text)
        {
            SearchText = text;
            table.ReloadServerData();
        }

        private async Task<TableData<PbxServer>> Reload(TableState state)
        {
            await OnReloadTable.InvokeAsync((state.Page + 1, state.PageSize, SearchText));

            switch (state.SortLabel)
            {
                case "host_name":
                    PbxServers = (PbxServers.OrderByDirection(state.SortDirection, o => o.hostName)).ToList();
                    break;
            }

            return new TableData<PbxServer> { TotalItems = TotalItems, Items = PbxServers };
        }
    }
}
