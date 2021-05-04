using PbxHub.Admin.Components.PopUpBoxes;
using PbxHub.Admin.App.Pages.Account;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using System;

namespace PbxHub.Admin.App.Shared
{
    public partial class MainLayout
    {
        public bool IsLogin { get; set; }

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