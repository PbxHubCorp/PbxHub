using Microsoft.AspNetCore.Components;
using PbxHub.Common;
using System.Threading.Tasks;

namespace PbxHub.Admin.Components.PhoneNumbers
{
    public partial class PhoneNumberEdit
    {
        [Parameter]
        public PhoneNumber PhoneNumberModel { get; set; }

        [Parameter]
        public EventCallback<PhoneNumber> OnSavePhoneNumber { get; set; }

        [Parameter]
        public EventCallback OnDiscardPhoneNumber { get; set; }

        private async Task OnSaveHandler()
        {
            await OnSavePhoneNumber.InvokeAsync(PhoneNumberModel);
        }

        private async Task OnDiscardHandler()
        {
            await OnDiscardPhoneNumber.InvokeAsync();
        }
    }
}
