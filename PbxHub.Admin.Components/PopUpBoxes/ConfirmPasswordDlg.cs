using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace PbxHub.Admin.Components.PopUpBoxes
{
    public partial class ConfirmPasswordDlg
    {
        [CascadingParameter]
        public MudDialogInstance MudDialog { get; set; }

        private string PasswordValue { get; set; }
        private bool IsShowPassword { get; set; }
        private InputType PasswordInput = InputType.Password;
        private string PasswordInputIcon = Icons.Material.Outlined.VisibilityOff;
        private MudForm form { get; set; }
        private bool ValidSuccess { get; set; }

        protected override void OnParametersSet()
        {
            PasswordValue = null;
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

        private async Task OnSubmitHandler()
        {
            form.Validate();
            if (ValidSuccess)
            {
                MudDialog.Close(DialogResult.Ok<string>(PasswordValue));
            }
        }

        private void OnCancelHandler()
        {
            MudDialog.Cancel();
        }
    }
}
