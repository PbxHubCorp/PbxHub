using Microsoft.AspNetCore.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MudBlazor;
using PbxHub.Admin.App.Services;
using PbxHub.Common.NumberRoutes;
using PbxHub.Common.Shared;
using PbxHub.Shared;

namespace PbxHub.Admin.App.Components.Shared
{
    public partial class EligibleNumberRouteList
    {
        [Parameter] public int ClientId { get; set; }

        [Parameter] public bool IsMultiple { get; set; }

        [Parameter] public List<int> SelectedIds { get; set; }

        [Parameter] public EventCallback<HashSet<NumberRoute>> OnSelectedNumbers { get; set; }

        [Inject] private IClientsService ClientsService { get; set; }

        private bool _isLoading = true;
        private MudTable<NumberRoute> _table;
        private string _searchText = null;
        private HashSet<NumberRoute> _selectedRoutes = new();

        private void OnSearchHandler(string text)
        {
            _searchText = text;
            _table.ReloadServerData();
        }

        private async Task<TableData<NumberRoute>> Reload(TableState state)
        {
            _isLoading = true;
            var numberRoutes = new List<NumberRoute>();
            var totalItems = 0;

            ListParameters param = new ListParameters
            {
                PageNumber = state.Page + 1,
                PageSize = state.PageSize,
                SearchText = _searchText
            };

            try
            {
                var response = await ClientsService.GetNumberRoutesAsync(ClientId, param);
                numberRoutes = response.Data;
                totalItems = response.TotalRecords;

                numberRoutes = state.SortLabel switch
                {
                    "number" => (numberRoutes.OrderByDirection(state.SortDirection, o => o.phoneNumber)).ToList(),
                    _ => numberRoutes
                };

                foreach(var id in SelectedIds)
                {
                    _selectedRoutes.Add(numberRoutes.Find(x => x.numberRouteId == id));
                }
            }
            catch (Exception)
            {
            }

            _isLoading = false;
            return new TableData<NumberRoute> { TotalItems = totalItems, Items = numberRoutes };
        }

        private async Task OnSelectedItemsChanged(HashSet<NumberRoute> selectedNumbers)
        {
            if (IsMultiple == false)
            {
                if (selectedNumbers.Count > 0)
                {
                    var number = selectedNumbers.Last();
                    _selectedRoutes.Clear();
                    _selectedRoutes.Add(number);
                }
                else
                {
                    _selectedRoutes.Clear();
                }
            }
            else
            {
                _selectedRoutes = selectedNumbers;
            }

            await OnSelectedNumbers.InvokeAsync(_selectedRoutes);
        }
    }
}
