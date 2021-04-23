using PbxHub.Admin.Components.PopUpBoxes;
using PbxHub.Admin.App.Pages.Account;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using System;

namespace PbxHub.Admin.App.Shared
{
    public partial class MainLayout
    {
        protected AppVersion _versionpopup { get; set; }

        public bool IsLogin { get; set; }

        public LoginPage _login { get; set; }

        protected void AppVersionPop()
        {
            _versionpopup.Show();
        }

        public void login()
        {
            IsLogin = true;            
        }

        public void logout()
        {
            IsLogin = false;
        }
    }
}