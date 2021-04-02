using System;
using System.Collections.Generic;
using System.Text;

namespace PbxHub.Admin.Components.PopUpBoxes
{
    public partial class AppVersion
    {
        public string Version = "0.1";

        public bool ShowDialog { get; set; }

        public void Show()
        {
            ShowDialog = true;
            //StateHasChanged();
        }

        public void Close()
        {
            ShowDialog = false;
            //StateHasChanged();
        }
    }
}
