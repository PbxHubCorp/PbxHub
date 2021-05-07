using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using PbxHub.Common;
using PbxHub.Admin.Components.PopUpBoxes;
using System.Collections.Generic;
using MudBlazor;

namespace PbxHub.Admin.Components.Users
{
    public partial class UserEdit
    {
        [Parameter]
        public User UserModel { get; set; }

        [Parameter]
        public List<LicenseType> LicenseTypes { get; set; }

        [Parameter]
        public EventCallback<User> OnSaveUser { get; set; }

        [Parameter]
        public EventCallback OnDiscardUser { get; set; }

        [Parameter]
        public EventCallback<int> OnDeleteUser { get; set; }

        private DidListsDlg DidListDlg { get; set; }
        private ChangePasswordDlg ChangeSipPwdDlg { get; set; }
        private ChangePasswordDlg ChangePortalPwdDlg { get; set; }
        private ConfirmMessageBox DeleteConfirmation { get; set; }

        protected override Task OnInitializedAsync()
        {
            return base.OnInitializedAsync();
        }

        private void ShowDidListDlg()
        {
            DidListDlg.Show();
        }

        private void ShowChangeSipPwdDlg()
        {
            ChangeSipPwdDlg.Show();
        }

        private void ShowChangePortalPwdDlg()
        {
            ChangePortalPwdDlg.Show();
        }

        private async Task OnSaveHandler()
        {
            LicenseType type = LicenseTypes.Find(x => x.id == UserModel.licenseType.id);
            UserModel.licenseType = type;
            await OnSaveUser.InvokeAsync(UserModel);
        }

        private async Task OnDiscardHandler()
        {
            await OnDiscardUser.InvokeAsync();
        }

        private async Task OnDeleteHandler()
        {
            DeleteConfirmation.Show();
        }

        private void OnSendMailHandler()
        {

        }

        private async Task ConfirmDelete(bool deleteConfirmed)
        {
            if (deleteConfirmed)
            {
                await OnDeleteUser.InvokeAsync(UserModel.userId);
            }
        }
    }
}
