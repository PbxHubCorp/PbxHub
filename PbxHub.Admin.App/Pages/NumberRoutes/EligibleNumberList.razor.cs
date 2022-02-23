using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using MudBlazor;
using PbxHub.Common.NumberRoutes;

namespace PbxHub.Admin.App.Pages.NumberRoutes
{
    public partial class EligibleNumberList
    {
        [Parameter]
        public List<PhoneNumber> PhoneNumbers { get; set; }

        [Parameter]
        public int TotalItems { get; set; }

        [Parameter]
        public bool IsMultiple { get; set; }

        [Parameter]
        public HashSet<PhoneNumber> SelectedNumbers { get; set; }

        [Parameter]
        public EventCallback<HashSet<PhoneNumber>> OnSelectedPhoneNumbers { get; set; }

        [Parameter]
        public EventCallback<(int, int, string)> OnReloadTable { get; set; }
        
        private MudTable<PhoneNumber> table;
        private string SearchText = null;

        protected override void OnParametersSet()
        {
            if (SelectedNumbers == null)
            {
                SelectedNumbers = new HashSet<PhoneNumber>();
            }

            base.OnParametersSet();
        }

        private void OnSearch(string text)
        {
            SearchText = text;
            table.ReloadServerData();
        }

        private async Task<TableData<PhoneNumber>> Reload(TableState state)
        {
            await OnReloadTable.InvokeAsync((state.Page + 1, state.PageSize, SearchText));

            switch (state.SortLabel)
            {
                case "phone_number":
                    PhoneNumbers = (PhoneNumbers.OrderByDirection(state.SortDirection, o => o.phoneNumber1)).ToList();
                    break;
                case "entry_date":
                    PhoneNumbers = (PhoneNumbers.OrderByDirection(state.SortDirection, o => o.entryDate)).ToList();
                    break;
            }

            return new TableData<PhoneNumber> { TotalItems = TotalItems, Items = PhoneNumbers };
        }

        private async Task OnSelectedItemsChanged(HashSet<PhoneNumber> selectedNumbers)
        {
            if (IsMultiple == false)
            {
                if (selectedNumbers.Count > 0)
                {
                    var number = selectedNumbers.Last();
                    SelectedNumbers.Clear();
                    SelectedNumbers.Add(number);
                }
                else
                {
                    SelectedNumbers.Clear();
                }
            }
            else
            {
                SelectedNumbers = selectedNumbers;
            }

            await OnSelectedPhoneNumbers.InvokeAsync(SelectedNumbers);
        }
    }
}
