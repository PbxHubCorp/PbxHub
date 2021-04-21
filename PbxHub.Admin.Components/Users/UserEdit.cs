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

        public DidListsDlg didListDlg { get; set; }

        public ChangePasswordDlg changeSipPwdDlg { get; set; }

        public ChangePasswordDlg changePortalPwdDlg { get; set; }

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
    }
}
