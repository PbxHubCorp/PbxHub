using Microsoft.AspNetCore.Components;
using MudBlazor;
using PbxHub.Common;

namespace PbxHub.Admin.Components.PopUpBoxes
{
    public partial class ConfirmPasswordDlg
    {
        [CascadingParameter]
        public MudDialogInstance MudDialog { get; set; }

        private LoginInfo LoginInfo { get; set; } = new LoginInfo();
        private MudForm form { get; set; }
        private bool ValidSuccess { get; set; }
        private bool IsShowPassword { get; set; }
        private InputType PasswordInput = InputType.Password;
        private string PasswordInputIcon = Icons.Material.Outlined.VisibilityOff;        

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
                MudDialog.Close(DialogResult.Ok<LoginInfo>(LoginInfo));
            }
        }

        private void OnCancelHandler()
        {
            MudDialog.Cancel();
        }
    }
}