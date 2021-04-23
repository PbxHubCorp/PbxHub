using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using PbxHub.Common;

namespace PbxHub.Admin.Components.Account
{
    public partial class LoginForm : ComponentBase
    {

        LoginInfo model = new LoginInfo();

        [Parameter]
        public EventCallback<LoginInfo> OnSubmit { get; set; }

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
