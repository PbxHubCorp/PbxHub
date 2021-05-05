using Microsoft.AspNetCore.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Threading.Tasks;

namespace PbxHub.Admin.Components.Shared
{
    public partial class CustomDataTable<InputType>
    {
        [Parameter]
        public InputType TItem { get; set; }

        [Parameter]
        public List<InputType> TItems { get; set; }

        [Parameter]
        public string SearchText { get; set; }

        [Parameter]
        public string SearchFieldName { get; set; }

        [Parameter]
        public string IdFieldName { get; set; }

        [Parameter]
        public string EditUrlPrefix { get; set; }

        [Parameter]
        public int PageSize { get; set; }

        [Parameter]
        public Dictionary<string, string> VisibleHeaders { get; set; }

        [Parameter]
        public string ClassName { get; set; }

        [Parameter]
        public bool ItemEdit { get; set; }

        [Parameter]
        public bool ItemSelect { get; set; }

        [Parameter]
        public bool ItemDelete { get; set; }

        [Parameter]
        public EventCallback<int> OnItemDeleted { get; set; }

        [Parameter]
        public EventCallback<InputType> OnItemEdited { get; set; }

        [Parameter]
        public EventCallback<(InputType, bool)> OnItemChecked { get; set; }

        private List<InputType> FilteredItems;
                
        protected override void OnInitialized()
        {
        }

        protected override void OnParametersSet()
        {
            if (SearchText != null)
            {   
                FilteredItems = (TItems.Where(item => (item.GetType().GetProperty(SearchFieldName).GetValue(item, null)).ToString().ToLower().Contains(SearchText.ToLower()))).ToList();
            }
            else
            {
                FilteredItems = TItems;
            }
            StateHasChanged();
        }

        private async Task DeleteItem(int itemId)
        {
            await OnItemDeleted.InvokeAsync(itemId);
        }

        private async Task EditItem(InputType item)
        {
            await OnItemEdited.InvokeAsync(item);
        }

        private async Task SelectedItem(InputType item, bool value)
        {
            await OnItemChecked.InvokeAsync((item, value));
        }

        private static LambdaExpression CreatePropertyGetterExpression(Type entityType, string propertyName)
        {
            PropertyInfo property = entityType.GetProperty(propertyName);
            var parameter = Expression.Parameter(entityType, "e");
            var body = Expression.MakeMemberAccess(parameter, property);
            var convert = Expression.Convert(body, typeof(object));
            return Expression.Lambda(convert, parameter);
        }

        private static Expression<Func<TEntity, object>> CreatePropertyGetterExpression<TEntity>(string propertyName)
        {
            return (Expression<Func<TEntity, object>>)CreatePropertyGetterExpression(typeof(TEntity), propertyName);
        }
    }
}
