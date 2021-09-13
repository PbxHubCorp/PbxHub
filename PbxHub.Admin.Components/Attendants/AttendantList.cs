using Microsoft.AspNetCore.Components;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using MudBlazor;
using PbxHub.Common;

namespace PbxHub.Admin.Components.Attendants
{
    public partial class AttendantList
    {
        [Parameter]
        public int ClientId { get; set; }

        [Parameter]
        public List<AutoAttendant> Attendants { get; set; }

        [Parameter]
        public int TotalItems { get; set; }

        [Parameter]
        public EventCallback<int> OnDeleteAttendant { get; set; }

        [Parameter]
        public EventCallback<(int, int, string)> OnReloadTable { get; set; }

        private AutoAttendant SelectedAttendant { get; set; }
        private MudMessageBox MBox;
        private MudTable<AutoAttendant> table;
        private string SearchText = null;
        private int _clientId;

        protected override void OnInitialized()
        {
            _clientId = ClientId;
            base.OnInitialized();
        }

        protected override void OnParametersSet()
        {
            if (_clientId != ClientId)
            {
                _clientId = ClientId;
                _ = table.ReloadServerData();
            }
            base.OnParametersSet();
        }

        private async Task OnDeleteHandler(AutoAttendant attendant)
        {
            SelectedAttendant = attendant;
            bool? result = await MBox.Show();
            if (result != null)
            {
                await OnDeleteAttendant.InvokeAsync(attendant.id);
                _ = table.ReloadServerData();
            }
        }

        private void OnSearchHandler(string text)
        {
            SearchText = text;
            _ = table.ReloadServerData();
        }

        private async Task<TableData<AutoAttendant>> OnReloadTableHandler(TableState state)
        {
            await OnReloadTable.InvokeAsync((state.Page + 1, state.PageSize, SearchText));

            switch (state.SortLabel)
            {
                case "plan_name":
                    Attendants = (Attendants.OrderByDirection(state.SortDirection, o => o.planName)).ToList();
                    break;
            }

            return new TableData<AutoAttendant> { TotalItems = TotalItems, Items = Attendants };
        }
    }
}