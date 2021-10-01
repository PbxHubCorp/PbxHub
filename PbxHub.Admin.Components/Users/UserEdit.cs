using Microsoft.AspNetCore.Components;
using System.Threading.Tasks;
using System.Collections.Generic;
using MudBlazor;
using PbxHub.Admin.Components.PopUpBoxes;
using PbxHub.Common;

namespace PbxHub.Admin.Components.Users
{
    public partial class UserEdit
    {
        [Parameter]
        public User UserModel { get; set; }

        [Parameter]
        public List<LicenseType> LicenseTypes { get; set; }

        [Parameter]
        public List<AuthLevel> AuthLevels { get; set; }

        [Parameter]
        public EventCallback OnSelectCallerId { get; set; }

        [Parameter]
        public EventCallback OnSelectCallerIdPool { get; set; }

        [Parameter]
        public EventCallback<LoginInfo> OnSetUserPassword { get; set; }
        
        [Parameter]
        public EventCallback<User> OnSaveUser { get; set; }

        [Parameter]
        public EventCallback OnDiscardUser { get; set; }

        [Inject]
        public IDialogService DialogService { get; set; }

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

        private void OnShowDidListHandler()
        {
            var parameters = new DialogParameters { ["Dids"] = UserModel.didList == null ? new List<Did>() : UserModel.didList };
            DialogService.Show<DidListsDlg>(null, parameters);
        }

        private async Task OnChangeSipPwdHandler()
        {
            var dialog = DialogService.Show<ChangePasswordDlg>(null);
            var result = await dialog.Result;
            if (!result.Cancelled && UserModel != null)
            {
                UserModel.sipPassword = result.Data.ToString();
            }
        }

        private async Task OnSelectCallerIdHandler()
        {
            await OnSelectCallerId.InvokeAsync();
        }

        private async Task OnSelectCallerIdPoolHandler()
        {
            await OnSelectCallerIdPool.InvokeAsync();
        }

        private void SetLicenseType()
        {
            LicenseType type = LicenseTypes.Find(x => x.name == UserModel.licenseTypeName);
            UserModel.licenseType = type;
        }

        private async Task OnSaveHandler()
        {
            form.Validate();
            if (ValidSuccess)
            {
                SetLicenseType();
                await OnSaveUser.InvokeAsync(UserModel);
            }            
        }

        private async Task OnDiscardHandler()
        {
            await OnDiscardUser.InvokeAsync();
        }

        private async Task OnSetPasswordHandler()
        {
            var parameters = new DialogParameters { ["UserEmail"] = UserModel.portalEmail };
            var dialog = DialogService.Show<SetUserPasswordDlg>(null, parameters);
            var result = await dialog.Result;
            if (!result.Cancelled)
            {
                LoginInfo loginUser = (LoginInfo)result.Data;
                await OnSetUserPassword.InvokeAsync(loginUser);
            }
        }

        private void OnSendMailHandler()
        {

        }
    }
}