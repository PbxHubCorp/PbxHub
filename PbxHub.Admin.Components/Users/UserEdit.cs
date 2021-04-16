using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using PbxHub.Common;
using PbxHub.Admin.Components.PopUpBoxes;

namespace PbxHub.Admin.Components.Users
{
    public partial class UserEdit : ComponentBase
    {
        [Parameter]
        public User UserModel { get; set; }

        public DidListsDlg didListDlg { get; set; }

        public ChangePwdDlg changeSipPwdDlg { get; set; }

        public ChangePwdDlg changePortalPwdDlg { get; set; }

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
