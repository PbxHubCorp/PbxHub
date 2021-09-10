using Microsoft.AspNetCore.Components;
using System;
using System.Collections.Generic;
using MudBlazor;
using PbxHub.Common;

namespace PbxHub.Admin.Components.Attendants
{
    public partial class OpenHoursEdit
    {
        [Parameter]
        public OpenHours OpenHoursModel { get; set; }

        [Parameter]
        public EventCallback<OpenHours> SubmitChanged { get; set; }

        private Dictionary<int, bool> DayChecked { get; set; }
        private TimeSpan? startTimeSpan { get; set; }
        private TimeSpan? endTimeSpan { get; set; }
        private DayOfWeek StartDay { get; set; }
        private DayOfWeek EndDay { get; set; }
        private MudForm form { get; set; }
        private bool ValidSuccess { get; set; }

        protected override void OnParametersSet()
        {
            if (OpenHoursModel == null)
            {
                OpenHoursModel = new OpenHours();
            }
            startTimeSpan = GetTimeSpan(OpenHoursModel.startTime);
            endTimeSpan = GetTimeSpan(OpenHoursModel.endTime);
            StartDay = OpenHoursModel.startDay;
            EndDay = OpenHoursModel.endDay;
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

            for (int i = StartDay.GetHashCode(); i <= EndDay.GetHashCode(); i++)
            {
                DayChecked[i] = true;
            }
        }

        /*private void OnSubmitHandler()
        {
            form.Validate();
            if (ValidSuccess)
            {
                OpenHoursModel.startDay = StartDay;
                OpenHoursModel.endDay = EndDay;
                OpenHoursModel.startTime = GetDateTimeFromTimespan(startTimeSpan.Value);
                OpenHoursModel.endTime = GetDateTimeFromTimespan(endTimeSpan.Value);
                MudDialog.Close(DialogResult.Ok<OpenHours>(OpenHoursModel));
            }
        }

        private void OnClearHandler()
        {
            startTimeSpan = new TimeSpan(0, 0, 0);
            endTimeSpan = new TimeSpan(0, 0, 0);
            InitDayChecked(true);
        }

        private void OnCancelHandler()
        {
            MudDialog.Cancel();
        }*/

        private string GetDateTimeFromTimespan(TimeSpan value)
        {
            DateTime curDate = DateTime.Today + value;
            return curDate.ToString("yyyy-MM-ddTHH:mm");
        }

        private TimeSpan GetTimeSpan(string time)
        {
            DateTime timeValue;
            DateTime.TryParse(time, out timeValue);
            return timeValue.TimeOfDay;
        }

        private void OnCheckChanged(DayOfWeek day)
        {
            if (day <= StartDay)
            {
                if (DayChecked[day.GetHashCode()] == true)
                {
                    StartDay = day + 1;
                }
                else
                {
                    StartDay = day;
                }
                InitDayChecked();
                OpenHoursModel.startDay = StartDay;
                return;
            }

            if (day >= EndDay)
            {
                if (DayChecked[day.GetHashCode()] == true)
                {
                    EndDay = day - 1;
                }
                else
                {
                    EndDay = day;
                }
                InitDayChecked();
                OpenHoursModel.endDay = EndDay;
                return;
            }

            if (day - StartDay <= EndDay - day)
            {
                if (DayChecked[day.GetHashCode()] == true)
                {
                    StartDay = day + 1;
                }
                else
                {
                    StartDay = day;
                }
            }
            else
            {
                if (DayChecked[day.GetHashCode()] == true)
                {
                    EndDay = day - 1;
                }
                else
                {
                    EndDay = day;
                }
            }
            OpenHoursModel.startDay = StartDay;
            OpenHoursModel.endDay = EndDay;
            InitDayChecked();
        }
    }
}
