using System.Collections.Generic;
using Microsoft.AspNetCore.Components;
using PbxHub.Common;

namespace PbxHub.Admin.Components.Attendants
{
    public partial class AttendantList
    {
        [Parameter]
        public IEnumerable<AutoAttendant> Attendants { get; set; } = new List<AutoAttendant>();
    }
}
