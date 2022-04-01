using Microsoft.AspNetCore.Components;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MudBlazor;
using PbxHub.Common.Shared;
using PbxHub.Shared;

namespace PbxHub.Admin.Components.Reporting
{
    public partial class EligibleFiledList
    {
        [Parameter] public List<string> FieldValues { get; set; }

        [Parameter] public int TotalItems { get; set; }

        [Parameter] public bool IsMultiple { get; set; }

        [Parameter] public HashSet<string> SelectedFields { get; set; }

        [Parameter] public EventCallback<ListParameters> OnReloadTable { get; set; }

        [Parameter] public EventCallback<HashSet<string>> OnSelectedFields { get; set; }

        private MudTable<string> table;
        private string SearchText = null;

        protected override void OnParametersSet()
        {
            if (SelectedFields == null)
            {
                SelectedFields = new HashSet<string>();
            }

            base.OnParametersSet();
        }

        private void OnSearchHandler(string text)
        {
            SearchText = text;
            table.ReloadServerData();
        }

        private async Task<TableData<string>> Reload(TableState state)
        {
            await OnReloadTable.InvokeAsync(
                new ListParameters
                {
                    PageNumber = state.Page + 1,
                    PageSize = state.PageSize,
                    SearchText = SearchText
                }
            );

            return new TableData<string> { TotalItems = TotalItems, Items = FieldValues };
        }

        private async Task OnSelectedItemsChanged(HashSet<string> selectedFields)
        {
            if (IsMultiple == false)
            {
                if (selectedFields.Count > 0)
                {
                    var field = selectedFields.Last();
                    SelectedFields.Clear();
                    SelectedFields.Add(field);
                }
                else
                {
                    SelectedFields.Clear();
                }
            }
            else
            {
                SelectedFields = selectedFields;
            }

            await OnSelectedFields.InvokeAsync(SelectedFields);
        }
    }
}
