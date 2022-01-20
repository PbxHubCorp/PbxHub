using System.Threading.Tasks;
using Fluxor.Blazor.Web.Components;
using Microsoft.AspNetCore.Components;
using MudBlazor;
using PbxHub.Common.Campaigns;

namespace PbxHub.Admin.App.Pages.Campaigns
{
    public class AddEditCampaignBase : FluxorComponent
    {
        
        [Parameter]
        public EventCallback<AddEditCampaignCommand> OnSubmit { get; set; }
        
        [Parameter]
        public EventCallback OnCancel { get; set; }
        
        [Parameter] public int ClientId { get; set; }

        [Parameter] public AddEditCampaignCommand AddEditModel { get; set; } = new();
        protected MudForm Form { get; set; }
        protected readonly AddEditCampaignValidator AddEditCampaignValidator = new();
        
        

        // protected override Task OnParametersSetAsync()
        // {
        //     if (AddEditModel?.Id == 0)
        //     {
        //         AddEditModel = new AddEditCampaignCommand();    
        //     }
        //
        //     return base.OnParametersSetAsync();
        // }
        
        protected async Task OnSubmitHandler()
        {
            await Form.Validate();

            if (Form.IsValid)
            {
                await OnSubmit.InvokeAsync(AddEditModel);
            }
        }

        protected async Task OnCancelHandler()
        {
            await OnCancel.InvokeAsync();
        }
        
    }
}