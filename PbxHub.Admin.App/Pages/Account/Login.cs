using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using System.Net;


namespace PbxHub.Admin.App.Pages.Account
{
    public partial class Login
    {
        public bool IsLogin { get; set; }

        [Inject]
        public NavigationManager NavigationManager { get; set; }

        protected void Signin()
        {
            IsLogin = true;
            NavigationManager.NavigateTo("/Pages/Dashboard/Dashboard");
        }

        protected void Signout()
        {
            IsLogin = false;
        }
    }
}
