using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using MudBlazor;
using PbxHub.Admin.App.Helpers;
using PbxHub.Admin.App.Services;
using PbxHub.Common.NumberRoutes;

namespace PbxHub.Admin.App.Pages.NumberRoutes
{
    public partial class SelectNumberRoutePhoneNumberDlg
    {
        [CascadingParameter] public MudDialogInstance MudDialog { get; set; }
        [Parameter] public int ClientId { get; set; }
        [Parameter] public List<long> CurrentNumbers { get; set; }
        [Parameter] public bool IsMultiple { get; set; }
        [Parameter] public long? CallerId { get; set;  }
        [Inject] private INumberRoutesService NumberRoutesService { get; set; }
        [Inject] private INotificationService NotificationService { get; set; }
        
        private bool _isLoading = true;
        private MudTable<PhoneNumber> _table;
        private string _searchText;
        private HashSet<PhoneNumber> _selectedNumbers = new();
        
        private void OnAssignHandler()
        {
            MudDialog.Close(IsMultiple
                ? DialogResult.Ok(_selectedNumbers?.ToList())
                : DialogResult.Ok(_selectedNumbers?.Last()));
        }

        private void OnCancelHandler()
        {
            MudDialog.Cancel();
        }

        private void OnSelectedItemsChanged(HashSet<PhoneNumber> selectedNumbers)
        {
            selectedNumbers.RemoveWhere(x => x == null); //address symptom of mudtable with adding null selection
            if (IsMultiple)
            {
                _selectedNumbers = selectedNumbers;
                return;
            }
            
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

            try
            {
                var listParameters = state.ToBaseListParameters(_searchText);
                var response = CallerId.HasValue
                    ? await NumberRoutesService.GetCallerIdEligiblePhoneNumbersAsync(ClientId, listParameters, CallerId.Value) 
                    : await NumberRoutesService.GetDefaultEligiblePhoneNumbersAsync(ClientId, listParameters);

                if (!response.Succeeded)
                {
                    await NotificationService.OpenErrorAsync(response.Error);
                    return new TableData<PhoneNumber>();
                }

                var pagedList = response.Data;
                
                phoneNumbers = pagedList.Items;
                totalItems = pagedList.TotalItems;

                phoneNumbers = state.SortLabel switch
                {
                    "phone_number" => phoneNumbers.OrderByDirection(state.SortDirection, o => o.phoneNumber1).ToList(),
                    "entry_date" => phoneNumbers.OrderByDirection(state.SortDirection, o => o.entryDate).ToList(),
                    _ => phoneNumbers
                };
                
                foreach (var number in CurrentNumbers)
                {
                    _selectedNumbers.Add(phoneNumbers.FirstOrDefault(x => x.phoneNumber1 == number));
                }
            }
            catch (Exception _)
            {
                await NotificationService.OpenErrorAsync(
                    "An error occurred connecting to the server. Unable to get Phone Numbers!");
            }

            _isLoading = false;
            return new TableData<PhoneNumber> { TotalItems = totalItems, Items = phoneNumbers };
        }
    }
}