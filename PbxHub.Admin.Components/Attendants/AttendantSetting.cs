using Microsoft.AspNetCore.Components;
using PbxHub.Common;

namespace PbxHub.Admin.Components.Attendants
{
    public partial class AttendantSetting
    {
        [Parameter]
        public Attendant AttendantModel { get; set; }
        private void OnClickHandler(string button)
        {
        }

    }
}
