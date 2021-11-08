using Microsoft.AspNetCore.Components;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MudBlazor;
using PbxHub.Common.NumberRoutes;

namespace PbxHub.Admin.Components.Shared
{
    public partial class EligibleNumberList
    {
        [Parameter]
        public List<PhoneNumber> PhoneNumbers { get; set; }

        [Parameter]
        public int TotalItems { get; set; }

        [Parameter]
        public PhoneNumber SelectedNumber { get; set; }

        [Parameter]
        public EventCallback<PhoneNumber> OnSelectedPhoneNumber { get; set; }

        [Parameter]
        public EventCallback<(int, int, string)> OnReloadTable { get; set; }
        
        private HashSet<PhoneNumber> SelectedNumbers { get; set; }        
        private MudTable<PhoneNumber> table;
        private string SearchText = null;

        protected override void OnParametersSet()
        {
            if (SelectedNumbers == null)
            {
                SelectedNumbers = new HashSet<PhoneNumber>();
            }

            if (SelectedNumber != null)
            {
                SelectedNumbers.Clear();
                SelectedNumbers.Add(SelectedNumber);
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
            if (selectedNumbers.Count > 0)
            {
                SelectedNumber = selectedNumbers.Last();
                SelectedNumbers.Clear();
                SelectedNumbers.Add(SelectedNumber);
            }
            else
            {
                SelectedNumbers.Clear();
                SelectedNumber = null;
            }

            await OnSelectedPhoneNumber.InvokeAsync(SelectedNumber);
        }
    }
}
