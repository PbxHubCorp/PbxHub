using Microsoft.AspNetCore.Components;
using PbxHub.Common;
using System;
using System.Globalization;

namespace PbxHub.Admin.Components.Attendants
{
    public partial class AttendantSetting
    {
        [Parameter]
        public AutoAttendant AttendantModel { get; set; }

        [Parameter]
        public bool TTSForGreeting { get; set; }

        private string OpenHoursDlgTitle { get; set; }
        private OpenHours OpenHoursModel { get; set; }
        private OpenHoursDlg openHoursDlg;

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

        private void ShowOpenHoursDlg(string title, OpenHours openHours)
        {
            OpenHoursDlgTitle = title;
            OpenHoursModel = openHours;
            openHoursDlg.Show();
        }

        private string OpenHoursString(OpenHours openHours)
        {
            if (openHours != null)
            {
                string startDayStr = openHours.startDay.ToString();
                DateTime startTime = DateTime.ParseExact(openHours.startTime, "yyyy-MM-ddTHH:mm:ss", CultureInfo.CurrentCulture);
                string startTimeStr = startTime.ToString("HH:mm tt");
                string endDayStr = openHours.endDay.ToString();
                DateTime endTime = DateTime.ParseExact(openHours.endTime, "yyyy-MM-ddTHH:mm:ss", CultureInfo.CurrentCulture);
                string endTimeStr = endTime.ToString("HH:mm tt");
                return startDayStr + " - " + endDayStr + " " + startTimeStr + " to " + endTimeStr;
            }
            return null;
            
        }
    }
}
