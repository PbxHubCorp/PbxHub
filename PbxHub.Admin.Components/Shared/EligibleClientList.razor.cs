using Microsoft.AspNetCore.Components;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MudBlazor;
using PbxHub.Common.Clients;
using PbxHub.Common.Shared;

namespace PbxHub.Admin.Components.Shared
{
    public partial class EligibleClientList
    {
        [Parameter] public List<Client> Clients { get; set; }

        [Parameter] public int TotalItems { get; set; }

        [Parameter] public bool IsMultiple { get; set; }

        [Parameter] public HashSet<Client> SelectedClients { get; set; }

        [Parameter] public EventCallback<ListParameters> OnReloadTable { get; set; }

        [Parameter] public EventCallback<HashSet<Client>> OnSelectedClients { get; set; }

        private MudTable<Client> table;
        private string SearchText = null;

        protected override void OnParametersSet()
        {
            if (SelectedClients == null)
            {
                SelectedClients = new HashSet<Client>();
            }

            base.OnParametersSet();
        }

        private void OnSearchHandler(string text)
        {
            SearchText = text;
            table.ReloadServerData();
        }

        private async Task<TableData<Client>> Reload(TableState state)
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
                case "name":
                    Clients = (Clients.OrderByDirection(state.SortDirection, o => o.clientName)).ToList();
                    break;
            }

            return new TableData<Client> { TotalItems = TotalItems, Items = Clients };
        }

        private async Task OnSelectedItemsChanged(HashSet<Client> selectedClients)
        {
            if (IsMultiple == false)
            {
                if (selectedClients.Count > 0)
                {
                    var client = selectedClients.Last();
                    SelectedClients.Clear();
                    SelectedClients.Add(client);
                }
                else
                {
                    SelectedClients.Clear();
                }
            }
            else
            {
                SelectedClients = selectedClients;
            }

            await OnSelectedClients.InvokeAsync(selectedClients);
        }
    }
}
