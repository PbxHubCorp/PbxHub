using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Components;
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
        public List<PhoneNumber> CallerIds { get; set; }

        [Parameter]
        public List<CallerIdPool> CallerIdPools { get; set; }

        [Parameter]
        public EventCallback<User> OnSaveUser { get; set; }

        [Parameter]
        public EventCallback OnDiscardUser { get; set; }

        [Parameter]
        public EventCallback<LoginInfo> OnSetUserPassword { get; set; }

        [Inject]
        public IDialogService DialogService { get; set; }

        private MudForm form { get; set; }
        private bool ValidSuccess { get; set; }

        private async Task ShowDidListDlg()
        {
            var parameters = new DialogParameters { ["Dids"] = UserModel.didList == null ? new List<Did>() : UserModel.didList };
            var dialog = DialogService.Show<DidListsDlg>(null, parameters);
            var result = await dialog.Result;
            if (!result.Cancelled && UserModel != null)
            {
                HashSet<Did> data = (HashSet<Did>)result.Data;
                UserModel.didList = data.ToList();
            }
        }

        private async Task ShowChangeSipPwdDlg()
        {
            var parameters = new DialogParameters { ["CurPassword"] = UserModel.sipPassword };
            var dialog = DialogService.Show<ChangePasswordDlg>(null, parameters);
            var result = await dialog.Result;
            if (!result.Cancelled && UserModel != null)
            {
                UserModel.sipPassword = result.Data.ToString();
            }
        }

        private async Task ShowNumberListDlg()
        {
            PhoneNumber selPhoneNumber = CallerIds.Find(x => x.phoneNumber1 == UserModel.callerId);
            var parameters = new DialogParameters { ["PhoneNumbers"] = CallerIds, ["SelectedNumber"] = selPhoneNumber };
            var dialog = DialogService.Show<PhoneNumberListDlg>(null, parameters);
            var result = await dialog.Result;
            if (!result.Cancelled && UserModel != null)
            {
                PhoneNumber number = (PhoneNumber)result.Data;
                if (number != null)
                {
                    UserModel.callerId = number.phoneNumber1;
                }
            }
        }

        private async Task ShowCallerIdPoolListDlg()
        {
            CallerIdPool selCallerIdPool = UserModel.callerIdPool;
            var parameters = new DialogParameters { ["CallerIdPools"] = CallerIdPools, ["SelectedCallerIdPool"] = selCallerIdPool };
            var dialog = DialogService.Show<CallerIdPoolListDlg>(null, parameters);
            var result = await dialog.Result;
            if (!result.Cancelled && UserModel != null)
            {
                UserModel.callerIdPool = (CallerIdPool)result.Data;
            }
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

        private async Task ShowSetPasswordDlg()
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