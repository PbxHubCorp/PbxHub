using System;
using System.Collections.Generic;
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

        [Parameter]
        public List<AutoAttendant> AutoAttendants { get; set; } = new List<AutoAttendant>();

        [Parameter]
        public List<CallFlow> CallFlows { get; set; } = new List<CallFlow>();

        [Parameter]
        public List<Queue> Queues { get; set; } = new List<Queue>();

        [CascadingParameter]
        public MudDialogInstance MudDialog { get; set; }

        private MudForm form { get; set; }
        private bool ValidSuccess { get; set; }

        private string ApplicationName { get; set; }
        private string ExtensionName { get; set; }
        private int StepNumber { get; set; }
        private Dictionary<int, bool> DayChecked { get; set; }
        private string TimeCheckExtensionName { get; set; }
        private DayOfWeek StartDay { get; set; }
        private DayOfWeek EndDay { get; set; }
        private TimeSpan? startTimeSpan { get; set; }
        private TimeSpan? endTimeSpan { get; set; }        
        private string DestinationTypeName { get; set; }
        private string DestinationName { get; set; }

        protected override void OnParametersSet()
        {
            ApplicationName = StepModel.applicationName;
            ExtensionName = StepModel.stepExtensionName;
            StepNumber = StepModel.stepNumber;
            TimeCheckExtensionName = StepModel.timeCheckExtensionName;
            if (StepModel.timeCheckHours == null)
            {
                StepModel.timeCheckHours = new OpenHours();
            }
            startTimeSpan = GetTimeSpan(StepModel.timeCheckHours.startTime);
            endTimeSpan = GetTimeSpan(StepModel.timeCheckHours.endTime);
            StartDay = StepModel.timeCheckHours.startDay;
            EndDay = StepModel.timeCheckHours.endDay;
            InitDayChecked();

            DestinationTypeName = StepModel.destinationTypeName;
            DestinationName = StepModel.destinationName;
        }

        private void OnSubmitHandler()
        {
            form.Validate();
            if (ValidSuccess == false)
            {
                return;
            }

            if (ApplicationName == CallFlowApplication.NoOp.ToString())
            {
                StepModel.application = CallFlowApplication.NoOp;
                StepModel.destination = null;
            }

            if (ApplicationName == CallFlowApplication.Destination.ToString())
            {
                StepModel.application = CallFlowApplication.Destination;
                if (StepModel.destination == null)
                {
                    StepModel.destination = new Destination();
                }

                StepModel.destination.type = DestinationTypes.Find(type => type.name == DestinationTypeName);

                if (DestinationTypeName.ToLower() == "user" || DestinationTypeName.ToLower() == "voicemail")
                {
                    User user = VoicemailUsers.Find(x => x.fullName == StepModel.destinationName);
                    StepModel.destination.id = user.userId;
                    StepModel.destination.name = user.fullName;
                }
                if (DestinationTypeName.ToLower() == "autoattendant")
                {
                    AutoAttendant autoAttendant = AutoAttendants.Find(x => x.planName == StepModel.destinationName);
                    StepModel.destination.id = autoAttendant.id;
                    StepModel.destination.name = autoAttendant.planName;
                }
                if (DestinationTypeName.ToLower() == "callflow")
                {
                    CallFlow callFlow = CallFlows.Find(x => x.name == StepModel.destinationName);
                    StepModel.destination.id = callFlow.id;
                    StepModel.destination.name = callFlow.name;
                }
                if (DestinationTypeName.ToLower() == "queue")
                {
                    Queue queue = Queues.Find(x => x.queueName == StepModel.destinationName);
                    StepModel.destination.id = queue.queueId;
                    StepModel.destination.name = queue.queueName;
                }
            }

            if (ApplicationName == CallFlowApplication.TimeCheck.ToString())
            {
                StepModel.application = CallFlowApplication.TimeCheck;
                StepModel.destination = null;

                StepModel.timeCheckExtension = Extensions.Find(x => x.name == TimeCheckExtensionName);

                if (StepModel.timeCheckHours == null)
                {
                    StepModel.timeCheckHours = new OpenHours();
                }
                StepModel.timeCheckHours.startDay = StartDay;
                StepModel.timeCheckHours.endDay = EndDay;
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
                for (int i = StartDay.GetHashCode(); i <= EndDay.GetHashCode(); i++)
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
            InitDayChecked();
        }
    }
}