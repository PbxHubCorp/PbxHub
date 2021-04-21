using System;
using Microsoft.AspNetCore.Components;
using PbxHub.Common;

namespace PbxHub.Admin.Components.PopUpBoxes
{
    public partial class LoginForm: ComponentBase
    {

        [Parameter]
        public LoginUser model { get; set; }

        private bool loading;

        private void OnValidSubmit()
        {
            loading = true;
            
        }
    }
}
