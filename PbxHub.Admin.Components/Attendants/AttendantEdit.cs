using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using MudBlazor;
using PbxHub.Admin.Components.PopUpBoxes;
using PbxHub.Common;

namespace PbxHub.Admin.Components.Attendants
{
    public partial class AttendantEdit
    {
        [Parameter]
        public AutoAttendant AutoAttendant { get; set; }

        [Parameter]
        public List<DigitRoute> DigitRoutes { get; set; }

        [Parameter]
        public List<DestinationType> DestinationTypes { get; set; }

        [Parameter]
        public List<PbxTimeZone> PbxTimeZones { get; set; }

        [Parameter]
        public bool TtsForGreeting { get; set; }

        [Parameter]
        public bool Processing { get; set; }

        [Parameter]
        public EventCallback<AutoAttendant> OnSaveAutoAttendant { get; set; }

        [Parameter]
        public EventCallback<AutoAttendant> OnDiscardAntoAttendant { get; set; }

        private async Task SaveAutoAttendant(AutoAttendant attendant)
        {
            await OnSaveAutoAttendant.InvokeAsync(attendant);
        }

        private async Task DiscardAutoAttendant()
        {
            await OnDiscardAntoAttendant.InvokeAsync();
        }
    }
}
