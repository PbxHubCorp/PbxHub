using Microsoft.AspNetCore.Components;
using System.Text.RegularExpressions;
using MudBlazor;
using PbxHub.Common;

namespace PbxHub.Admin.Components.PopUpBoxes
{
    public partial class SetUserPasswordDlg
    {
        [Parameter]
        public string UserEmail { get; set; }

        [CascadingParameter]
        public MudDialogInstance MudDialog { get; set; }

        private LoginInfo LoginModel { get; set; } = new LoginInfo();
        private bool IsShowPassword { get; set; }
        private InputType PasswordInput = InputType.Password;
        private string PasswordInputIcon = Icons.Material.Outlined.VisibilityOff;
        private MudForm form { get; set; }
        private bool ValidSuccess { get; set; }
        private string ConfirmPassword { get; set; }
        private MudTextField<string> NewPwdField { get; set; }

        protected override void OnParametersSet()
        {
            LoginModel.email = UserEmail;
            base.OnParametersSet();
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

        private void OnSubmitHandler()
        {
            form.Validate();
            if (ValidSuccess)
            {
                MudDialog.Close(DialogResult.Ok<LoginInfo>(LoginModel));
            }
        }

        private void OnCancelHandler()
        {
            MudDialog.Cancel();
        }

        private string ValidateNewPassword(string newPassword)
        {
            if (string.IsNullOrWhiteSpace(newPassword))
            {
                return "New Password should not be empty";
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