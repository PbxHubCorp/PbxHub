using Microsoft.AspNetCore.Components;
using System.Collections.Generic;
using MudBlazor;
using PbxHub.Common.ToolTip;

namespace PbxHub.Admin.Components.Users
{
    public partial class EditSipPassword
    {
        [Parameter]
        public List<ToolTip> ToolTips { get; set; } = new List<ToolTip>();

        private string NewPassword { get; set; }
        private string ConfirmPassword { get; set; }
        private bool IsShowPassword { get; set; }
        private InputType PasswordInput = InputType.Password;
        private string PasswordInputIcon = Icons.Material.Outlined.VisibilityOff;
        private MudForm form { get; set; }
        private bool ValidSuccess { get; set; }
        private MudTextField<string> NewPwdField { get; set; }

        public bool Validate()
        {
            form.Validate();
            return ValidSuccess;
        }

        public string OnSubmit()
        {
            return NewPassword;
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
