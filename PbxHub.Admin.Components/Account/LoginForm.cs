using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using PbxHub.Common;

namespace PbxHub.Admin.Components.Account
{
    public partial class LoginForm : ComponentBase
    {
        [Parameter]
        public EventCallback<LoginInfo> OnSubmit { get; set; }

        private LoginInfo model = new LoginInfo();
        private bool loading;
        
        private async Task OnValidSubmit()
        {            
            try
            {
                loading = true;
                await OnSubmit.InvokeAsync(model);
            }
            catch (Exception ex)
            {
                loading = false;
                Console.WriteLine(ex);
            }
        }
    }
}
