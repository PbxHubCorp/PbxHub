using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using MudBlazor;
using PbxHub.Common;

namespace PbxHub.Admin.Components.Account
{
    public partial class LoginForm : ComponentBase
    {
        [Parameter]
        public string ResetPasswordURL { get; set; }

        [Parameter]
        public EventCallback<LoginInfo> OnLogined { get; set; }

        private LoginInfo LoginModel { get; set; } = new LoginInfo();
        private bool IsProcessing { get; set; }
        private string ErrorMessage { get; set; }

        private bool IsShowPassword { get; set; }
        private InputType PasswordInput = InputType.Password;
        private string PasswordInputIcon = Icons.Material.Outlined.VisibilityOff;

        protected override Task OnInitializedAsync()
        {
            IsProcessing = false;
            return base.OnInitializedAsync();
        }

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

        private async Task OnSubmit(EditContext context)
        {
            if (context.Validate())
            {
                IsProcessing = true;
                try
                {
                    await OnLogined.InvokeAsync(LoginModel);
                }
                catch (Exception ex)
                {
                    ErrorMessage = "Your email or password is not valid.";
                    Console.WriteLine(ex.Message);
                }
                IsProcessing = false;
            }
        }
    }
}
