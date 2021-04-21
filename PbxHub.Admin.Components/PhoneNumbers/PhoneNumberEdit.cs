using Microsoft.AspNetCore.Components;
using PbxHub.Common;

namespace PbxHub.Admin.Components.PhoneNumbers
{
    public partial class PhoneNumberEdit
    {
        [Parameter]
        public PhoneNumber PhoneNumberModel { get; set; }
    }
}
