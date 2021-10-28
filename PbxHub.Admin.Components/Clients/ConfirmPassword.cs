using MudBlazor;
using PbxHub.Common.Auth;

namespace PbxHub.Admin.Components.Clients
{
    public partial class ConfirmPassword
    {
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

        public LoginInfo OnSubmit()
        {
            form.Validate();
            if (!ValidSuccess)
            {
                return null;
            }

            return LoginInfo;
        }
    }
}
