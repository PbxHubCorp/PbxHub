using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using MudBlazor;
using PbxHub.Admin.Components.PopUpBoxes;
using PbxHub.Common;
using Tewr.Blazor.FileReader;

namespace PbxHub.Admin.Components.Attendants
{
    public partial class AttendantEdit
    {
        [Parameter]
        public AutoAttendant AttendantModel { get; set; }

        [Parameter]
        public List<DestinationType> DestinationTypes { get; set; }

        [Parameter]
        public List<PbxTimeZone> PbxTimeZones { get; set; }

        [Parameter]
        public List<User> Users { get; set; }

        [Parameter]
        public List<AutoAttendant> AutoAttendants { get; set; }

        [Parameter]
        public List<CallFlow> CallFlows { get; set; }

        [Parameter]
        public EventCallback<AutoAttendant> OnSaveAutoAttendant { get; set; }

        [Parameter]
        public EventCallback OnDiscardAutoAttendant { get; set; }

        [Parameter]
        public EventCallback<MultipartContent> OnUploadOpenFile { get; set; }

        [Parameter]
        public EventCallback<MultipartContent> OnUploadCloseFile { get; set; }

        [Inject]
        public IDialogService DialogService { get; set; }

        [Inject]
        public IFileReaderService FileReaderService { get; set; }

        private MudForm form { get; set; }
        private bool ValidSuccess { get; set; }
        private ElementReference _inputOpenFile;
        private ElementReference _inputCloseFile;

        private async Task OnSubmitHandler()
        {
            form.Validate();
            if (ValidSuccess)
            {
                AttendantModel.timeZone = PbxTimeZones.FirstOrDefault(tz => tz.standardName == AttendantModel.timeZoneName);
                AttendantModel.ttsForOpenGreeting = AttendantModel.ttsForGreeting;
                AttendantModel.ttsForClosedGreeting = AttendantModel.ttsForGreeting;

                if (AttendantModel.ttsForGreeting)
                {
                    AttendantModel.openGreetingSoundFileName = null;
                    AttendantModel.closedGreetingSoundFileName = null;
                }
                else
                {
                    AttendantModel.openGreetingText = null;
                    AttendantModel.closedGreetingText = null;
                }

                await OnSaveAutoAttendant.InvokeAsync(AttendantModel);
            }
        }

        private async Task OnDiscardHandler()
        {
            await OnDiscardAutoAttendant.InvokeAsync();
        }

        private async Task ShowOpenHoursDlg(string title, OpenHours openHours, int index = 1)
        {
            var parameters = new DialogParameters { ["Title"] = title, ["OpenHoursModel"] = openHours };
            var dialog = DialogService.Show<OpenHoursDlg>(null, parameters);
            var result = await dialog.Result;
            if (!result.Cancelled)
            {
                OpenHours openHoursModel = (OpenHours)result.Data;
                SetOpenHours(openHoursModel, index);
            }
        }

        private string OpenHoursString(OpenHours openHours)
        {
            if (openHours != null)
            {
                string startDayStr = openHours.startDay.ToString();
                DateTime startTime;
                DateTime.TryParse(openHours.startTime, out startTime);
                string startTimeStr = startTime.ToString("hh:mm tt");
                string endDayStr = openHours.endDay.ToString();
                DateTime endTime;
                DateTime.TryParse(openHours.endTime, out endTime);
                string endTimeStr = endTime.ToString("hh:mm tt");
                return startDayStr + " - " + endDayStr + " " + startTimeStr + " to " + endTimeStr;
            }
            return null;
        }

        private void SetOpenHours(OpenHours openHours, int curOpenHoursId)
        {
            switch (curOpenHoursId)
            {
                case 1:
                    AttendantModel.openHours1 = openHours;
                    break;
                case 2:
                    AttendantModel.openHours2 = openHours;
                    break;
                case 3:
                    AttendantModel.openHours3 = openHours;
                    break;
                default:
                    break;
            }
        }

        private async Task ShowDidListDlg()
        {
            var parameters = new DialogParameters { ["Dids"] = AttendantModel.didList };
            var dialog = DialogService.Show<DidListsDlg>(null, parameters);
            var result = await dialog.Result;
            if (!result.Cancelled && AttendantModel != null)
            {
                HashSet<Did> data = (HashSet<Did>)result.Data;
                AttendantModel.didList = data.ToList();
            }
        }

        private string PlanNameLength(string planName)
        {
            if (planName.Length > 50)
                return "Plan name must be smaller than length 50";
            return null;
        }

        private async Task ShowRoutingDlg(DigitRoute routing)
        {
            var parameters = new DialogParameters {
                ["RoutingModel"] = routing,
                ["DestinationTypes"] = DestinationTypes,
                ["Users"] = Users,
                ["AutoAttendants"] = AutoAttendants,
                ["CallFlows"] = CallFlows
            };
            var dialog = DialogService.Show<RoutingEditDlg>(null, parameters);
            var result = await dialog.Result;
            if (!result.Cancelled)
            {
                routing = (DigitRoute)result.Data;
                int index = AttendantModel.routing.FindIndex(dr => dr.digit == routing.digit);
                AttendantModel.routing[index] = routing;
            }
        }

        private async Task UploadOpenFile()
        {
            foreach(var file in await FileReaderService.CreateReference(_inputOpenFile).EnumerateFilesAsync())
            {
                if (file != null)
                {
                    var fileInfo = await file.ReadFileInfoAsync();
                    using(var ms = await file.CreateMemoryStreamAsync())
                    {
                        var content = new MultipartFormDataContent();
                        content.Headers.ContentDisposition = new ContentDispositionHeaderValue("form-data");
                        content.Add(new StreamContent(ms, Convert.ToInt32(ms.Length)), "Sound", fileInfo.Name);
                        await OnUploadOpenFile.InvokeAsync(content);
                    }
                }
            }
        }

        private async Task UploadCloseFile()
        {
            foreach (var file in await FileReaderService.CreateReference(_inputCloseFile).EnumerateFilesAsync())
            {
                if (file != null)
                {
                    var fileInfo = await file.ReadFileInfoAsync();
                    using (var ms = await file.CreateMemoryStreamAsync(4 * 1024))
                    {
                        var content = new MultipartFormDataContent();
                        content.Headers.ContentDisposition = new ContentDispositionHeaderValue("form-data");
                        content.Add(new StreamContent(ms, Convert.ToInt32(ms.Length)), "Sound", fileInfo.Name);
                        await OnUploadCloseFile.InvokeAsync(content);
                    }
                }
            }
        }
    }
}