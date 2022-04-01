using Microsoft.AspNetCore.Components;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using MudBlazor;
using PbxHub.Common.BlockNumber;
using PbxHub.Common.ToolTip;
using PbxHub.Common.Shared;
using PbxHub.Shared;

namespace PbxHub.Admin.Components.BlockNumbers
{
    public partial class BlockNumberList
    {
        [Parameter] public int ClientId { get; set; }

        [Parameter] public List<BlockNumber> BlockNumbers { get; set; }

        [Parameter] public int TotalItems { get; set; }

        [Parameter] public EventCallback<BlockNumber> OnEditBlockNumber { get; set; }

        [Parameter] public EventCallback<BlockNumber> OnDeleteBlockNumber { get; set; }

        [Parameter] public EventCallback<ListParameters> OnReloadTable { get; set; }

        [Parameter] public List<ToolTip> ToolTips { get; set; }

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

        private string GetToolTip(string name)
        {
            if (ToolTips == null)
            {
                return string.Empty;
            }

            var tooltip = ToolTips.Find(x => x.name.ToLower() == name.ToLower());

            if (tooltip == null)
            {
                return string.Empty;
            }
            else
            {
                return tooltip.description;
            }
        }

        private async Task OnEditHandler(BlockNumber blockNumber)
        {
            await OnEditBlockNumber.InvokeAsync(blockNumber);
        }

        private async Task OnDeleteHandler(BlockNumber blockNumber)
        {
            await OnDeleteBlockNumber.InvokeAsync(blockNumber);
            _ = table.ReloadServerData();
        }

        private void OnSearch(string text)
        {
            SearchText = text;
            table.ReloadServerData();
        }

        private async Task<TableData<BlockNumber>> Reload(TableState state)
        {
            await OnReloadTable.InvokeAsync(
                new ListParameters
                {
                    PageNumber = state.Page + 1,
                    PageSize = state.PageSize,
                    SearchText = SearchText
                }
            );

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
