using Microsoft.AspNetCore.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Fluxor.Blazor.Web.Components;
using MudBlazor;
using PbxHub.Common.Clients;
using PbxHub.Common.ToolTip;

namespace PbxHub.Admin.Components.Clients
{
    public class ClientEditBase : FluxorComponent
    {
        [Parameter] public AddEditClientCommand ClientModel { get; set; } = new();

        [Parameter] public EventCallback<AddEditClientCommand> OnSubmit { get; set; }

        [Parameter] public EventCallback OnCancel { get; set; }

        [Parameter] public List<ToolTip> ToolTips { get; set; }

        protected MudForm Form { get; set; }

        protected readonly AddEditClientValidator AddEditClientValidator = new();

        protected string GetToolTip(string name)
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

        protected async Task OnSubmitHandler()
        {
            await Form.Validate();

            if (Form.IsValid)
            {
                await OnSubmit.InvokeAsync(ClientModel);
            }
        }

        protected async Task OnCancelHandler()
        {
            await OnCancel.InvokeAsync();
        }
    }
}
