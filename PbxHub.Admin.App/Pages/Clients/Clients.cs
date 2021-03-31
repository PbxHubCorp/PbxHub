using PbxHub.Admin.App.Pages.Components.ClientInfo;
using System;

namespace PbxHub.Admin.App.Pages.Clients
{
    public partial class Clients
    {
        protected ClientInfo _clientinfo { get; set; }

        protected void ShowClientInfo()
        {
            _clientinfo.Show();
        }
    }
}
