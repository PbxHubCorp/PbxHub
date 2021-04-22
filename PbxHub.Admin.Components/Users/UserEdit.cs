using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using PbxHub.Common;
using PbxHub.Admin.Components.PopUpBoxes;

namespace PbxHub.Admin.Components.Users
{
    public partial class UserEdit
    {
        [Parameter]
        public User UserModel { get; set; }

        [Parameter]
        public EventCallback<User> OnSaveUser { get; set; }

        [Parameter]
        public EventCallback OnDiscardUser { get; set; }

        [Parameter]
        public EventCallback<int> OnDeleteUser { get; set; }

        public DidListsDlg didListDlg { get; set; }

        public ChangePasswordDlg changeSipPwdDlg { get; set; }

        public ChangePasswordDlg changePortalPwdDlg { get; set; }

        public ConfirmMessageBox DeleteConfirmation { get; set; }

        protected override Task OnInitializedAsync()
        {
            return base.OnInitializedAsync();
        }

        private void OnClickHandler(string button)
        {
        }

        protected void ShowDidListDlg()
        {
            didListDlg.Show();
        }

        protected void ShowChangeSipPwdDlg()
        {
            changeSipPwdDlg.Show();
        }

        protected void ShowChangePortalPwdDlg()
        {
            changePortalPwdDlg.Show();
        }

        protected async Task OnSaveHandler()
        {
            await OnSaveUser.InvokeAsync(UserModel);
        }

        protected async Task OnDiscardHandler()
        {
            await OnDiscardUser.InvokeAsync();
        }

        protected async Task OnDeleteHandler()
        {
            DeleteConfirmation.Show();
        }

        protected void OnSendMailHandler()
        {

        }

        protected async Task ConfirmDelete(bool deleteConfirmed)
        {
            if (deleteConfirmed)
            {
                await OnDeleteUser.InvokeAsync(UserModel.userId);
            }
        }
    }
}
