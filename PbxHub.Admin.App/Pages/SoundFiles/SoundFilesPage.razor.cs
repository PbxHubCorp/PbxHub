using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Hosting;
using Microsoft.JSInterop;
using PbxHub.Admin.App.Helpers;
using PbxHub.Admin.App.MessageBoxes;
using PbxHub.Admin.App.Services;
using PbxHub.Admin.App.Shared;
using PbxHub.Common.Sounds;
using PbxHub.Common.ToolTip;
using PbxHub.Shared;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using MudBlazor;

namespace PbxHub.Admin.App.Pages.SoundFiles
{
    public partial class SoundFilesPage
    {
        [Inject]
        private IWebHostEnvironment WebHostEnvironment { get; set; }

        [Inject]
        private IJSRuntime JSRuntime { get; set; }

        [Inject]
        private IClientsService ClientsService { get; set; }

        [Inject]
        private ISoundFilesService SoundFilesService { get; set; }

        [Inject]
        private IToolTipService ToolTipService { get; set; }

        [Inject]
        private NavigationManager Nav { get; set; }

        [CascadingParameter]
        public MainLayout Layout { get; set; }

        [CascadingParameter]
        public Error Error { get; set; }

        [Parameter]
        public int ClientId { get; set; }

        private List<SoundFile> SoundFiles { get; set; } = new List<SoundFile>();
        private int TotalItems { get; set; }

        private bool IsProcessing { get; set; }

        private string SoundPath { get; set; }

        private DeleteMessageBox MBox { get; set; }

        private string MessageText { get; set; }

        private List<ToolTip> ToolTips { get; set; }
        private MudTable<SoundFile> table;
        private string SearchText = null;
        private string FolderName => Path.Combine("assets", "sound");
        private string PathToSave => Path.Combine(WebHostEnvironment.WebRootPath, FolderName);

        protected override void OnParametersSet()
        {
            ToolTips = (ToolTipService.GetToolTipsByCategory("SoundFiles")).ToList();
            base.OnParametersSet();
        }
        
        private async Task<TableData<SoundFile>> ReloadTable(TableState state)
        {
            IsProcessing = true;
            try
            {
                var param = new ListParameters
                {
                    PageNumber = state.Page + 1,
                    PageSize = state.PageSize,
                    SearchText = SearchText
                };

                var response = await ClientsService.GetSoundFilesAsync(ClientId, param);
                if (!response.Succeeded)
                {
                    await Layout.AddNotification(response.Error, NotificationType.Error);
                }

                SoundFiles = response.Data;
                TotalItems = response.TotalRecords;

                switch (state.SortLabel)
                {
                    case "sound_file":
                        SoundFiles = (SoundFiles.OrderByDirection(state.SortDirection, o => o.soundFile)).ToList();
                        break;
                }
                IsProcessing = false;
                return new TableData<SoundFile> { TotalItems = TotalItems, Items = SoundFiles };
            }
            catch (Exception ex)
            {
                await Layout.AddNotification("The error has occurred in the server.", NotificationType.Error);
                Error.ProcessError(ex);
                return null;
            }
        }

        private void OnSearch(string text)
        {
            SearchText = text;
            table.ReloadServerData();
        }
        
        private async Task OnUploadNewFileHandler(InputFileChangeEventArgs e)
        {
            IsProcessing = true;
            long maxFileSize = 1024 * 1024 * 15;
            using var content = new MultipartFormDataContent();
            var file = e.File;
            var fileContent = new StreamContent(file.OpenReadStream(maxFileSize));
            var array = await fileContent.ReadAsByteArrayAsync();
            var soundData = new SoundData { FileName = file.Name, data = array, length = array.Length };
            try
            {
                var response = await SoundFilesService.UploadSoundFileAsync(ClientId, soundData);
                if (response.Succeeded)
                {
                    await table.ReloadServerData();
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
        }

        private void EditSound(SoundFile soundFile)
        {
            Nav.NavigateTo($"{Nav.BaseUri}{ClientId}/soundfiles/{soundFile.id}");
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

        private async Task PlaySound(SoundFile soundFile)
        {
            IsProcessing = true;
            try
            {
                var fileName = soundFile.soundId + ".wav";
                var inputPath = Path.Combine(PathToSave, fileName);
                if (Directory.Exists(PathToSave) == false)
                {
                    Directory.CreateDirectory(PathToSave);
                }

                if (soundFile.playStatus)
                {
                    await JSRuntime.InvokeAsync<string>("StopSound", "sound");
                    IsProcessing = false;
                    return;
                }

                //check for other playing files
                var sf = table.Context.Rows.FirstOrDefault(x => x.Key.playStatus == true);
                if (sf.Key != default)
                {
                    await JSRuntime.InvokeAsync<string>("StopSound", "sound");
                }

                soundFile.playStatus = true;

                if (File.Exists(inputPath))
                {
                    File.Delete(inputPath);
                }
                
                var response = await SoundFilesService.GetSoundDataAsync(soundFile.soundId);
                if (response.Succeeded)
                {
                    var soundData = response.Data;
                    await using var stream = new FileStream(inputPath, FileMode.Create);
                    stream.Write(response.Data.data);
                    stream.Close();
                    await stream.DisposeAsync();
                }
                else
                {
                    await Layout.AddNotification(response.Error, NotificationType.Error);
                    soundFile.playStatus = false;
                    SoundPath = default;
                    StateHasChanged();
                    return;

                }
                
                SoundPath = "\\assets\\sound\\" + fileName;
                StateHasChanged();
                var dotNetReference = DotNetObjectReference.Create(this);
                await JSRuntime.InvokeVoidAsync("PlaySoundWithCallBack", "sound", dotNetReference, soundFile, "PlaySoundCallBack");
            }
            catch (Exception ex)
            {
                await Layout.AddNotification("The error has occurred in the server.", NotificationType.Error);
                Error.ProcessError(ex);
            }

            IsProcessing = false;
        }

        [JSInvokable]
        public async Task PlaySoundCallBack(SoundFile soundFile)
        {
            while (await JSRuntime.InvokeAsync<bool>("IsPlaying", "sound"))
            {
                await Task.Delay(10);
            }
            var sf = table.Context.Rows.FirstOrDefault(x => x.Key.soundId == soundFile.soundId);
            if (sf.Key != default)
            {
                sf.Key.playStatus = false;
                table.TableContext.TableStateHasChanged();
                var fileName = soundFile.soundId + ".wav";
                var inputPath = Path.Combine(PathToSave, fileName);
                if (File.Exists(inputPath))
                {
                    File.Delete(inputPath);
                }
                SoundPath = default;
                StateHasChanged();
            }
        }

        private async Task PauseSound()
        {
            await JSRuntime.InvokeAsync<string>("PauseSound", "sound");
        }

        private async Task DownloadSound(SoundFile soundFile)
        {
            IsProcessing = true;
            try
            {
                var response = await SoundFilesService.GetSoundDataAsync(soundFile.soundId);
                if (!response.Succeeded)
                {
                    await Layout.AddNotification(response.Error, NotificationType.Error);
                }
                else
                {
                    var fileName = soundFile.soundFile;
                    var contentType = "audio/wav";
                    var fileStream = new MemoryStream(response.Data.data);
                    using var streamRef = new DotNetStreamReference(stream: fileStream);
                    await JSRuntime.InvokeVoidAsync("BlazorDownloadFile", fileName, contentType, streamRef);
                }
            }
            catch (Exception ex)
            {
                await Layout.AddNotification("The error has occurred in the server.", NotificationType.Error);
                Error.ProcessError(ex);
            }

            IsProcessing = false;
        }

        private async Task DeleteSoundFile(SoundFile soundFile)
        {
            MessageText = $"Are you sure you want to remove this SoundFile \"{soundFile.soundId}\"?";
            bool? result = await MBox.Show();
            if (result == null)
            {
                return;
            }

            IsProcessing = true;
            try
            {
                await SoundFilesService.DeleteSoundFileAsync(soundFile.soundId);
                await table.ReloadServerData();
                StateHasChanged();
                await Layout.AddNotification("The SoundFile was deleted successfully.", NotificationType.Success);
            }
            catch (Exception ex)
            {
                await Layout.AddNotification("Failed to delete the sound file.", NotificationType.Error);
                Error.ProcessError(ex);
            }

            IsProcessing = false;
        }
    }
}