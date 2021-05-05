using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using PbxHub.Common;
using PbxHub.Admin.Components.PopUpBoxes;

namespace PbxHub.Admin.Components.Attendants
{
    public partial class AttendantList
    {
        [Parameter]
        public List<AutoAttendant> Attendants { get; set; }

        [Parameter]
        public string SearchText { get; set; }

        [Parameter]
        public EventCallback<int> OnDeleteAttendant { get; set; }

        private int AttendantId { get; set; }
        private ConfirmMessageBox DeleteConfirmation { get; set; }

        private static Dictionary<string, string> HEADER_TABLE_ATTENDANT = new Dictionary<string, string>()
        {
            { "planName", "Name" },
            { "ttsOpenGreetingType", "TTS Open Type" },
            { "ttsClosedGreetingType", "TTS Closed Type" },
            { "timeBased", "Time Based" }
        };

        private void OnDeleteHandler(int attendantId)
        {
            AttendantId = attendantId;
            DeleteConfirmation.Show();
        }

        private async Task ConfirmDelete(bool deleteConfirmed)
        {
            if (deleteConfirmed)
            {
                await OnDeleteAttendant.InvokeAsync(AttendantId);
            }
        }
    }
}
