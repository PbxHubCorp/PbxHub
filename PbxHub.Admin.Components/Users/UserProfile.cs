using Microsoft.AspNetCore.Components;
using System.Threading.Tasks;
using System.Collections.Generic;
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
        public EventCallback OnShowDids { get; set; }

        [Parameter]
        public EventCallback OnEditRingTime { get; set; }

        [Parameter]
        public EventCallback<User> OnSaveUser { get; set; }

        [Parameter]
        public EventCallback OnDiscardUser { get; set; }

        [Inject]
        public IDialogService DialogService { get; set; }

        private async Task OnShowDidListHandler()
        {
            await OnShowDids.InvokeAsync();
        }

        private async Task OnEditRingTimeHandler()
        {
            await OnEditRingTime.InvokeAsync();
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
