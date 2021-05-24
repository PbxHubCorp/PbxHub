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
        public EventCallback<User> OnSaveUser { get; set; }

        [Parameter]
        public EventCallback OnDiscardUser { get; set; }

        [Parameter]
        public EventCallback<int> OnDeleteUser { get; set; }

        [Inject]
        public IDialogService DialogService { get; set; }

        /*private MudMessageBox MBox { get; set; }*/
        private MudForm form { get; set; }
        private bool ValidSuccess { get; set; }

        private async Task ShowDidListDlg()
        {
            var parameters = new DialogParameters { ["Dids"] = UserModel.didList };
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

        private async Task ShowChangePortalPwdDlg()
        {
            var parameters = new DialogParameters { ["CurPassword"] = UserModel.portalPassword };
            var dialog = DialogService.Show<ChangePasswordDlg>(null, parameters);
            var result = await dialog.Result;
            if (!result.Cancelled && UserModel != null)
            {
                UserModel.portalPassword = result.Data.ToString();
            }
        }

        private void SetLicenseType()
        {
            if (UserModel.licenseTypeName == "None")
            {
                UserModel.licenseType = null;
            }
            else
            {
                LicenseType type = LicenseTypes.Find(x => x.name == UserModel.licenseTypeName);
                UserModel.licenseType = type;
            }
        }

        private async Task OnSaveHandler()
        {
            form.Validate();
            if (ValidSuccess)
            {
                LicenseType type = LicenseTypes.Find(x => x.name == UserModel.licenseTypeName);
                UserModel.licenseType = type;
                await OnSaveUser.InvokeAsync(UserModel);
            }            
        }

        private async Task OnDiscardHandler()
        {
            await OnDiscardUser.InvokeAsync();
        }

        private void OnSendMailHandler()
        {

        }
    }
}
