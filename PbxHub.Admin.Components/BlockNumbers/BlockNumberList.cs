using Microsoft.AspNetCore.Components;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using MudBlazor;
using PbxHub.Common;

namespace PbxHub.Admin.Components.BlockNumbers
{
    public partial class BlockNumberList
    {
        [Parameter]
        public int ClientId { get; set; }

        [Parameter]
        public List<BlockNumber> BlockNumbers { get; set; }

        [Parameter]
        public int TotalItems { get; set; }

        [Parameter]
        public EventCallback<int> OnDeleteBlockNumber { get; set; }

        [Parameter]
        public EventCallback<(int, int, string)> OnReloadTable { get; set; }

        private BlockNumber SelectedNumber { get; set; }
        private MudMessageBox MBox;
        private MudTable<BlockNumber> table;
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

        private async Task OnDeleteHandler(BlockNumber blockNumber)
        {
            SelectedNumber = blockNumber;
            bool? result = await MBox.Show();
            if (result != null)
            {
                await OnDeleteBlockNumber.InvokeAsync(blockNumber.id);
                _ = table.ReloadServerData();
            }
        }

        private void OnSearch(string text)
        {
            SearchText = text;
            table.ReloadServerData();
        }

        private async Task<TableData<BlockNumber>> Reload(TableState state)
        {
            await OnReloadTable.InvokeAsync((state.Page + 1, state.PageSize, SearchText));

            switch (state.SortLabel)
            {
                case "phone_number":
                    BlockNumbers = (BlockNumbers.OrderByDirection(state.SortDirection, o => o.phoneNumber)).ToList();
                    break;
                case "block_direction":
                    BlockNumbers = (BlockNumbers.OrderByDirection(state.SortDirection, o => o.direction)).ToList();
                    break;
                case "block_expiration":
                    BlockNumbers = (BlockNumbers.OrderByDirection(state.SortDirection, o => o.expiration)).ToList();
                    break;
            }

            return new TableData<BlockNumber> { TotalItems = TotalItems, Items = BlockNumbers };
        }
    }
}
