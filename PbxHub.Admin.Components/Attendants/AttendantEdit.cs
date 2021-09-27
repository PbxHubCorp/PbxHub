using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using MudBlazor;
using PbxHub.Admin.Components.PopUpBoxes;
using PbxHub.Common;

namespace PbxHub.Admin.Components.Attendants
{
    public partial class AttendantEdit
    {
        [Parameter]
        public AutoAttendant AttendantModel { get; set; }

        [Parameter]
        public EventCallback OnSelectPbxTimeZone { get; set; }

        [Parameter]
        public EventCallback<(OpenHours, int)> OnEditOpenHours { get; set; }

        [Parameter]
        public EventCallback<DigitRoute> OnEditRouting { get; set; }

        [Parameter]
        public EventCallback<AutoAttendant> OnSaveAutoAttendant { get; set; }

        [Parameter]
        public EventCallback OnDiscardAutoAttendant { get; set; }

        [Parameter]
        public EventCallback<GreetingType> OnSetGreetingSound { get; set; }

        [Parameter]
        public EventCallback<MultipartFormDataContent> OnUploadOpenFile { get; set; }

        [Parameter]
        public EventCallback<MultipartFormDataContent> OnUploadCloseFile { get; set; }

        [Inject]
        public IDialogService DialogService { get; set; }

        private MudForm form { get; set; }
        private bool ValidSuccess { get; set; }

        private async Task OnSelectTimeZoneHandler()
        {
            await OnSelectPbxTimeZone.InvokeAsync();
        }

        private async Task OnEditOpenHoursHandler(OpenHours openHours, int index = 1)
        {
            await OnEditOpenHours.InvokeAsync((openHours, index));
        }

        private async Task OnShowDidListHandler()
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

        private async Task OnSetGreetingSoundHandler(GreetingType type)
        {
            await OnSetGreetingSound.InvokeAsync(type);
        }

        private async Task OnUploadOpenFileHandler(InputFileChangeEventArgs e)
        {
            long maxFileSize = 1024 * 1024 * 15;
            using var content = new MultipartFormDataContent();

            var file = e.File;
            var fileContent = new StreamContent(file.OpenReadStream(maxFileSize));

            content.Add(
                content: fileContent,
                name: "file",
                fileName: file.Name);

            await OnUploadOpenFile.InvokeAsync(content);
        }

        private async Task OnUploadCloseFileHandler(InputFileChangeEventArgs e)
        {
            long maxFileSize = 1024 * 1024 * 15;
            using var content = new MultipartFormDataContent();

            var file = e.File;
            var fileContent = new StreamContent(file.OpenReadStream(maxFileSize));

            content.Add(
                content: fileContent,
                name: "file",
                fileName: file.Name);

            await OnUploadCloseFile.InvokeAsync(content);
        }

        private async Task OnEditRoutingHandler(DigitRoute routing)
        {
            await OnEditRouting.InvokeAsync(routing);
        }

        private async Task OnSubmitHandler()
        {
            form.Validate();
            if (ValidSuccess)
            {
                AttendantModel.ttsForOpenGreeting = AttendantModel.ttsForGreeting;
                AttendantModel.ttsForClosedGreeting = AttendantModel.ttsForGreeting;

                await OnSaveAutoAttendant.InvokeAsync(AttendantModel);
            }
        }

        private async Task OnDiscardHandler()
        {
            await OnDiscardAutoAttendant.InvokeAsync();
        }

        private string ValidatePlanNameLength(string planName)
        {
            if (planName.Length > 50)
                return "Plan name must be smaller than length 50";
            return null;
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
    }
}