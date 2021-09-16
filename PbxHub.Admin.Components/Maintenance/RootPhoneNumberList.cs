using Microsoft.AspNetCore.Components;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using MudBlazor;
using PbxHub.Common;

namespace PbxHub.Admin.Components.Maintenance
{
    public partial class RootPhoneNumberList
    {
        [Parameter]
        public List<RootPhoneNumber> RootPhoneNumbers { get; set; }

        [Parameter]
        public int TotalItems { get; set; }

        [Parameter]
        public EventCallback<int> OnDeleteRootPhoneNumber { get; set; }

        [Parameter]
        public EventCallback<RootPhoneNumber> OnEditRootPhoneNumber { get; set; }

        [Parameter]
        public EventCallback<(int, int, string)> OnReloadTable { get; set; }

        private RootPhoneNumber SelectedNumber { get; set; }
        private MudMessageBox MBox;
        private MudTable<RootPhoneNumber> table;
        private string SearchText = null;

        private async Task OnEditHandler(RootPhoneNumber rootPhoneNumber)
        {
            await OnEditRootPhoneNumber.InvokeAsync(rootPhoneNumber);
            _ = table.ReloadServerData();
        }

        private async Task OnDeleteHandler(RootPhoneNumber rootPhoneNumber)
        {
            SelectedNumber = rootPhoneNumber;
            bool? result = await MBox.Show();
            if (result != null)
            {
                await OnDeleteRootPhoneNumber.InvokeAsync(rootPhoneNumber.phoneNumber.id);
                _ = table.ReloadServerData();
            }
        }

        private void OnSearch(string text)
        {
            SearchText = text;
            table.ReloadServerData();
        }

        private async Task<TableData<RootPhoneNumber>> Reload(TableState state)
        {
            await OnReloadTable.InvokeAsync((state.Page + 1, state.PageSize, SearchText));

            switch (state.SortLabel)
            {
                case "client_name":
                    RootPhoneNumbers = (RootPhoneNumbers.OrderByDirection(state.SortDirection, o => o.clientName)).ToList();
                    break;
            }

            return new TableData<RootPhoneNumber> { TotalItems = TotalItems, Items = RootPhoneNumbers };
        }
    }
}