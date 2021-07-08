using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using MudBlazor;
using PbxHub.Common;

namespace PbxHub.Admin.Components.CallFlows
{
    public partial class EditStepNoOpDlg
    {
        [Parameter]
        public string Title { get; set; }

        [Parameter]
        public Step StepModel { get; set; }

        [Parameter]
        public List<Extension> Extensions { get; set; }

        [Parameter]
        public List<DestinationType> DestinationTypes { get; set; }

        [Parameter]
        public List<User> VoicemailUsers { get; set; }

        [CascadingParameter]
        public MudDialogInstance MudDialog { get; set; }

        private string Destination { get; set; }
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
        }

        private void OnSubmitHandler()
        {
            form.Validate();
            if (ValidSuccess == false)
            {
                return;
            }

            if (StepModel.applicationName == CallFlowApplication.NoOp.ToString())
            {
                StepModel.application = CallFlowApplication.NoOp;
                StepModel.destination = null;
            }

            if (StepModel.applicationName == CallFlowApplication.Destination.ToString())
            {
                StepModel.application = CallFlowApplication.Destination;
                if (StepModel.destination == null)
                {
                    StepModel.destination = new Destination();
                }

                StepModel.destination.type = DestinationTypes.Find(type => type.name == StepModel.destinationTypeName);

                if (StepModel.destinationTypeName.ToLower() == "user" || StepModel.destinationTypeName.ToLower() == "voicemail")
                {
                    User user = VoicemailUsers.Find(x => x.fullName == StepModel.destinationName);
                    StepModel.destination.id = user.userId;
                    StepModel.destination.name = user.fullName;
                }
            }

            if (StepModel.applicationName == CallFlowApplication.TimeCheck.ToString())
            {
                StepModel.application = CallFlowApplication.TimeCheck;
                StepModel.destination = null;

                if (StepModel.timeCheckHours == null)
                {
                    StepModel.timeCheckHours = new OpenHours();
                }

                StepModel.timeCheckHours.startTime = GetDateTimeFromTimespan(startTimeSpan.Value);
                StepModel.timeCheckHours.endTime = GetDateTimeFromTimespan(endTimeSpan.Value);
            }

            MudDialog.Close(DialogResult.Ok<Step>(StepModel));
        }

        private void OnCancelHandler()
        {
            MudDialog.Cancel();
        }

        private string ValidateStepNumber(int stepNumber)
        {
            if (stepNumber < 1)
            {
                return "The step number cannot be zero.";
            }
            return null;
        }

        private string ValidateTimeCheckExtension(string timeCheckExtensioinName)
        {
            if (StepModel.stepExtensionName == timeCheckExtensioinName)
            {
                return "The time check extension can't be same with step extension";
            }
            return null;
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
