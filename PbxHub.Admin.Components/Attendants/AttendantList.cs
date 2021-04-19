using System.Collections.Generic;
using Microsoft.AspNetCore.Components;
using PbxHub.Common;

namespace PbxHub.Admin.Components.Attendants
{
    public partial class AttendantList : ComponentBase
    {
        [Parameter]
        public IEnumerable<Attendant> Attendants { get; set; } = new List<Attendant>();
    }
}
