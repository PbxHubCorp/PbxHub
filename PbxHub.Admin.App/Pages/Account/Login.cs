using System;
using Microsoft.AspNetCore.Components;
using PbxHub.Common;
using PbxHub.Admin.App.Services;

namespace PbxHub.Admin.App.Pages.Account
{
    public partial class Login
    {       

        [Inject]
        public IAccountService AccountService{ get; set; }

        [Inject]
        public NavigationManager NavigationManager { get; set; }

        LoginUser model = new LoginUser();
        private bool loading;

        private async void OnValidSubmit()
        {
            loading = true;
            try
            {
                await AccountService.Login(model);
                NavigationManager.NavigateTo("/dashboard");
            }
            catch (Exception ex)
            {
                loading = false;
            }
        }
    }
}
