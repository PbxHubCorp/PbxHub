using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using MudBlazor;
using PbxHub.Common;

namespace PbxHub.Admin.Components.Account
{
    public partial class ResetPasswordForm : ComponentBase
    {
        [Parameter]
        public string LoginURL { get; set; }

        [Parameter]
        public bool Required { get; set; }

        [Parameter]
        public EventCallback<LoginInfo> OnResetPassword { get; set; }

        private MudForm form { get; set; }
        private bool ValidSuccess { get; set; }
        private LoginInfo LoginModel { get; set; } = new LoginInfo();
        private string ConfirmPassword { get; set; }
        private bool IsProcessing { get; set; }
        private string ErrorMessage { get; set; }

        private bool IsShowPassword { get; set; }
        private InputType PasswordInput = InputType.Password;
        private string PasswordInputIcon = Icons.Material.Outlined.VisibilityOff;
        private MudTextField<string> CurPwdField;
        private MudTextField<string> NewPwdField;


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
            form.Validate();
            if (ValidSuccess)
            {
                IsProcessing = true;
                try
                {
                    await OnResetPassword.InvokeAsync(LoginModel);
                }
                catch (Exception ex)
                {
                    ErrorMessage = "Your email or password is not valid.";
                }
                IsProcessing = false;
            }
        }

        private string ValidateNewPassword(string newPassword)
        {
            if (CurPwdField.Value == newPassword)
            {
                return "New password cannot be same with current password!";
            }
            return null;
        }

        private string ValidateConfirmPassword(string confirmPassword)
        {
            if (NewPwdField.Value != confirmPassword)
            {
                return "Passwords don't match!";
            }
            return null;
        }
    }
}