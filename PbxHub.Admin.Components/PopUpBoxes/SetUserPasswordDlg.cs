using Microsoft.AspNetCore.Components;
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
