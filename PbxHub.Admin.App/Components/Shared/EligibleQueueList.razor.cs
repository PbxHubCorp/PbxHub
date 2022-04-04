using Microsoft.AspNetCore.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MudBlazor;
using PbxHub.Admin.App.Services;
using PbxHub.Common.Queues;
using PbxHub.Common.Shared;
using PbxHub.Shared;

namespace PbxHub.Admin.App.Components.Shared
{
    public partial class EligibleQueueList
    {
        [Parameter] public int ClientId { get; set; }

        [Parameter] public bool IsMultiple { get; set; }

        [Parameter] public List<int> SelectedIds { get; set; }

        [Parameter] public EventCallback<HashSet<Queue>> OnSelectedQueues { get; set; }

        [Inject] private IClientsService ClientsService { get; set; }

        private bool _isLoading = true;
        private MudTable<Queue> _table;
        private string _searchText = null;
        private HashSet<Queue> _selectedQueues = new();

        private void OnSearchHandler(string text)
        {
            _searchText = text;
            _table.ReloadServerData();
        }

        private async Task<TableData<Queue>> Reload(TableState state)
        {
            _isLoading = true;
            var queues = new List<Queue>();
            var totalItems = 0;

            ListParameters param = new ListParameters
            {
                PageNumber = state.Page + 1,
                PageSize = state.PageSize,
                SearchText = _searchText
            };

            try
            {
                var response = await ClientsService.GetQueuesAsync(ClientId, param);
                queues = response.Data;
                totalItems = response.TotalRecords;

                queues = state.SortLabel switch
                {
                    "queue_name" => (queues.OrderByDirection(state.SortDirection, o => o.queueName)).ToList(),
                    _ => queues
                };

                foreach(var id in SelectedIds)
                {
                    _selectedQueues.Add(queues.Find(x => x.queueId == id));
                }
            }
            catch (Exception)
            {
            }

            _isLoading = false;
            return new TableData<Queue> { TotalItems = totalItems, Items = queues };
        }

        private async Task OnSelectedItemsChanged(HashSet<Queue> selectedQueues)
        {
            if (IsMultiple == false)
            {
                if (selectedQueues.Count > 0)
                {
                    var user = selectedQueues.Last();
                    _selectedQueues.Clear();
                    _selectedQueues.Add(user);
                }
                else
                {
                    _selectedQueues.Clear();
                }
            }
            else
            {
                _selectedQueues = selectedQueues;
            }

            await OnSelectedQueues.InvokeAsync(_selectedQueues);
        }
    }
}
