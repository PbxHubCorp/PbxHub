using System.Collections.Generic;
using Microsoft.AspNetCore.Components;
using PbxHub.Common;

namespace PbxHub.Admin.Components.Attendants
{
    public partial class AttendantSetting : ComponentBase
    {
        [Parameter]
        public Attendant AttendantModel { get; set; }
        private void OnClickHandler(string button)
        {
        }

    }
}
