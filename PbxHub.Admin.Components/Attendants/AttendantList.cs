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
        public EventCallback<int> OnDeleteAttendant { get; set; }

        [Parameter]
        public string SearchText { get; set; }

        protected int AttendantId { get; set; }

        public static Dictionary<string, string> HEADER_TABLE_ATTENDANT = new Dictionary<string, string>()
        {
            { "planName", "Name" },
            { "ttsOpenGreetingType", "TTS Open Type" },
            { "ttsClosedGreetingType", "TTS Closed Type" },
            { "timeBased", "Time Based" }
        };

        protected ConfirmMessageBox DeleteConfirmation { get; set; }

        protected void OnDeleteHandler(int attendantId)
        {
            AttendantId = attendantId;
            DeleteConfirmation.Show();
        }

        protected async Task ConfirmDelete(bool deleteConfirmed)
        {
            if (deleteConfirmed)
            {
                await OnDeleteAttendant.InvokeAsync(AttendantId);
            }
        }
    }
}
