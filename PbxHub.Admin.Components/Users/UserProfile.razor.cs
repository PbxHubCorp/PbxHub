using Microsoft.AspNetCore.Components;
using System.Collections.Generic;
using System.Threading.Tasks;
using MudBlazor;
using PbxHub.Common.Users;
using PbxHub.Common.ToolTip;

namespace PbxHub.Admin.Components.Users
{
    public partial class UserProfile
    {
        [Parameter] public User UserModel { get; set; }

        [Parameter] public EventCallback OnShowDids { get; set; }

        [Parameter] public EventCallback OnEditRingTime { get; set; }

        [Parameter] public EventCallback<User> OnSaveUser { get; set; }

        [Parameter] public EventCallback OnDiscardUser { get; set; }

        [Parameter] public EventCallback OnResetVoiceMailPin { get; set; }

        [Inject] public IDialogService DialogService { get; set; }

        [Parameter] public List<ToolTip> ToolTips { get; set; }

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

        private async Task OnResetVoiceMailPinHandler()
        {
            await OnResetVoiceMailPin.InvokeAsync();
        }
    }
}
