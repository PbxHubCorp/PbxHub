using MudBlazor;
using Microsoft.AspNetCore.Components;

namespace PbxHub.Admin.Components.PopUpBoxes
{
    public partial class ChangePasswordDlg
    {
        private string CurrentPassword { get; set; }
        private string NewPassword { get; set; }
        private string ConfirmPassword { get; set; }
        private bool ShowDialog { get; set; }
        private bool IsShowPassword { get; set; }
        private InputType PasswordInput = InputType.Password;
        private string PasswordInputIcon = Icons.Material.Filled.VisibilityOff;        

        public void Show()
        {
            ShowDialog = true;
            StateHasChanged();
        }

        public void Close()
        {
            ShowDialog = false;
            StateHasChanged();
        }

        private void OnShowPassword()
        {
            if(IsShowPassword)
            {
                IsShowPassword = false;
                PasswordInputIcon = Icons.Material.Filled.VisibilityOff;
                PasswordInput = InputType.Password;
            }
            else
            {
                IsShowPassword = true;
                PasswordInputIcon = Icons.Material.Filled.Visibility;
                PasswordInput = InputType.Text;
            }
        }        

        private void OnClickHandler(string button)
        {
            if (button == "Cancel")
            {
                ShowDialog = false;
            }
        }
    }
}
