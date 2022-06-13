using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Routing;
using Microsoft.AspNetCore.Components.Web;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Security.Claims;
using System.ComponentModel.DataAnnotations;
using System.IO;
using Microsoft.AspNetCore.Hosting;
using MudBlazor;
using PbxHub.Admin.App.Dialogs.Shared;
using PbxHub.Admin.App.MessageBoxes;
using PbxHub.Admin.App.Helpers;
using PbxHub.Admin.App.Shared;
using PbxHub.Admin.App.Services;
using PbxHub.Admin.Components.Shared;
using PbxHub.Common.Auth;
using PbxHub.Common.ToolTip;
using PbxHub.Common.Shared;
using PbxHub.Admin.App.Dialogs.Users;
using PbxHub.Admin.Components.Users;
using PbxHub.Common.Users;
using PbxHub.Common.VoiceMails;
using Microsoft.JSInterop;

namespace PbxHub.Admin.App.Pages.Users
{
    public partial class UserProfilePage
    {
        [Inject]
        private IUsersService UsersService { get; set; }

        [Inject]
        private IToolTipService ToolTipService { get; set; }

        [Inject]
        private IDialogService DialogService { get; set; }

        [Inject] private IWebHostEnvironment WebHostEnvironment { get; set; }

        [Inject] private IVoiceMailsService VoiceMailsService { get; set; }

        [Inject] private IJSRuntime JsRuntime { get; set; }

        [Inject]
        private NavigationManager Nav { get; set; }

        [CascadingParameter]
        public MainLayout Layout { get; set; }

        [CascadingParameter]
        public Error Error { get; set; }

        private int UserId { get; set; }

        private User User { get; set; }

        private bool IsProcessing { get; set; }

        private List<ToolTip> ToolTips { get; set; }

        private List<VoiceMail> VoiceMails { get; set; } = new List<VoiceMail>();
        private int TotalVoices { get; set; }
        private MudTable<VoiceMail> _table;
        private bool _showArchivedVoiceMails = false;
        private string VmSoundPath { get; set; }
        private string FolderName => Path.Combine("assets", "sound");
        private string PathToSave => Path.Combine(WebHostEnvironment.WebRootPath, FolderName);

        protected override void OnInitialized()
        {
            IsProcessing = true;
            UserId = Layout.UserId;
            ToolTips = (ToolTipService.GetToolTipsByCategory("Users")).ToList();
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                await LoadDataAsync();
                IsProcessing = false;
                StateHasChanged();
            }

            await base.OnAfterRenderAsync(firstRender);
        }
        
        private async Task LoadDataAsync()
        {
            try
            {
                await InitUser();
                await InitVoiceMails();
            }
            catch (Exception ex)
            {
                await Layout.AddNotification("The error has occurred in the server.", NotificationType.Error);
                Error.ProcessError(ex);
            }
        }

        private async Task InitUser()
        {
            var response = await UsersService.GetUserAsync(UserId);
            if (!response.Succeeded)
            {
                User = new User();
                await Layout.AddNotification(response.Error, NotificationType.Error);
            }
            else
            {
                User = response.Data;
            }

            if (User.licenseType == null)
            {
                User.licenseType = new LicenseType();
            }
        }

        private void ShowDids()
        {
            var parameters = new DialogParameters{["Dids"] = User.didList == null ? new List<Did>() : User.didList};
            DialogService.Show<ShowDidsDlg>(null, parameters);
        }

        private async Task EditRingTime()
        {
            var parameters = new DialogParameters{["RingTime"] = User.ringTime};
            var dialog = DialogService.Show<EditRingTimeDlg>(null, parameters);
            var result = await dialog.Result;
            if (result.Cancelled)
            {
                return;
            }

            User.ringTime = (int)result.Data;
            StateHasChanged();
        }

        private async Task SaveUser(User user)
        {
            IsProcessing = true;
            try
            {
                var response = await UsersService.UpdateUserAsync(UserId, user);
                if (response.Succeeded)
                {
                    User = response.Data;
                    StateHasChanged();
                }

                await Layout.AddNotification(response.Succeeded ? response.Message : response.Error, response.Succeeded ? NotificationType.Success : NotificationType.Error);
            }
            catch (Exception ex)
            {
                await Layout.AddNotification("Failed to save the user.", NotificationType.Error);
                Error.ProcessError(ex);
            }

            IsProcessing = false;
        }

        private async Task DiscardUser()
        {
            IsProcessing = true;
            try
            {
                await InitUser();
                StateHasChanged();
            }
            catch (Exception ex)
            {
                await Layout.AddNotification("The error has occurred in the server.", NotificationType.Error);
                Error.ProcessError(ex);
            }

            IsProcessing = false;
        }

        private async Task InitVoiceMails()
        {
            var response = await VoiceMailsService.GetVoiceMailsAsync(UserId, new VoiceMailListParameters
            {
                PageNumber = 1,
                PageSize = 10,
                ShowArchived = _showArchivedVoiceMails,
                SearchTerm = ""
            });

            if (!response.Succeeded)
            {
                await Layout.AddNotification(response.Error, NotificationType.Error);
            }

            VoiceMails = response.Data;
            TotalVoices = response.TotalRecords;
        }

        private async Task ArchiveVoiceMail(VoiceMail context)
        {
            IsProcessing = true;
            try
            {
                await VoiceMailsService.ToggleArchiveVoiceMailAsync(context.SoundKey, context);
                await _table.ReloadServerData();
            }
            catch (Exception ex)
            {
                await Layout.AddNotification("Failed to delete the Voice Mail.", NotificationType.Error);
                Error.ProcessError(ex);
            }
            IsProcessing = false;
        }

        private async Task MarkVoiceMailAsPlayed(VoiceMail context)
        {
            try
            {
                await VoiceMailsService.MarkAsPlayedAsync(context.SoundKey, context);

                var vm = _table.Context.Rows.FirstOrDefault(x => x.Key.playStatus == true);
                if (vm.Key != default)
                {
                    vm.Key.New = false;
                    _table.TableContext.TableStateHasChanged();
                }

            }
            catch (Exception ex)
            {
                await Layout.AddNotification("Failed to mark the Voice Mail as not new.", NotificationType.Error);
                Error.ProcessError(ex);
            }
        }

        private async Task PlayVoiceMail(VoiceMail voiceMail)
        {
            IsProcessing = true;
            try
            {
                var fileName = voiceMail.SoundKey + ".wav";
                var inputPath = Path.Combine(PathToSave, fileName);
                if (Directory.Exists(PathToSave) == false)
                {
                    Directory.CreateDirectory(PathToSave);
                }

                if (voiceMail.playStatus)
                {
                    await JsRuntime.InvokeAsync<string>("StopSound", "sound");
                    IsProcessing = false;
                    return;
                }

                //check for other playing files
                var vm = _table.Context.Rows.FirstOrDefault(x => x.Key.playStatus == true);
                if (vm.Key != default)
                {
                    await JsRuntime.InvokeAsync<string>("StopSound", "sound");
                }

                voiceMail.playStatus = true;

                if (File.Exists(inputPath))
                {
                    File.Delete(inputPath);
                }

                var response = await VoiceMailsService.GetSoundDataAsync(voiceMail.SoundKey);

                if (response.Succeeded)
                {
                    await using var stream = new FileStream(inputPath, FileMode.Create);
                    stream.Write(response.Data.data);
                    stream.Close();
                    await stream.DisposeAsync();
                }
                else
                {
                    await Layout.AddNotification("Could not get audio file from server", NotificationType.Error);
                    voiceMail.playStatus = false;
                    VmSoundPath = default;
                    StateHasChanged();
                    return;
                }

                if (voiceMail.New)
                {
                    await MarkVoiceMailAsPlayed(voiceMail);
                }

                VmSoundPath = "\\assets\\sound\\" + fileName;
                StateHasChanged();
                var dotNetReference = DotNetObjectReference.Create(this);
                await JsRuntime.InvokeVoidAsync("PlaySoundWithCallBack", "sound", dotNetReference, voiceMail, "PlaySoundCallBack");

            }
            catch (Exception ex)
            {
                await Layout.AddNotification("Failed To Play Sound", NotificationType.Error);
                voiceMail.playStatus = false;
                VmSoundPath = default;
                Error.ProcessError(ex);
            }
            IsProcessing = false;
        }

        [JSInvokable]
        public async Task PlaySoundCallBack(VoiceMail voiceMail)
        {
            while (await JsRuntime.InvokeAsync<bool>("IsPlaying", "sound"))
            {
                await Task.Delay(10);
            }
            var vm = _table.Context.Rows.FirstOrDefault(x => x.Key.SoundKey == voiceMail.SoundKey);
            if (vm.Key != default)
            {
                vm.Key.playStatus = false;
                _table.TableContext.TableStateHasChanged();
                var fileName = voiceMail.SoundKey + ".wav";
                var inputPath = Path.Combine(PathToSave, fileName);
                if (File.Exists(inputPath))
                {
                    File.Delete(inputPath);
                }
                VmSoundPath = default;
                StateHasChanged();
            }
        }

        private async Task OnShowArchivedVoiceMails()
        {
            _showArchivedVoiceMails = !_showArchivedVoiceMails;
            if (_table == null)
            {
                await InitVoiceMails();
            }
            StateHasChanged();
            await _table.ReloadServerData();
        }

        private async Task<TableData<VoiceMail>> ReloadVoiceMails(TableState state)
        {
            try
            {
                var response = await VoiceMailsService.GetVoiceMailsAsync(UserId, new VoiceMailListParameters
                {
                    PageNumber = state.Page + 1,
                    PageSize = state.PageSize,
                    ShowArchived = _showArchivedVoiceMails,
                    SearchTerm = ""
                });

                if (!response.Succeeded)
                {
                    await Layout.AddNotification(response.Error, NotificationType.Error);
                }

                VoiceMails = response.Data;
                TotalVoices = response.TotalRecords;

                VoiceMails = state.SortLabel switch
                {
                    "sound_key" => (VoiceMails.OrderByDirection(state.SortDirection, o => o.SoundKey)).ToList(),
                    "caller_id" => (VoiceMails.OrderByDirection(state.SortDirection, o => o.CallerId)).ToList(),
                    "caller_id_name" => (VoiceMails.OrderByDirection(state.SortDirection, o => o.CallerIdName))
                        .ToList(),
                    "caller_dialed" => (VoiceMails.OrderByDirection(state.SortDirection, o => o.CallerDialed)).ToList(),
                    "entry_date" => (VoiceMails.OrderByDirection(state.SortDirection, o => o.EntryDate)).ToList(),
                    "new" => (VoiceMails.OrderByDirection(state.SortDirection, o => o.New)).ToList(),
                    "sound_length" => (VoiceMails.OrderByDirection(state.SortDirection, o => o.SoundLength)).ToList(),
                    "archived" => (VoiceMails.OrderByDirection(state.SortDirection, o => o.Archived)).ToList(),
                    "expiration_date" => (VoiceMails.OrderByDirection(state.SortDirection, o => o.Archived)).ToList(),
                    _ => (VoiceMails.OrderByDirection(state.SortDirection, o => o.EntryDate)).ToList()
                };

                return new TableData<VoiceMail> { TotalItems = TotalVoices, Items = VoiceMails };
            }
            catch (Exception)
            {
                return null;
            }
        }

        private async Task OnResetVoiceMailPinHandler()
        {
            var parameters = new DialogParameters { ["UserId"] = User.userId };
            var dialog = DialogService.Show<ResetVoiceMailPin>(null, parameters);
            var result = await dialog.Result;

            if (result.Cancelled)
            {
                return;
            }

            IsProcessing = true;
            try
            {
                if ((bool)result.Data)
                {
                    await Layout.AddNotification("The users voice mail pin was set successfully.", NotificationType.Success);
                }
                else
                {
                    await Layout.AddNotification("Unable to set the voice mail pin of the user.", NotificationType.Error);
                }
            }
            catch (Exception ex)
            {
                await Layout.AddNotification("Failed to set the voice mail pin of the user.", NotificationType.Error);
                Error.ProcessError(ex);
            }
            IsProcessing = false;
        }
    }
}