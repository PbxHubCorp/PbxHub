using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using System.Threading.Tasks;
using MudBlazor;
using PbxHub.Common.Auth;

namespace PbxHub.Admin.Components.Auth
{
    public partial class LoginForm : ComponentBase
    {
        [Parameter]
        public string ResetPasswordURL { get; set; }

        [Parameter]
        public EventCallback<LoginInfo> OnLogined { get; set; }

        [Parameter]
        public string ErrorMessage { get; set; }

        private LoginInfo LoginModel { get; set; } = new LoginInfo();
        private bool IsProcessing { get; set; }
        private bool IsShowPassword { get; set; }
        private InputType PasswordInput = InputType.Password;
        private string PasswordInputIcon = Icons.Material.Outlined.VisibilityOff;

        protected override Task OnInitializedAsync()
        {
            IsProcessing = false;
            return base.OnInitializedAsync();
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

        private async Task OnSubmit(EditContext context)
        {
            if (context.Validate())
            {
                IsProcessing = true;
                await OnLogined.InvokeAsync(LoginModel);
                IsProcessing = false;
            }
        }
    }
}