using Microsoft.AspNetCore.Components;
using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using MudBlazor;
using PbxHub.Common.Auth;
using PbxHub.Common.Users;
using PbxHub.Common.ToolTip;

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
        public EventCallback OnEditFollowMes { get; set; }

        [Parameter]
        public EventCallback OnShowDids { get; set; }

        [Parameter]
        public EventCallback OnSelectCallerId { get; set; }

        [Parameter]
        public EventCallback OnSelectCallerIdPool { get; set; }

        [Parameter]
        public EventCallback OnEditUserPassword { get; set; }

        [Parameter]
        public EventCallback OnEditSipPassword { get; set; }
        
        [Parameter]
        public EventCallback<User> OnSaveUser { get; set; }

        [Parameter]
        public EventCallback OnDiscardUser { get; set; }

        [Parameter]
        public EventCallback OnViewQueues { get; set; }

        [Inject]
        public IDialogService DialogService { get; set; }

        [Parameter]
        public List<ToolTip> ToolTips { get; set; }

        private MudForm form { get; set; }
        private bool ValidSuccess { get; set; }
        private bool IsShowPassword { get; set; }
        private InputType PasswordInput = InputType.Password;
        private string PasswordInputIcon = Icons.Material.Outlined.VisibilityOff;
        private bool IsLowUser { get; set; }

        protected override Task OnParametersSetAsync()
        {
            if (UserModel != null && UserModel.licenseType == null)
            {
                UserModel.licenseType = LicenseTypes.Find(
                    x => String.Equals(x.name, "LowLevel", StringComparison.InvariantCultureIgnoreCase));
            }

            if (UserModel != null)
            {
                IsLowUser = String.Equals(UserModel.licenseTypeName, "LowLevel", StringComparison.InvariantCultureIgnoreCase);
            }

            return base.OnParametersSetAsync();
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

        private async Task OnEditFollowMeListHandler()
        {
            await OnEditFollowMes.InvokeAsync();
        }

        private async Task OnShowDidListHandler()
        {
            await OnShowDids.InvokeAsync();
        }

        private async Task OnEditSipPwdHandler()
        {
            await OnEditSipPassword.InvokeAsync();            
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
            await form.Validate();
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

        private async Task OnViewQueuesHandler()
        {
            await OnViewQueues.InvokeAsync();
        }

        private async Task OnEditUserPwdHandler()
        {
            await OnEditUserPassword.InvokeAsync();            
        }

        private void OnSendMailHandler()
        {

        }
    }
}