using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Collections.Generic;
using MudBlazor;
using PbxHub.Common.AutoAttendant;
using PbxHub.Common.Clients;
using PbxHub.Common.Shared;
using PbxHub.Common.ToolTip;

namespace PbxHub.Admin.Components.AutoAttendants
{
    public partial class AutoAttendantEdit
    {
        [Parameter] public AutoAttendant AttendantModel { get; set; }
        [Parameter] public AutoAttendantDefaults AutoAttendantDefaults { get; set; }

        [Parameter] public EventCallback OnSelectPbxTimeZone { get; set; }

        [Parameter] public EventCallback<(OpenHours, int)> OnEditOpenHours { get; set; }

        [Parameter] public EventCallback<AutoAttendant> OnSaveAutoAttendant { get; set; }

        [Parameter] public EventCallback OnDiscardAutoAttendant { get; set; }

        [Parameter] public EventCallback<GreetingType> OnSetGreetingSound { get; set; }

        [Parameter] public EventCallback<MultipartFormDataContent> OnUploadOpenFile { get; set; }

        [Parameter] public EventCallback<MultipartFormDataContent> OnUploadCloseFile { get; set; }

        [Parameter] public EventCallback OnShowDids { get; set; }

        [Parameter] public EventCallback<string> OnPlaySound { get; set; }

        [Parameter] public EventCallback OnPauseSound { get; set; }

        [Parameter] public List<ToolTip> ToolTips { get; set; }
        [Parameter] public Client Client { get; set; } = null!;

        private MudForm form { get; set; }
        private bool ValidSuccess { get; set; }
        private bool OpenSoundPlayStatus { get; set; }
        private bool CloseSoundPlayStatus { get; set; }
        private string OpenSoundIcon = Icons.Material.Outlined.PlayArrow;
        private string CloseSoundIcon = Icons.Material.Outlined.PlayArrow;

        private string _sampleGreetingText =
            "This is a sample. You can choose from options Zero through Nine, additionally you can choose Star or Pound as well";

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
            await OnShowDids.InvokeAsync();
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

        private async Task OnSubmitHandler()
        {
            await form.Validate();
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

        private async Task OnPlayOpenSoundHandler()
        {
            if (AttendantModel.openGreetingSoundFile != null)
            {
                string soundId = AttendantModel.openGreetingSoundFile.soundId;
                OpenSoundPlayStatus = !OpenSoundPlayStatus;

                if (OpenSoundPlayStatus)
                {
                    OpenSoundIcon = Icons.Material.Outlined.Stop;
                    await OnPlaySound.InvokeAsync(soundId);
                }
                else
                {
                    OpenSoundIcon = Icons.Material.Outlined.PlayArrow;
                    await OnPauseSound.InvokeAsync();
                }
            }
        }

        private async Task OnPlayCloseSoundHandler()
        {
            if (AttendantModel.closedGreetingSoundFile != null)
            {
                string soundId = AttendantModel.closedGreetingSoundFile.soundId;
                CloseSoundPlayStatus = !CloseSoundPlayStatus;

                if (CloseSoundPlayStatus)
                {
                    CloseSoundIcon = Icons.Material.Outlined.Stop;
                    await OnPlaySound.InvokeAsync(soundId);
                }
                else
                {
                    CloseSoundIcon = Icons.Material.Outlined.PlayArrow;
                    await OnPauseSound.InvokeAsync();
                }
            }
        }

        private Task OnTtsChanged(bool isChecked)
        {
            AttendantModel.ttsForGreeting = isChecked;
            if (!isChecked)
            {
                if (string.IsNullOrEmpty(AttendantModel.openGreetingSoundFile?.soundId) &&
                    AutoAttendantDefaults.OpenGreetingSound != null)
                {
                    AttendantModel.openGreetingSoundFile = AutoAttendantDefaults.OpenGreetingSound;
                }

                if (string.IsNullOrEmpty(AttendantModel.closedGreetingSoundFile?.soundId) &&
                    AutoAttendantDefaults.ClosedGreetingSound != null)
                {
                    AttendantModel.closedGreetingSoundFile = AutoAttendantDefaults.ClosedGreetingSound;
                }

                //clear tts fields - sound is selected
                AttendantModel.openGreetingText = null;
                AttendantModel.closedGreetingText = null;
            }
            else
            {
                if (string.IsNullOrEmpty(AttendantModel.openGreetingText))
                {
                    AttendantModel.openGreetingText = AutoAttendantDefaults.OpenTtsGreetingText;
                }
                
                if (string.IsNullOrEmpty(AttendantModel.closedGreetingText))
                {
                    AttendantModel.closedGreetingText = AutoAttendantDefaults.ClosedTtsGreetingText;
                }

                // clear sound fields - tts is selected
                AttendantModel.openGreetingSoundFile = null;
                AttendantModel.closedGreetingSoundFile = null;
            }
            
            return Task.CompletedTask;
        }
    }
}