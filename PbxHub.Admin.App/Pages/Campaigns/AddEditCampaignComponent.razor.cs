using System.Threading.Tasks;
using Fluxor;
using Fluxor.Blazor.Web.Components;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using MudBlazor;
using PbxHub.Admin.App.Pages.Campaigns.Store;
using PbxHub.Common.Campaigns;

namespace PbxHub.Admin.App.Pages.Campaigns
{
    public class AddEditCampaignBase : FluxorComponent
    {
        [CascadingParameter]
        private MudDialogInstance? MudDialog { get; set; }

        [Inject] private IState<CampaignState> State { get; set; }
        [Inject] private IDispatcher Dispatcher { get; set; } = null!;
        
        [Parameter] public int ClientId { get; set; }
        
        protected MudForm Form { get; set; }
        protected readonly AddEditCampaignValidator AddEditCampaignValidator = new();
        
        protected AddEditCampaignCommand Model = new();

        protected override Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                State.StateChanged += OnStateChanged;
            }
            return base.OnAfterRenderAsync(firstRender);
        }

        private void OnStateChanged(object? sender, CampaignState e)
            => InvokeAsync(StateHasChanged);

        protected override void Dispose(bool disposing)
        {
            State.StateChanged -= OnStateChanged;
            base.Dispose(disposing);
        }

        protected async Task Submit()
        {
            await Form.Validate();

            if (Form.IsValid)
            {
                Dispatcher.Dispatch(new CampaignAddEditAction(Model));
            }
        }

        protected void OnCancelHandler()
        {
            MudDialog?.Close();
        }
        
        
    }
}