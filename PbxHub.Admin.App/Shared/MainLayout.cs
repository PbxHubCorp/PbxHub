using PbxHub.Admin.Components.PopUpBoxes;
using System;

namespace PbxHub.Admin.App.Shared
{
    public partial class MainLayout
    {
        protected AppVersion _versionpopup { get; set; }

        protected void AppVersionPop()
        {
            _versionpopup.Show();
        }
    }
}
