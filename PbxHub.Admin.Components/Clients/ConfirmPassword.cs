using Microsoft.AspNetCore.Components;
using System.Collections.Generic;
using MudBlazor;
using PbxHub.Common.Auth;
using PbxHub.Common.ToolTip;

namespace PbxHub.Admin.Components.Clients
{
    public partial class ConfirmPassword
    {
        [Parameter]
        public List<ToolTip> ToolTips { get; set; } = new List<ToolTip>();

        private LoginInfo LoginInfo { get; set; } = new LoginInfo();
        private MudForm form { get; set; }
        private bool ValidSuccess { get; set; }
        private bool IsShowPassword { get; set; }
        private InputType PasswordInput = InputType.Password;
        private string PasswordInputIcon = Icons.Material.Outlined.VisibilityOff;

        public bool Validate()
        {
            form.Validate();
            return ValidSuccess;
        }

        public LoginInfo OnSubmit()
        {
            return LoginInfo;
        }

        private string GetToolTip(string name)
        {
            if (ToolTips == null)
            {
                return string.Empty;
            }

            var tooltip = ToolTips.Find(x => x.name.ToLower() == name.ToLower());

            if (tooltip == null)
            {
                return string.Empty;
            }
            else
            {
                return tooltip.description;
            }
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
    }
}
