using Microsoft.AspNetCore.Components;

namespace PbxHub.Admin.App.Shared
{
    public class RedirectToLogin : ComponentBase
    {
        [Inject]
        protected NavigationManager Nav { get; set; }

        protected override void OnInitialized()
        {
            Nav.NavigateTo($"{Nav.BaseUri}account/login");
        }
    }
}
