using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.IO;
using Microsoft.AspNetCore.Hosting;
using Microsoft.JSInterop;
using MudBlazor;
using PbxHub.Admin.App.Dialogs.AutoAttendants;
using PbxHub.Admin.App.Dialogs.Shared;
using PbxHub.Admin.App.Helpers;
using PbxHub.Admin.App.Services;
using PbxHub.Admin.App.Shared;
using PbxHub.Common.AutoAttendant;
using PbxHub.Common.Clients;
using PbxHub.Common.Shared;
using PbxHub.Common.Sounds;
using PbxHub.Common.ToolTip;

namespace PbxHub.Admin.App.Components.Edit
{
    public partial class AutoAttendantEdit
    {
        [Inject]
        private IWebHostEnvironment WebHostEnvironment { get; set; }

        [Inject]
        private IJSRuntime JsRuntime { get; set; }

        [Inject]
        private ISoundFilesService SoundFilesService { get; set; }

        [Inject]
        private IDialogService DialogService { get; set; }

        [CascadingParameter]
        public MainLayout Layout { get; set; }

        [CascadingParameter]
        public Error Error { get; set; }

        [Parameter]
        public AutoAttendant AttendantModel { get; set; }

        [Parameter]
        public AutoAttendantDefaults AutoAttendantDefaults { get; set; }

        [Parameter]
        public EventCallback<AutoAttendant> OnSaveAutoAttendant { get; set; }

        [Parameter]
        public EventCallback OnDiscardAutoAttendant { get; set; }

        [Parameter] 
        public List<ToolTip> ToolTips { get; set; }

        [Parameter] 
        public Client Client { get; set; } = null!;

        private MudForm Form { get; set; }
        private bool ValidSuccess { get; set; }
        private bool OpenSoundPlayStatus { get; set; }
        private bool CloseSoundPlayStatus { get; set; }
        public bool IsProcessing { get; private set; }
        private string SoundPath { get; set; }

        private string _openSoundIcon = Icons.Material.Outlined.PlayArrow;
        private string _closeSoundIcon = Icons.Material.Outlined.PlayArrow;

        private string GetToolTip(string name)
        {
            if (ToolTips == null) return string.Empty;
            
            var tooltip = ToolTips.Find(x => x.name.ToLower() == name.ToLower());

            return tooltip == null ? string.Empty : tooltip.description;
        }

        private async Task OnSelectTimeZoneHandler()
        {
            var parameters = new DialogParameters { ["CurrentTimeZone"] = AttendantModel.timeZone };
            var dialog = DialogService.Show<SelectPbxTimezoneDlg>(null, parameters);
            var result = await dialog.Result;

            if (result.Cancelled) return;
            
            AttendantModel.timeZone = (PbxTimeZone)result.Data;
            StateHasChanged();
        }

        private async Task OnEditOpenHoursHandler(OpenHours openHours, int index = 1)
        {
            var newOpenHours = openHours == null
                ? new OpenHours()
                : new OpenHours { startDay = openHours.startDay, endDay = openHours.endDay, startTime = openHours.startTime, endTime = openHours.endTime };

            var parameters = new DialogParameters { ["Title"] = $"Open Hours {index}", ["OpenHoursModel"] = newOpenHours };
            var dialog = DialogService.Show<EditOpenHoursDlg>(null, parameters);
            var result = await dialog.Result;

            if (result.Cancelled)
            {
                return;
            }

            openHours = (OpenHours)result.Data;
            if (openHours == null)
            {
                return;
            }

            switch (index)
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
            }

            StateHasChanged();
            // await OnEditOpenHours.InvokeAsync((openHours, index));
        }

        private async Task OnShowDidListHandler()
        {
            await Task.CompletedTask;
            var parameters = new DialogParameters { ["Dids"] = AttendantModel.didList ?? new List<Did>() };
            DialogService.Show<ShowDidsDlg>(null, parameters);
        }

        private async Task OnSetGreetingSoundHandler(GreetingType type)
        {
            var curSound = type == GreetingType.OpenGreeting ? AttendantModel.openGreetingSoundFile : AttendantModel.closedGreetingSoundFile;
            var parameters = new DialogParameters { ["ClientId"] = Client.clientId, ["CurrentSound"] = curSound?.soundId };
            var dialog = DialogService.Show<SelectSoundFileDlg>(null, parameters);
            var result = await dialog.Result;
            if (result.Cancelled)
            {
                return;
            }

            if (type == GreetingType.OpenGreeting)
            {
                AttendantModel.ttsForOpenGreeting = false;
                AttendantModel.openGreetingSoundFile = (GreetingSound)result.Data;
            }
            else
            {
                AttendantModel.ttsForClosedGreeting = false;
                AttendantModel.closedGreetingSoundFile = (GreetingSound)result.Data;
            }
        }

        private async Task OnUploadOpenFileHandler(InputFileChangeEventArgs e)
        {
            long maxFileSize = 1024 * 1024 * 15;
            var file = e.File;
            var fileContent = new StreamContent(file.OpenReadStream(maxFileSize));

            var array = await fileContent.ReadAsByteArrayAsync();

            var soundData = new SoundData
            {
                data = array,
                length = array.Length
            };

            IsProcessing = true;
            try
            {
                var response = await SoundFilesService.UploadSoundFileAsync(Client.clientId, soundData);
                if (response.Succeeded)
                {
                    var openFile = response.Data;
                    AttendantModel.ttsForGreeting = false;
                    AttendantModel.openGreetingSoundFile = new GreetingSound { soundId = openFile.soundId, soundFile = openFile.soundFile };
                    StateHasChanged();
                }

                await Layout.AddNotification(response.Succeeded ? response.Message : response.Error, response.Succeeded ? NotificationType.Success : NotificationType.Error);
            }
            catch (Exception ex)
            {
                await Layout.AddNotification("The error has occurred in the server.", NotificationType.Error);
                Error.ProcessError(ex);
            }

            IsProcessing = false;

            //await OnUploadOpenFile.InvokeAsync(soundData);
        }

        private async Task OnUploadCloseFileHandler(InputFileChangeEventArgs e)
        {
            long maxFileSize = 1024 * 1024 * 15;
            using var content = new MultipartFormDataContent();

            var file = e.File;
            var fileContent = new StreamContent(file.OpenReadStream(maxFileSize));

            var array = await fileContent.ReadAsByteArrayAsync();

            var soundData = new SoundData
            {
                data = array,
                length = array.Length
            };

            IsProcessing = true;
            try
            {
                var response = await SoundFilesService.UploadSoundFileAsync(Client.clientId, soundData);
                if (response.Succeeded)
                {
                    var closeFile = response.Data;
                    AttendantModel.ttsForGreeting = false;
                    AttendantModel.closedGreetingSoundFile = new GreetingSound { soundId = closeFile.soundId, soundFile = closeFile.soundFile };
                    StateHasChanged();
                }

                await Layout.AddNotification(response.Succeeded ? response.Message : response.Error, response.Succeeded ? NotificationType.Success : NotificationType.Error);
            }
            catch (Exception ex)
            {
                await Layout.AddNotification("The error has occurred in the server.", NotificationType.Error);
                Error.ProcessError(ex);
            }

            IsProcessing = false;

            // await OnUploadCloseFile.InvokeAsync(soundData);
        }

        private async Task OnSubmitHandler()
        {
            await Form.Validate();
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
            if (AttendantModel.openGreetingSoundFile == null) return;

            IsProcessing = true;
            try
            {
                if (OpenSoundPlayStatus)
                {
                    await JsRuntime.InvokeAsync<string>("StopSound", "sound");
                    IsProcessing = false;
                    return;
                }

                if (CloseSoundPlayStatus)
                {
                    await JsRuntime.InvokeAsync<string>("StopSound", "sound");
                }

                var soundId = AttendantModel.openGreetingSoundFile.soundId;
                OpenSoundPlayStatus = !OpenSoundPlayStatus;

                if (OpenSoundPlayStatus)
                {
                    _openSoundIcon = Icons.Material.Outlined.Stop;
                }
                else
                {
                    _openSoundIcon = Icons.Material.Outlined.PlayArrow;
                    await JsRuntime.InvokeAsync<string>("StopSound", "sound");
                }

                var folderName = Path.Combine("assets", "sound");
                var pathToSave = Path.Combine(WebHostEnvironment.WebRootPath, folderName);
                if (Directory.Exists(pathToSave) == false)
                {
                    Directory.CreateDirectory(pathToSave);
                }

                var fileName = soundId + ".wav";
                var inputPath = Path.Combine(pathToSave, fileName);
                if (File.Exists(inputPath) == false)
                {
                    var response = await SoundFilesService.GetSoundDataAsync(soundId);
                    if (!response.Succeeded)
                    {
                        await Layout.AddNotification(response.Error, NotificationType.Error);
                    }
                    else
                    {
                        var soundData = response.Data;
                        using (var stream = new FileStream(inputPath, FileMode.Create))
                        {
                            stream.Write(soundData.data);
                            stream.Close();
                        }
                    }
                }

                SoundPath = "\\assets\\sound\\" + fileName;
                StateHasChanged();
                var dotNetReference = DotNetObjectReference.Create(this);
                await JsRuntime.InvokeVoidAsync("PlaySoundWithCallBack", "sound", dotNetReference, fileName, "PlaySoundCallBack");
            }
            catch (Exception ex)
            {
                await Layout.AddNotification($"The error has occurred in the server. {ex}", NotificationType.Error);
                Error.ProcessError(ex);
            }

            IsProcessing = false;
        }

        [JSInvokable]
        public async Task PlaySoundCallBack(string fileName)
        {
            while (await JsRuntime.InvokeAsync<bool>("IsPlaying", "sound"))
            {
                await Task.Delay(10);
            }

            if (OpenSoundPlayStatus)
            {
                OpenSoundPlayStatus = !OpenSoundPlayStatus;
                _openSoundIcon = Icons.Material.Outlined.PlayArrow;
            }

            if (CloseSoundPlayStatus)
            {
                OpenSoundPlayStatus = !OpenSoundPlayStatus;
                _closeSoundIcon = Icons.Material.Outlined.PlayArrow;
            }

            var folderName = Path.Combine("assets", "sound");
            var pathToSave = Path.Combine(WebHostEnvironment.WebRootPath, folderName);
            var inputPath = Path.Combine(pathToSave, fileName);
            if (File.Exists(inputPath))
            {
                File.Delete(inputPath);
            }
            SoundPath = default;
            StateHasChanged();
        }

        private async Task OnPlayCloseSoundHandler()
        {
            if (AttendantModel.closedGreetingSoundFile == null) return;

            IsProcessing = true;
            try
            {
                if (CloseSoundPlayStatus)
                {
                    await JsRuntime.InvokeAsync<string>("StopSound", "sound");
                    IsProcessing = false;
                    return;
                }

                if (OpenSoundPlayStatus)
                {
                    await JsRuntime.InvokeAsync<string>("StopSound", "sound");
                }

                var soundId = AttendantModel.closedGreetingSoundFile.soundId;
                CloseSoundPlayStatus = !CloseSoundPlayStatus;

                if (CloseSoundPlayStatus)
                {
                    _closeSoundIcon = Icons.Material.Outlined.Stop;
                }
                else
                {
                    _closeSoundIcon = Icons.Material.Outlined.PlayArrow;
                    await JsRuntime.InvokeAsync<string>("StopSound", "sound");
                }

                var folderName = Path.Combine("assets", "sound");
                var pathToSave = Path.Combine(WebHostEnvironment.WebRootPath, folderName);
                if (Directory.Exists(pathToSave) == false)
                {
                    Directory.CreateDirectory(pathToSave);
                }

                var fileName = soundId + ".wav";
                var inputPath = Path.Combine(pathToSave, fileName);
                if (File.Exists(inputPath) == false)
                {
                    var response = await SoundFilesService.GetSoundDataAsync(soundId);
                    if (!response.Succeeded)
                    {
                        await Layout.AddNotification(response.Error, NotificationType.Error);
                    }
                    else
                    {
                        var soundData = response.Data;
                        using (var stream = new FileStream(inputPath, FileMode.Create))
                        {
                            stream.Write(soundData.data);
                            stream.Close();
                        }
                    }
                }

                SoundPath = "\\assets\\sound\\" + fileName;
                await JsRuntime.InvokeAsync<string>("PlaySound", "sound");
            }
            catch (Exception ex)
            {
                await Layout.AddNotification("The error has occurred in the server.", NotificationType.Error);
                Error.ProcessError(ex);
            }

            IsProcessing = false;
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