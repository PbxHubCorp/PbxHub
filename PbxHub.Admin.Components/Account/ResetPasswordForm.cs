using System;
using System.Text.RegularExpressions;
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
                catch (Exception)
                {
                    ErrorMessage = "Your email or password is not valid.";
                }
                IsProcessing = false;
            }
        }

        private string ValidateCurrentPassword(string currentPassword)
        {
            if (string.IsNullOrWhiteSpace(currentPassword))
            {
                return ("Current Password should not be empty");
            }

            return null;
        }

        private string ValidateNewPassword(string newPassword)
        {
            if (string.IsNullOrWhiteSpace(newPassword))
            {
                return "New Password should not be empty";
            }

            if (CurPwdField.Value == newPassword)
            {
                return "New password cannot be same with current password!";
            }

            var hasNumber = new Regex(@"[0-9]+");
            var hasUpperChar = new Regex(@"[A-Z]+");
            var hasMiniMaxChars = new Regex(@".{8}");
            var hasLowerChar = new Regex(@"[a-z]+");
            var hasSymbols = new Regex(@"[!@#$%^&*()_+=\[{\]};:<>|./?,-]");

            if (!hasLowerChar.IsMatch(newPassword))
            {
                return "Password should contain at least one lower case letter.";
            }
            else if (!hasUpperChar.IsMatch(newPassword))
            {
                return "Password should contain at least one upper case letter.";
            }
            else if (!hasMiniMaxChars.IsMatch(newPassword))
            {
                return "Password should not be lesser than 8 characters.";
            }
            else if (!hasNumber.IsMatch(newPassword))
            {
                return "Password should contain at least one numeric value.";
            }

            else if (!hasSymbols.IsMatch(newPassword))
            {
                return "Password should contain at least one special case character.";
            }

            return null;
        }

        private string ValidateConfirmPassword(string confirmPassword)
        {
            if (string.IsNullOrWhiteSpace(confirmPassword))
            {
                return ("Confirm Password should not be empty");
            }

            if (NewPwdField.Value != confirmPassword)
            {
                return "Passwords don't match!";
            }

            return null;
        }
    }
}