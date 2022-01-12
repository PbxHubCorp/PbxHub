using Fluxor;
using Fluxor.Blazor.Web.Components;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using MudBlazor;
using PbxHub.Admin.App.Pages.Campaigns.Models;
using PbxHub.Admin.App.Pages.Campaigns.Store;

namespace PbxHub.Admin.App.Pages.Campaigns
{
    public class CreateCampaignBase : FluxorComponent
    {
        [CascadingParameter]
        private MudDialogInstance? MudDialog { get; set; }
        [Parameter] public int ClientId { get; set; }
        
        protected CreateCampaignRequest Model = new();

        protected void OnValidSubmit(EditContext context)
        {
            StateHasChanged();
        }
        
    }
}