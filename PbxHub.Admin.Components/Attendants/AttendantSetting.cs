using Microsoft.AspNetCore.Components;
using PbxHub.Common;

namespace PbxHub.Admin.Components.Attendants
{
    public partial class AttendantSetting
    {
        [Parameter]
        public AutoAttendant AttendantModel { get; set; }

        public bool TtsType { get; set; }
        protected override void OnInitialized()
        {
            TtsType = AttendantModel.ttsForOpenGreeting;
        }
        private void OnClickHandler(string button)
        {
        }

        private void CheckedGreeting(bool checkValue)
        {
            if (AttendantModel.ttsForOpenGreeting != checkValue)
            {
                StateHasChanged();
                AttendantModel.ttsForOpenGreeting = checkValue;
            }
        }
    }
}
