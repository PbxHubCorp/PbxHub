using Microsoft.AspNetCore.Components;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MudBlazor;
using PbxHub.Common.CallFlows;
using PbxHub.Common.Shared;
using PbxHub.Common.ToolTip;

namespace PbxHub.Admin.Components.CallFlows
{
    public partial class EditStep
    {
        [Parameter]
        public Step StepModel { get; set; }

        [Parameter]
        public List<Step> Steps { get; set; } = new List<Step>();

        [Parameter]
        public List<Extension> Extensions { get; set; } = new List<Extension>();

        [Parameter]
        public List<DestinationType> DestinationTypes { get; set; } = new List<DestinationType>();

        [Parameter]
        public bool IsEdit { get; set; }

        [Parameter]
        public EventCallback<string> OnSelectDestination { get; set; }

        [Parameter]
        public EventCallback<Step> OnSaveStep { get; set; }

        [Parameter]
        public EventCallback OnDiscardStep { get; set; }

        [Parameter]
        public List<ToolTip> ToolTips { get; set; } = new List<ToolTip>();

        private MudForm form { get; set; }
        private bool ValidSuccess { get; set; }

        private Dictionary<int, bool> DayChecked { get; set; }
        private DayOfWeek StartDay { get; set; }
        private DayOfWeek EndDay { get; set; }
        private TimeSpan? startTimeSpan { get; set; }
        private TimeSpan? endTimeSpan { get; set; }
        private int StepCount { get; set; }

        protected override void OnParametersSet()
        {
            if (StepModel != null)
            {
                var steps = Steps.FindAll(x => x.stepExtensionName == StepModel.stepExtensionName);
                StepCount = IsEdit == true ? steps.Count : steps.Count + 1;

                if (IsEdit == false)
                {
                    StepModel.stepNumber = StepCount;
                }

                if (StepModel.timeCheckHours == null)
                {
                    StepModel.timeCheckHours = new OpenHours();
                }
                startTimeSpan = GetTimeSpan(StepModel.timeCheckHours.startTime);
                endTimeSpan = GetTimeSpan(StepModel.timeCheckHours.endTime);
                StartDay = StepModel.timeCheckHours.startDay;
                EndDay = StepModel.timeCheckHours.endDay;
                InitDayChecked();
            }
        }

        public bool Validate()
        {
            form.Validate();
            return ValidSuccess;
        }

        private async Task OnSelectDestinationHandler(string destinationTypeName)
        {
            await OnSelectDestination.InvokeAsync(destinationTypeName);
        }

        private async Task OnSaveHandler()
        {
            await form.Validate();

            if (!ValidSuccess)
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
            }

            if (StepModel.applicationName == CallFlowApplication.TimeCheck.ToString())
            {
                StepModel.application = CallFlowApplication.TimeCheck;
                StepModel.destination = null;

                StepModel.timeCheckExtension = Extensions.Find(x => x.name == StepModel.timeCheckExtensionName);

                if (StepModel.timeCheckHours == null)
                {
                    StepModel.timeCheckHours = new OpenHours();
                }
                StepModel.timeCheckHours.startDay = StartDay;
                StepModel.timeCheckHours.endDay = EndDay;
                StepModel.timeCheckHours.startTime = GetDateTimeFromTimespan(startTimeSpan.Value);
                StepModel.timeCheckHours.endTime = GetDateTimeFromTimespan(endTimeSpan.Value);
            }

            await OnSaveStep.InvokeAsync(StepModel);
        }

        private async Task OnDiscardHandler()
        {
            await OnDiscardStep.InvokeAsync();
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

        private void OnExtensionChangedHandler(string value)
        {
            StepModel.stepExtensionName = value;
            var steps = Steps.FindAll(x => x.stepExtensionName == StepModel.stepExtensionName);
            StepCount = IsEdit == true ? steps.Count : steps.Count + 1;
            if (IsEdit == false)
            {
                StepModel.stepNumber = StepCount;
            }
        }

        private string ValidateStepNumber(int stepNumber)
        {
            if (stepNumber < 1)
            {
                return "The step number cannot be zero.";
            }
            if (stepNumber > StepCount)
            {
                return $"The step number cannot be exceeded {StepCount}";
            }
            return null;
        }

        private string ValidateTimeCheckExtension(string timeCheckExtensioinName)
        {
            if (string.IsNullOrEmpty(timeCheckExtensioinName))
            {
                return "The time check extension must be set.";
            }
            if (StepModel.stepExtensionName == timeCheckExtensioinName)
            {
                return "The time check extension can't be same with step extension";
            }
            return null;
        }

        private void OnStartTimeChangedHandler(TimeSpan? startTime)
        {
            startTimeSpan = startTime;
            StepModel.timeCheckHours.startTime = GetDateTimeFromTimespan(startTime.Value);
        }

        private void OnEndTimeChangedHandler(TimeSpan? endTime)
        {
            endTimeSpan = endTime;
            StepModel.timeCheckHours.endTime = GetDateTimeFromTimespan(endTime.Value);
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

            if (StepModel.applicationName == CallFlowApplication.TimeCheck.ToString())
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
                StepModel.timeCheckHours.startDay = StartDay;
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
                StepModel.timeCheckHours.endDay = EndDay;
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
                StepModel.timeCheckHours.startDay = StartDay;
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
                StepModel.timeCheckHours.endDay = EndDay;
            }
            InitDayChecked();
        }
    }
}
