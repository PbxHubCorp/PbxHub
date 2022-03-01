using Microsoft.AspNetCore.Components;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using MudBlazor;
using PbxHub.Common.ToolTip;

namespace PbxHub.Admin.Components.ToolTips
{
    public partial class ToolTipList
    {
        [Parameter] public List<ToolTip> ToolTips { get; set; }

        [Parameter] public int TotalItems { get; set; }

        [Parameter] public List<string> Categories { get; set; }

        [Parameter] public EventCallback<ToolTip> OnEditToolTip { get; set; }

        [Parameter] public EventCallback<ToolTipListParameters> OnReloadTable { get; set; }

        private MudTable<ToolTip> table;
        private string SearchText = null;
        private string Category { get; set; } = "All";
        private string _category = string.Empty;

        protected override void OnInitialized()
        {
            _category = Category;
            base.OnInitialized();
        }

        protected override void OnParametersSet()
        {
            if (_category != Category)
            {
                _category = Category;
                _ = table.ReloadServerData();
            }
            base.OnParametersSet();
        }

        private void OnCategoryChangedHandler(string value)
        {
            Category = value;
            _ = table.ReloadServerData();
        }

        private void OnSearchHandler(string text)
        {
            SearchText = text;
            _ = table.ReloadServerData();
        }

        private async Task OnEditHandler(ToolTip tooltip)
        {
            await OnEditToolTip.InvokeAsync(tooltip);
        }

        private async Task<TableData<ToolTip>> OnReloadTableHandler(TableState state)
        {
            await OnReloadTable.InvokeAsync(
                new ToolTipListParameters
                {
                    Category = Category,
                    PageNumber = state.Page + 1,
                    PageSize = state.PageSize,
                    SearchTerm = SearchText
                }
            );

            switch (state.SortLabel)
            {
                case "type":
                    ToolTips = (ToolTips.OrderByDirection(state.SortDirection, o => o.type)).ToList();
                    break;
                case "category":
                    ToolTips = (ToolTips.OrderByDirection(state.SortDirection, o => o.category)).ToList();
                    break;
                case "name":
                    ToolTips = (ToolTips.OrderByDirection(state.SortDirection, o => o.name)).ToList();
                    break;
            }

            return new TableData<ToolTip> { TotalItems = TotalItems, Items = ToolTips };
        }
    }
}
