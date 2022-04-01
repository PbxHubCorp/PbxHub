using Microsoft.AspNetCore.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MudBlazor;
using PbxHub.Admin.App.Services;
using PbxHub.Common.Clients;
using PbxHub.Common.Shared;
using PbxHub.Shared;

namespace PbxHub.Admin.App.Components.Shared
{
    public partial class EligibleClientList
    {
        [Parameter] public int ClientId { get; set; }

        [Parameter] public bool IsMultiple { get; set; }

        [Parameter] public List<int> SelectedIds { get; set; }

        [Parameter] public EventCallback<HashSet<Client>> OnSelectedClients { get; set; }

        [Inject] private IClientsService ClientsService { get; set; }

        private bool _isLoading = true;
        private MudTable<Client> _table;
        private string _searchText = null;
        private HashSet<Client> _selectedClients = new();

        private void OnSearchHandler(string text)
        {
            _searchText = text;
            _table.ReloadServerData();
        }

        private async Task<TableData<Client>> Reload(TableState state)
        {
            _isLoading = true;
            var clients = new List<Client>();
            var totalItems = 0;

            ListParameters param = new ListParameters
            {
                PageNumber = state.Page + 1,
                PageSize = state.PageSize,
                SearchText = _searchText
            };

            try
            {
                var response = await ClientsService.GetClientsAsync(ClientId, param);
                clients = response.Data;
                totalItems = response.TotalRecords;

                clients = state.SortLabel switch
                {
                    "name" => (clients.OrderByDirection(state.SortDirection, o => o.clientName)).ToList(),
                    _ => clients
                };

                foreach (var id in SelectedIds)
                {
                    _selectedClients.Add(clients.Find(x => x.clientId == id));
                }
            }
            catch (Exception)
            {
            }

            _isLoading = false;
            return new TableData<Client> { TotalItems = totalItems, Items = clients };
        }

        private async Task OnSelectedItemsChanged(HashSet<Client> selectedClients)
        {
            if (IsMultiple == false)
            {
                if (selectedClients.Count > 0)
                {
                    var client = selectedClients.Last();
                    _selectedClients.Clear();
                    _selectedClients.Add(client);
                }
                else
                {
                    _selectedClients.Clear();
                }
            }
            else
            {
                _selectedClients = selectedClients;
            }

            await OnSelectedClients.InvokeAsync(_selectedClients);
        }
    }
}
