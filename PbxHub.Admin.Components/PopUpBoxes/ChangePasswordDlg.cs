using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace PbxHub.Admin.Components.PopUpBoxes
{
    public partial class ChangePasswordDlg
    {
        [Parameter]
        public string CurPassword { get; set; }

        [CascadingParameter]
        public MudDialogInstance MudDialog { get; set; }

        private string CurrentPassword { get; set; }
        private string NewPassword { get; set; }
        private string ConfirmPassword { get; set; }
        private bool IsShowPassword { get; set; }
        private InputType PasswordInput = InputType.Password;
        private string PasswordInputIcon = Icons.Material.Outlined.VisibilityOff;
        private MudForm form { get; set; }
        private bool ValidSuccess { get; set; }
        private MudTextField<string> NewPwdField { get; set; }

        private void OnShowPassword()
        {
            if(IsShowPassword)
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
                MudDialog.Close(DialogResult.Ok<string>(NewPassword));
            }            
        }

        private void OnCancelHandler()
        {
            MudDialog.Cancel();
        }

        private string ValidateCurrentPassword(string currentPassword)
        {
            if (CurPassword != null && CurPassword != currentPassword)
            {
                return "Current password is not correct!";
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
