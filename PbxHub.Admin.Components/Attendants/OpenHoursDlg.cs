using Microsoft.AspNetCore.Components;
using PbxHub.Common;
using System;
using System.Threading.Tasks;

namespace PbxHub.Admin.Components.Attendants
{
    public partial class OpenHoursDlg
    {
        [Parameter]
        public string Title { get; set; }

        [Parameter]
        public OpenHours OpenHoursModel { get; set; }

        [Parameter]
        public EventCallback<OpenHours> SubmitChanged { get; set; }

        public bool ShowDialog { get; set; }

        protected string startTimeValue { get; set; }
        protected string endTimeValue { get; set; }

        protected override void OnParametersSet()
        {
            if (OpenHoursModel == null)
            {
                OpenHoursModel = new OpenHours();
            }
        }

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

        private async Task OnSubmitChanged()
        {
            OpenHoursModel.startTime = GetDateTimeFromString(startTimeValue);
            OpenHoursModel.endTime = GetDateTimeFromString(endTimeValue);
            await SubmitChanged.InvokeAsync(OpenHoursModel);
            ShowDialog = false;
        }

        private void OnClickHandler(string button)
        {
            if (button == "Cancel")
            {
                ShowDialog = false;
            }
        }

        protected string GetDateTimeFromString(string value)
        {
            DateTime curDate = DateTime.Now;
            DateTime endTime;
            try
            {
                DateTime.TryParse(value, out endTime);
                return curDate.ToString("yyyy-MM-dd") + "T" + endTime.ToString("HH:mm");
            }
            catch (Exception ex)
            {
                return curDate.ToString("yyyy-MM-ddTHH:mm");
            }
        }

        protected string GetOpenTime()
        {
            if (OpenHoursModel != null)
            {
                try
                {
                    DateTime startTime;
                    DateTime.TryParse(OpenHoursModel.startTime, out startTime);
                    return startTime.ToString("hh:mm tt");
                }
                catch (Exception ex)
                {

                }                
            }
            return null;
        }

        protected void SetOpenTime(string value)
        {
            startTimeValue = value;
        }

        protected string GetClosedTime()
        {
            if (OpenHoursModel != null)
            {
                try
                {
                    DateTime endTime;
                    DateTime.TryParse(OpenHoursModel.endTime, out endTime);
                    return endTime.ToString("hh:mm tt");
                }
                catch (Exception ex)
                {

                }
            }
            return null;
        }

        protected void SetClosedTime(string value)
        {
            endTimeValue = value;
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
