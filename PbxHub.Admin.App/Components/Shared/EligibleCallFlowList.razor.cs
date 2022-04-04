using Microsoft.AspNetCore.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MudBlazor;
using PbxHub.Admin.App.Services;
using PbxHub.Common.CallFlows;
using PbxHub.Common.Shared;
using PbxHub.Shared;

namespace PbxHub.Admin.App.Components.Shared
{
    public partial class EligibleCallFlowList
    {
        [Parameter] public int ClientId { get; set; }

        [Parameter] public bool IsMultiple { get; set; }

        [Parameter] public List<int> SelectedIds { get; set; }

        [Parameter] public EventCallback<HashSet<CallFlow>> OnSelectedCallFlows { get; set; }

        [Inject] private IClientsService ClientsService { get; set; }

        private bool _isLoading = true;
        private MudTable<CallFlow> _table;
        private string _searchText = null;
        private HashSet<CallFlow> _selectedCallFlows = new();

        private void OnSearchHandler(string text)
        {
            _searchText = text;
            _table.ReloadServerData();
        }

        private async Task<TableData<CallFlow>> Reload(TableState state)
        {
            _isLoading = true;
            var callFlows = new List<CallFlow>();
            var totalItems = 0;

            ListParameters param = new ListParameters
            {
                PageNumber = state.Page + 1,
                PageSize = state.PageSize,
                SearchText = _searchText
            };

            try
            {
                var response = await ClientsService.GetCallFlowsAsync(ClientId, param);
                callFlows = response.Data;
                totalItems = response.TotalRecords;

                callFlows = state.SortLabel switch
                {
                    "name" => (callFlows.OrderByDirection(state.SortDirection, o => o.name)).ToList(),
                    _ => callFlows
                };

                foreach (var id in SelectedIds)
                {
                    _selectedCallFlows.Add(callFlows.Find(x => x.id == id));
                }
            }
            catch (Exception)
            {
            }

            _isLoading = false;
            return new TableData<CallFlow> { TotalItems = totalItems, Items = callFlows };
        }

        private async Task OnSelectedItemsChanged(HashSet<CallFlow> selectedCallFlows)
        {
            if (IsMultiple == false)
            {
                if (selectedCallFlows.Count > 0)
                {
                    var callFlow = selectedCallFlows.Last();
                    _selectedCallFlows.Clear();
                    _selectedCallFlows.Add(callFlow);
                }
                else
                {
                    _selectedCallFlows.Clear();
                }
            }
            else
            {
                _selectedCallFlows = selectedCallFlows;
            }

            await OnSelectedCallFlows.InvokeAsync(_selectedCallFlows);
        }
    }
}
