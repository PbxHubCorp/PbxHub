using Microsoft.AspNetCore.Components;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using MudBlazor;
using PbxHub.Common.Clients;

namespace PbxHub.Admin.Components.Clients
{
    public partial class ClientList
    {
        [Parameter]
        public List<Client> Clients { get; set; }

        [Parameter]
        public bool IsDeletePermission { get; set; }

        [Parameter]
        public int TotalItems { get; set; }

        [Parameter]
        public EventCallback<int> OnDeleteClient { get; set; }

        [Parameter]
        public EventCallback<(int, int, string)> OnReloadTable { get; set; }

        private MudTable<Client> table;
        private string SearchText;

        private async Task OnDeleteHandler(int clientId)
        {
            await OnDeleteClient.InvokeAsync(clientId);
            _ = table.ReloadServerData();
        }

        private void OnSearch(string text)
        {
            SearchText = text;
            table.ReloadServerData();
        }

        private async Task<TableData<Client>> Reload(TableState state)
        {
            await OnReloadTable.InvokeAsync((state.Page + 1, state.PageSize, SearchText));

            switch (state.SortLabel)
            {
                case "client_name":
                    Clients = (Clients.OrderByDirection(state.SortDirection, o => o.clientName)).ToList();
                    break;
                case "admin_email":
                    Clients = (Clients.OrderByDirection(state.SortDirection, o => o.administratorEmail)).ToList();
                    break;
            }

            return new TableData<Client> { TotalItems = TotalItems, Items = Clients };
        }
    }
}