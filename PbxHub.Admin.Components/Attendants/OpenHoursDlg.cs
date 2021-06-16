using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Components;
using MudBlazor;
using PbxHub.Common;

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

        [CascadingParameter]
        public MudDialogInstance MudDialog { get; set; }

        private Dictionary<int, bool> DayChecked { get; set; }
        private TimeSpan? startTimeSpan { get; set; }
        private TimeSpan? endTimeSpan { get; set; }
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

        private void OnSubmitHandler()
        {
            form.Validate();
            if (ValidSuccess)
            {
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
        }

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
            if (day <= OpenHoursModel.startDay)
            {
                if (DayChecked[day.GetHashCode()] == true)
                {
                    OpenHoursModel.startDay = day + 1;
                }
                else
                {
                    OpenHoursModel.startDay = day;
                }
                InitDayChecked();
                return;
            }

            if (day >= OpenHoursModel.endDay)
            {
                if (DayChecked[day.GetHashCode()] == true)
                {
                    OpenHoursModel.endDay = day - 1;
                }
                else
                {
                    OpenHoursModel.endDay = day;
                }
                InitDayChecked();
                return;
            }

            if (day - OpenHoursModel.startDay <= OpenHoursModel.endDay - day )
            {
                if (DayChecked[day.GetHashCode()] == true)
                {
                    OpenHoursModel.startDay = day + 1;
                }
                else
                {
                    OpenHoursModel.startDay = day;
                }
            }
            else
            {
                if (DayChecked[day.GetHashCode()] == true)
                {
                    OpenHoursModel.endDay = day - 1;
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
