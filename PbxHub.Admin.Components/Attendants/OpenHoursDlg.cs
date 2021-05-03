using Microsoft.AspNetCore.Components;
using PbxHub.Common;
using System;
using System.Collections.Generic;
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

        protected Dictionary<int, bool> DayChecked { get; set; }

        public bool ShowDialog { get; set; }

        protected string startTimeValue { get; set; }
        protected string endTimeValue { get; set; }

        protected override void OnInitialized()
        {            
            base.OnInitialized();
        }

        protected override void OnParametersSet()
        {
            if (OpenHoursModel == null)
            {
                OpenHoursModel = new OpenHours();
            }

            startTimeValue = GetTimeString(OpenHoursModel.startTime);
            endTimeValue = GetTimeString(OpenHoursModel.endTime);

            InitDayChecked();
        }

        private void InitDayChecked(bool bClear = false)
        {
            DayChecked = new Dictionary<int, bool>();

            DayChecked[DayOfWeek.Sunday.GetHashCode()] = false;
            DayChecked[DayOfWeek.Monday.GetHashCode()] = false;
            DayChecked[DayOfWeek.Tuesday.GetHashCode()] = false;
            DayChecked[DayOfWeek.Wednesday.GetHashCode()] = false;
            DayChecked[DayOfWeek.Thursday.GetHashCode()] = false;
            DayChecked[DayOfWeek.Friday.GetHashCode()] = false;
            DayChecked[DayOfWeek.Saturday.GetHashCode()] = false;

            if (bClear)
            {
                return;
            }

            for (int i = OpenHoursModel.startDay.GetHashCode(); i <= OpenHoursModel.endDay.GetHashCode(); i++)
            {
                DayChecked[i] = true;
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
            if (button == "Clear")
            {
                startTimeValue = null;
                endTimeValue = null;
                InitDayChecked(true);
            }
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

        protected string GetTimeString(string time)
        {
            try
            {
                DateTime timeValue;
                DateTime.TryParse(time, out timeValue);
                return timeValue.ToString("hh:mm tt");
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        protected void OnCheckChanged(DayOfWeek day)
        {
            if (day < OpenHoursModel.startDay)
            {
                OpenHoursModel.startDay = day;
            }
            if (day > OpenHoursModel.endDay)
            {
                OpenHoursModel.endDay = day;
            }
            else
            {
                if (day - OpenHoursModel.startDay <= OpenHoursModel.endDay - day )
                {
                    OpenHoursModel.startDay = day;
                }
                else
                {
                    OpenHoursModel.endDay = day;
                }
            }
            InitDayChecked();
        }
    }
}
