using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using MudBlazor;
using PbxHub.Admin.App.Services;
using PbxHub.Common.NumberRoutes;
using PbxHub.Common.Shared;

namespace PbxHub.Admin.App.Pages.NumberRoutes
{
    public partial class EligibleNumberList
    {
        [Parameter] public int ClientId { get; set; }
        
        [Parameter] public List<long> SelectedPhoneNumbers { get; set; }
        
        [Parameter] public bool IsMultiple { get; set; }

        [Parameter] public EventCallback<HashSet<PhoneNumber>> OnSelectedPhoneNumbers { get; set; }

        
        [Parameter] public EventCallback<(int, int, string)> OnReloadTable { get; set; }
        
        [Inject] private INumberRoutesService NumberRoutesService { get; set; }

        private bool _isLoading = true;
        private MudTable<PhoneNumber> _table;
        private string _searchText = null;
        private HashSet<PhoneNumber> _selectedNumbers = new();

        private void OnSearch(string text)
        {
            _searchText = text;
            _table.ReloadServerData();
        }

        private async Task<TableData<PhoneNumber>> Reload(TableState state)
        {
            _isLoading = true;
            var phoneNumbers = new List<PhoneNumber>();
            var totalItems = 0;

            ListParameters param = new ListParameters
            {
                PageNumber = state.Page + 1,
                PageSize = state.PageSize,
                SearchTerm = _searchText
            };

            try
            {

                var response = await NumberRoutesService.GetPhoneNumbersAsync(ClientId, param);
                phoneNumbers = response.Data.ToList();
                totalItems = response.TotalRecords;

                phoneNumbers = state.SortLabel switch
                {
                    "phone_number" => (phoneNumbers.OrderByDirection(state.SortDirection, o => o.phoneNumber1)).ToList(),
                    "entry_date" => (phoneNumbers.OrderByDirection(state.SortDirection, o => o.entryDate)).ToList(),
                    _ => phoneNumbers
                };
                
                foreach (var number in SelectedPhoneNumbers)
                {
                    _selectedNumbers.Add(phoneNumbers.Find(x => x.phoneNumber1 == number));
                }
            }
            catch (Exception)
            {
            }

            _isLoading = false;
            return new TableData<PhoneNumber> { TotalItems = totalItems, Items = phoneNumbers };
        }


        private async Task OnSelectedItemsChanged(HashSet<PhoneNumber> selectedNumbers)
        {
            if (IsMultiple == false)
            {
                if (selectedNumbers.Count > 0)
                {
                    var number = selectedNumbers.Last();
                    _selectedNumbers.Clear();
                    _selectedNumbers.Add(number);
                }
                else
                {
                    _selectedNumbers.Clear();
                }
            }
            else
            {
                _selectedNumbers = selectedNumbers;
            }

            await OnSelectedPhoneNumbers.InvokeAsync(_selectedNumbers);
        }
    }
}