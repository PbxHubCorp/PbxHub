using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using System.Net;
using PbxHub.Admin.App.Models.Account;
using PbxHub.Admin.App.Services;
using System.Web;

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
                //var returnUrl = HttpUtility.ParseQueryString(new Uri(NavigationManager.Uri).Query)["/Pages/Dashboard/Dashboard"];
                NavigationManager.NavigateTo("/Pages/Dashboard/Dashboard");
            }
            catch (Exception ex)
            {
                loading = false;
                StateHasChanged();
            }
        }
    }
}
