using Microsoft.AspNetCore.Components;
using System;
using System.Collections.Generic;
using MudBlazor;
using PbxHub.Common.Shared;
using PbxHub.Common.ToolTip;

namespace PbxHub.Admin.Components.AutoAttendants
{
    public partial class OpenHoursEdit
    {
        [Parameter]
        public OpenHours OpenHoursModel { get; set; }

        [Parameter]
        public List<ToolTip> ToolTips { get; set; }

        private Dictionary<int, bool> DayChecked { get; set; }
        private TimeSpan? startTimeSpan { get; set; }
        private TimeSpan? endTimeSpan { get; set; }
        private DayOfWeek StartDay { get; set; }
        private DayOfWeek EndDay { get; set; }

        private MudForm form { get; set; }
        private bool ValidSuccess { get; set; }

        public bool Validate()
        {
            form.Validate();
            return ValidSuccess;
        }

        public OpenHours OnSubmitHandler()
        {
            return OpenHoursModel;
        }
        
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

        private string GetToolTip(string name)
        {
            if (ToolTips == null)
            {
                return string.Empty;
            }

            var tooltip = ToolTips.Find(x => x.name.ToLower() == name.ToLower());

            if (tooltip == null)
            {
                return string.Empty;
            }
            else
            {
                return tooltip.description;
            }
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

        private void OnCheckChangedHandler(DayOfWeek day)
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

        private void OnStartTimeChangedHandler(TimeSpan? startTime)
        {
            startTimeSpan = startTime;
            OpenHoursModel.startTime = GetDateTimeFromTimespan(startTime.Value);
        }

        private void OnEndTimeChangedHandler(TimeSpan? endTime)
        {
            endTimeSpan = endTime;
            OpenHoursModel.endTime = GetDateTimeFromTimespan(endTime.Value);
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
    }
}
