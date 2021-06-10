using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using MudBlazor;
using PbxHub.Common;

namespace PbxHub.Admin.Components.Account
{
    public partial class LoginForm : ComponentBase
    {
        [Parameter]
        public string ResetPasswordURL { get; set; }

        [Parameter]
        public string ErrorMessage { get; set; }

        [Parameter]
        public EventCallback<LoginInfo> OnLogined { get; set; }

        private MudForm form { get; set; }
        private bool ValidSuccess { get; set; }
        private LoginInfo LoginModel { get; set; } = new LoginInfo();
        private bool IsShowPassword { get; set; }
        private InputType PasswordInput = InputType.Password;
        private string PasswordInputIcon = Icons.Material.Outlined.VisibilityOff;
        private bool loading;

        private void OnShowPassword()
        {
            if (IsShowPassword)
            {
                IsShowPassword = false;
                PasswordInputIcon = Icons.Material.Outlined.VisibilityOff;
                PasswordInput = InputType.Password;
            }
            else
            {
                IsShowPassword = true;
                PasswordInputIcon = Icons.Material.Outlined.Visibility;
                PasswordInput = InputType.Text;
            }
        }

        private async Task OnSubmit()
        {
            loading = true;
            try
            {
                await OnLogined.InvokeAsync(LoginModel);
            }
            catch (Exception ex)
            {
                loading = false;
            }
            
            /*form.Validate();
            if (ValidSuccess)
            {
                await OnLogined.InvokeAsync(LoginModel);
            }*/
        }
    }
}
