using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using MudBlazor;
using PbxHub.Common;

namespace PbxHub.Admin.Components.CallFlows
{
    public partial class EditStepTimecheckDlg
    {
        [Parameter]
        public string Title { get; set; }

        [Parameter]
        public Step StepModel { get; set; }

        [Parameter]
        public List<Extension> Extensions { get; set; }

        [CascadingParameter]
        public MudDialogInstance MudDialog { get; set; }

        private MudForm form { get; set; }
        private bool ValidSuccess { get; set; }
        private Dictionary<int, bool> DayChecked { get; set; }
        private TimeSpan? startTimeSpan { get; set; }
        private TimeSpan? endTimeSpan { get; set; }

        protected override void OnParametersSet()
        {
            if (StepModel.timeCheckHours == null)
            {
                StepModel.timeCheckHours = new OpenHours();
            }

            startTimeSpan = GetTimeSpan(StepModel.timeCheckHours.startTime);
            endTimeSpan = GetTimeSpan(StepModel.timeCheckHours.endTime);
            InitDayChecked();
            base.OnParametersSet();
        }

        private void OnSubmitHandler()
        {
            form.Validate();
            if (ValidSuccess == false)
            {
                return;
            }

            StepModel.application = CallFlowApplication.TimeCheck;
            StepModel.destination = null;

            if (StepModel.timeCheckHours == null)
            {
                StepModel.timeCheckHours = new OpenHours();
            }

            StepModel.timeCheckHours.startTime = GetDateTimeFromTimespan(startTimeSpan.Value);
            StepModel.timeCheckHours.endTime = GetDateTimeFromTimespan(endTimeSpan.Value);

            MudDialog.Close(DialogResult.Ok<Step>(StepModel));
        }

        private void OnCancelHandler()
        {
            MudDialog.Cancel();
        }

        private void OnClearHandler()
        {
            startTimeSpan = new TimeSpan(0, 0, 0);
            endTimeSpan = new TimeSpan(0, 0, 0);
            InitDayChecked(true);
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

            if (StepModel.applicationName == CallFlowApplication.TimeCheck.ToString() && StepModel.timeCheckHours != null)
            {
                for (int i = StepModel.timeCheckHours.startDay.GetHashCode(); i <= StepModel.timeCheckHours.endDay.GetHashCode(); i++)
                {
                    DayChecked[i] = true;
                }
            }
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
            if (StepModel.timeCheckHours == null)
            {
                StepModel.timeCheckHours = new OpenHours();
            }
            if (day <= StepModel.timeCheckHours.startDay)
            {
                if (DayChecked[day.GetHashCode()] == true)
                {
                    StepModel.timeCheckHours.startDay = day + 1;
                }
                else
                {
                    StepModel.timeCheckHours.startDay = day;
                }
                InitDayChecked();
                return;
            }

            if (day >= StepModel.timeCheckHours.endDay)
            {
                if (DayChecked[day.GetHashCode()] == true)
                {
                    StepModel.timeCheckHours.endDay = day - 1;
                }
                else
                {
                    StepModel.timeCheckHours.endDay = day;
                }
                InitDayChecked();
                return;
            }

            if (day - StepModel.timeCheckHours.startDay <= StepModel.timeCheckHours.endDay - day)
            {
                if (DayChecked[day.GetHashCode()] == true)
                {
                    StepModel.timeCheckHours.startDay = day + 1;
                }
                else
                {
                    StepModel.timeCheckHours.startDay = day;
                }
            }
            else
            {
                if (DayChecked[day.GetHashCode()] == true)
                {
                    StepModel.timeCheckHours.endDay = day - 1;
                }
                else
                {
                    StepModel.timeCheckHours.endDay = day;
                }
            }
            InitDayChecked();
        }
    }
}
