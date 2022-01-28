using Microsoft.AspNetCore.Components;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using MudBlazor;
using PbxHub.Common.Clients;
using PbxHub.Common.ToolTip;

namespace PbxHub.Admin.Components.Clients
{
    public partial class ClientList
    {
        [Parameter] public List<Client> Clients { get; set; }

        [Parameter] public bool IsDeletePermission { get; set; }

        [Parameter] public EventCallback<int> OnEditClient { get; set; }

        [Parameter] public EventCallback<int> OnDeleteClient { get; set; }

        [Parameter] public List<ToolTip> ToolTips { get; set; }

        private string SearchText;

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

        private async Task OnEditHandler(int clientId)
        {
            await OnEditClient.InvokeAsync(clientId);
        }

        private async Task OnDeleteHandler(int clientId)
        {
            await OnDeleteClient.InvokeAsync(clientId);
        }

        private void OnSearch(string text)
        {
            SearchText = text;
        }
    }
}