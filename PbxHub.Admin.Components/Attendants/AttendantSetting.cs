using Microsoft.AspNetCore.Components;
using PbxHub.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PbxHub.Admin.Components.Attendants
{
    public partial class AttendantSetting
    {
        [Parameter]
        public AutoAttendant AttendantModel { get; set; }

        [Parameter]
        public bool TTSForGreeting { get; set; }

        [Parameter]
        public IEnumerable<PbxTimeZone> PbxTimeZones { get; set; }

        [Parameter]
        public EventCallback<AutoAttendant> OnSaveAutoAttendant { get; set; }

        [Parameter]
        public EventCallback<AutoAttendant> OnDiscardAntoAttendant { get; set; }

        private OpenHoursDlg openHoursDlg;
        private string OpenHoursDlgTitle { get; set; }
        private OpenHours OpenHoursModel { get; set; }        
        protected int CurOpenHoursId { get; set; }
        protected int SelectedTimezoneId { get; set; }

        protected override void OnParametersSet()
        {
            if (AttendantModel != null && AttendantModel.timeZone != null)
            {
                SelectedTimezoneId = AttendantModel.timeZone.pbxTimeZoneId;
            }
        }

        protected async Task OnSubmitHandler()
        {
            AttendantModel.timeZone = PbxTimeZones.FirstOrDefault(tz => tz.pbxTimeZoneId == SelectedTimezoneId);
            AttendantModel.ttsForOpenGreeting = TTSForGreeting;
            AttendantModel.ttsForClosedGreeting = TTSForGreeting;

            if (TTSForGreeting)
            {
                AttendantModel.openGreetingSoundFileName = null;
                AttendantModel.closedGreetingSoundFileName = null;
            }
            else
            {
                AttendantModel.openGreetingText = null;
                AttendantModel.closedGreetingText = null;
            }

            await OnSaveAutoAttendant.InvokeAsync(AttendantModel);
        }

        protected async Task OnCancelHandler()
        {
            await OnDiscardAntoAttendant.InvokeAsync();
        }

        private void CheckedGreeting(bool checkValue)
        {
            if (AttendantModel.ttsForOpenGreeting != checkValue)
            {
                StateHasChanged();
                AttendantModel.ttsForOpenGreeting = checkValue;
            }
        }

        private void ShowOpenHoursDlg(string title, OpenHours openHours, int index = 1)
        {
            OpenHoursDlgTitle = title;
            OpenHoursModel = openHours;
            CurOpenHoursId = index;
            openHoursDlg.Show();
        }

        private string OpenHoursString(OpenHours openHours)
        {
            if (openHours != null)
            {
                string startDayStr = openHours.startDay.ToString();
                DateTime startTime;
                DateTime.TryParse(openHours.startTime, out startTime);
                string startTimeStr = startTime.ToString("hh:mm tt");
                string endDayStr = openHours.endDay.ToString();
                DateTime endTime;
                DateTime.TryParse(openHours.endTime, out endTime);
                string endTimeStr = endTime.ToString("hh:mm tt");
                return startDayStr + " - " + endDayStr + " " + startTimeStr + " to " + endTimeStr;
            }
            return null;            
        }

        private string TimeZoneName()
        {
            if (AttendantModel.timeZone != null)
            {
                return AttendantModel.timeZone.standardName;
            }
            return "None";
        }

        protected void SetOpenHours(OpenHours openHours)
        {
            switch (CurOpenHoursId)
            {
                case 1:
                    AttendantModel.openHours1 = openHours;
                    break;
                case 2:
                    AttendantModel.openHours2 = openHours;
                    break;
                case 3:
                    AttendantModel.openHours3 = openHours;
                    break;
                default:
                    break;
            }
            Console.WriteLine("Debug");
        }
    }
}
