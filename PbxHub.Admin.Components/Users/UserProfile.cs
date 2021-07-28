using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Components;
using MudBlazor;
using PbxHub.Admin.Components.PopUpBoxes;
using PbxHub.Common;

namespace PbxHub.Admin.Components.Users
{
    public partial class UserProfile
    {
        [Parameter]
        public User UserModel { get; set; }

        [Parameter]
        public EventCallback<User> OnSaveUser { get; set; }

        [Parameter]
        public EventCallback OnDiscardUser { get; set; }

        [Inject]
        public IDialogService DialogService { get; set; }

        private async Task ShowDidListDlg()
        {
            var parameters = new DialogParameters { ["Dids"] = UserModel.didList == null ? new List<Did>() : UserModel.didList };
            var dialog = DialogService.Show<DidListsDlg>(null, parameters);
        }

        private async Task ShowRingTimeEditDlg()
        {
            var parameters = new DialogParameters { ["RingTime"] = UserModel.ringTime };
            var dialog = DialogService.Show<RingTimeEditDlg>(null, parameters);
            var result = await dialog.Result;
            if (!result.Cancelled && UserModel != null)
            {
                UserModel.ringTime = (int)result.Data;                
            }
        }

        private async Task OnSaveHandler()
        {
            await OnSaveUser.InvokeAsync(UserModel);
        }

        private async Task OnDiscardHandler()
        {
            await OnDiscardUser.InvokeAsync();
        }
    }
}
