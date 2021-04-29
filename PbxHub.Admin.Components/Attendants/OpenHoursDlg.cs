using Microsoft.AspNetCore.Components;
using PbxHub.Common;
using System;
using System.Globalization;

namespace PbxHub.Admin.Components.Attendants
{
    public partial class OpenHoursDlg
    {
        [Parameter]
        public string Title { get; set; }

        [Parameter]
        public OpenHours OpenHoursModel { get; set; }

        public bool ShowDialog { get; set; }

        public void Show()
        {
            ShowDialog = true;
            StateHasChanged();
        }

        public void Close()
        {
            ShowDialog = false;
            StateHasChanged();
        }

        private void OnClickHandler(string button)
        {
            if (button == "Cancel")
            {
                ShowDialog = false;
            }
        }

        protected string GetOpenTime()
        {
            if (OpenHoursModel != null)
            {
                DateTime startTime = DateTime.ParseExact(OpenHoursModel.startTime, "yyyy-MM-ddTHH:mm:ss", CultureInfo.CurrentCulture);
                return startTime.ToString("HH:mm tt");
            }
            return null;
        }

        protected string GetClosedTime()
        {
            if (OpenHoursModel != null)
            {
                DateTime endTime = DateTime.ParseExact(OpenHoursModel.endTime, "yyyy-MM-ddTHH:mm:ss", CultureInfo.CurrentCulture);
                return endTime.ToString("HH:mm tt");
            }
            return null;
        }

        protected bool GetDayChecked(string dayStr)
        {
            if (OpenHoursModel == null)
            {
                return false;
            }

            if (dayStr == OpenHoursModel.startDay.ToString())
            {
                return true;
            }
            else if (dayStr == OpenHoursModel.endDay.ToString())
            {
                return true;
            }
            return false;
        }
    }
}
