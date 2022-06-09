using Microsoft.AspNetCore.Components;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.IdentityModel.Tokens;
using Microsoft.JSInterop;
using MudBlazor;
using PbxHub.Admin.App.Services;
using PbxHub.Admin.App.Shared;
using PbxHub.Admin.App.Helpers;
using PbxHub.Admin.App.Dialogs.Users;
using PbxHub.Admin.App.Dialogs.Shared;
using PbxHub.Common.Users;
using PbxHub.Common.Auth;
using PbxHub.Common.ToolTip;
using PbxHub.Common.Shared;
using PbxHub.Common.NumberRoutes;
using PbxHub.Common.CallerIdPools;
using PbxHub.Common.Queues;
using PbxHub.Common.AutoAttendant;
using PbxHub.Common.CallFlows;
using PbxHub.Common.Clients;
using PbxHub.Common.VoiceMails;
using PbxHub.Shared;

namespace PbxHub.Admin.App.Pages.Users
{
    public partial class UserEditPage
    {
        [Inject] private IAuthService AuthService { get; set; }

        [Inject] private IUsersService UsersService { get; set; }

        [Inject] private IToolTipService ToolTipService { get; set; }

        [Inject] private IDialogService DialogService { get; set; }

        [Inject] private NavigationManager Nav { get; set; }

        [Inject] private IClientsService ClientsService { get; set; }

        [Inject] private IVoiceMailsService VoiceMailsService { get; set; }

        [Inject] private IWebHostEnvironment WebHostEnvironment { get; set; }
        [Inject] private IJSRuntime JsRuntime { get; set; }

        [CascadingParameter] public MainLayout Layout { get; set; }

        [CascadingParameter] public Error Error { get; set; }

        [Parameter] public int Id { get; set; }

        [Parameter] public int ClientId { get; set; }

        private MudForm form { get; set; }
        private bool ValidSuccess { get; set; }
        private bool IsShowPassword { get; set; }
        private InputType PasswordInput = InputType.Password;
        private string PasswordInputIcon = Icons.Material.Outlined.VisibilityOff;

        private User UserModel { get; set; }
        private bool IsEditPage { get => Id > 0; }
        private List<LicenseType> LicenseTypes { get; set; } = new List<LicenseType>();
        private List<AuthLevel> AuthLevels { get; set; } = new List<AuthLevel>();
        private List<DestinationType> DestinationTypes { get; set; } = new List<DestinationType>();
        private bool IsProcessing { get; set; }
        private List<ToolTip> ToolTips { get; set; }
        private Client _client = new();

        private int _topUserCount = 0;
        private int _midUserCount = 0;
        private int _lowUserCount = 0;
        private LicenseLevel _currentLevel = LicenseLevel.None;

        private List<VoiceMail> VoiceMails { get; set; } = new List<VoiceMail>();
        private int TotalVoices { get; set; }
        private MudTable<VoiceMail> _table;
        private bool _showArchivedVoiceMails = false;
        private string VmSoundPath { get; set; }
        public bool playstatus;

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

        protected override void OnInitialized()
        {
            IsProcessing = true;
            ToolTips = (ToolTipService.GetToolTipsByCategory("Users")).ToList();

            base.OnInitialized();
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                try
                {
                    LicenseTypes = (await UsersService.GetLicenseTypesAsync()).Data;
                    AuthLevels = await AuthService.GetAuthLevelsAsync();
                    DestinationTypes = (await UsersService.GetCallForwardDestinationTypes()).Data;
                    _client = (await ClientsService.GetClientAsync(ClientId)).Data;
                    await GetUsersPerLevel(ClientId);
                    await InitUser();
                    await InitVoiceMails();
                }
                catch (Exception ex)
                {
                    await Layout.AddNotification("The error has occurred in the server.", NotificationType.Error);
                    Error.ProcessError(ex);
                }
                IsProcessing = false;
                StateHasChanged();
            }
        }

        private async Task GetUsersPerLevel(int clientId)
        {
            List<User> users = (await ClientsService.GetUsersAsync(clientId, ListParameters.Indeterminate())).Data;

            _topUserCount = users.FindAll(x => x.licenseLevel == LicenseLevel.TopLevel).Count();
            _midUserCount = users.FindAll(x => x.licenseLevel == LicenseLevel.MidLevel).Count();
            _lowUserCount = users.FindAll(x => x.licenseLevel == LicenseLevel.LowLevel).Count();
        }

        private void OnShowPassword()
        {
            if (IsShowPassword)
            {
                IsShowPassword = false;
                PasswordInputIcon = Icons.Material.Outlined.VisibilityOff;
                PasswordInput = InputType.Password;
            }
            else
            {
                IsShowPassword = true;
                PasswordInputIcon = Icons.Material.Outlined.Visibility;
                PasswordInput = InputType.Text;
            }
        }

        private void OnLicenseChangedHandler(string value)
        {
            LicenseType type = LicenseTypes.Find(x => x.name == value);
            LicenseLevel level = (LicenseLevel)Enum.Parse(typeof(LicenseLevel), value);

            if (level == LicenseLevel.LowLevel)
            {
                var scopedCache = UserModel;
                UserModel = new User
                {
                    userId = scopedCache.userId,
                    firstName = scopedCache.firstName,
                    lastName = scopedCache.lastName,
                    voiceMailEmail = scopedCache.voiceMailEmail,
                    portalEmail = scopedCache.portalEmail,
                    ringTime = scopedCache.ringTime,
                    extension = scopedCache.extension,
                    sipUserName = scopedCache.sipUserName,
                    authLevel = scopedCache.authLevel,
                    sipPassword = scopedCache.sipPassword,
                    callerId = scopedCache.callerId,
                    CallForwarding = scopedCache.CallForwarding,
                    enabled = scopedCache.enabled,
                    portalLocked = scopedCache.portalLocked,
                    recordCalls = scopedCache.recordCalls,
                };

                UserModel.voiceMail = false;
                UserModel.followMe = false;
                UserModel.dndAllowed = false;
            }

            UserModel.licenseType = type;

            StateHasChanged();
        }

        private async Task InitUser()
        {
            if (!IsEditPage)
            {
                UserModel = new User();
                return;
            }

            var response = await UsersService.GetUserAsync(Id);

            if (!response.Succeeded)
            {
                UserModel = new User();
                await Layout.AddNotification(response.Error, NotificationType.Error);
                return;
            }

            UserModel = response.Data;
            
            UserModel.licenseType ??= new LicenseType();

            _currentLevel = UserModel.licenseLevel;
        }
        
        private void GotoList()
        {
            Nav.NavigateTo($"{Nav.BaseUri}client/{ClientId}/users");
        }

        private async Task OnEditFollowMeListHandler()
        {
            var parameters = new DialogParameters { ["FollowMes"] = UserModel.followMes == null ? new List<FollowMe>() : UserModel.followMes };
            var dialog = DialogService.Show<EditFollowMesDlg>(null, parameters);
            var result = await dialog.Result;

            if (result.Cancelled)
            {
                return;
            }

            UserModel.followMes = (List<FollowMe>)result.Data;
            StateHasChanged();
        }

        private void OnShowDidListHandler()
        {
            var parameters = new DialogParameters { ["Dids"] = UserModel.didList == null ? new List<Did>() : UserModel.didList };
            DialogService.Show<ShowDidsDlg>(null, parameters);
        }

        private async Task OnEditSipPwdHandler()
        {
            var dialog = DialogService.Show<EditSipPasswordDlg>(null);
            var result = await dialog.Result;

            if (result.Cancelled)
            {
                return;
            }

            UserModel.sipPassword = result.Data.ToString();
            StateHasChanged();
        }

        private async Task OnSelectCallerIdHandler()
        {
            List<long> numbers = new List<long>();
            numbers.Add(UserModel.callerId);

            var parameters = new DialogParameters { ["ClientId"] = ClientId, ["CurrentNumbers"] = numbers, ["IsMultiple"] = false };
            var dialog = DialogService.Show<SelectPhoneNumbersDlg>(null, parameters);
            var result = await dialog.Result;

            if (result.Cancelled)
            {
                return;
            }

            PhoneNumber number = (PhoneNumber)result.Data;
            if (number != null)
            {
                UserModel.callerId = number.phoneNumber1;
            }
            StateHasChanged();
        }

        private async Task OnSelectCallerIdPoolHandler()
        {
            List<int> CallerIdPoolIds = new List<int>();

            if (UserModel.callerIdPool != null)
            {
                CallerIdPoolIds.Add(UserModel.callerIdPool.poolId);
            }

            var parameters = new DialogParameters { ["ClientId"] = ClientId, ["CallerIds"] = CallerIdPoolIds, ["IsMultiple"] = false };
            var dialog = DialogService.Show<SelectCallerIdPoolsDlg>(null, parameters);
            var result = await dialog.Result;

            if (result.Cancelled)
            {
                return;
            }

            UserModel.callerIdPool = (CallerIdPool)result.Data;
            StateHasChanged();
        }

        private async Task OnEditUserPwdHandler()
        {
            var parameters = new DialogParameters { ["Email"] = UserModel.portalEmail };
            var dialog = DialogService.Show<EditUserPasswordDlg>(null, parameters);
            var result = await dialog.Result;

            if (result.Cancelled)
            {
                return;
            }

            IsProcessing = true;
            try
            {
                LoginInfo loginInfo = (LoginInfo)result.Data;
                await AuthService.SetUserPasswordAsync(Id, loginInfo);
                await Layout.AddNotification("The user password was set successfully.", NotificationType.Success);
            }
            catch (Exception ex)
            {
                await Layout.AddNotification("Failed to set the password of the user.", NotificationType.Success);
                Error.ProcessError(ex);
            }
            IsProcessing = false;
        }

        private void OnTypeChangedHandler(string value)
        {
            UserModel.CallForwarding.Destination.type = DestinationTypes
                .Find(x => x.name.ToLower() == value.ToLower());
        }

        private async Task OnSelectDestinationHandler()
        {
            if (UserModel.CallForwarding.Destination.type.name.ToLower() == "user")
            {
                await SelectUser();
            }
            else if (UserModel.CallForwarding.Destination.type.name.ToLower() == "autoattendant")
            {
                await SelectAutoAttendant();
            }
            else if (UserModel.CallForwarding.Destination.type.name.ToLower() == "callflow")
            {
                await SelectCallFlow();
            }
        }

        private async Task SelectUser()
        {
            int userId = 0;

            if (UserModel.CallForwarding.Destination.type.name.ToLower() == "user")
            {
                userId = UserModel.CallForwarding.Destination.id;
            }

            List<int> UserIds = new List<int>();
            UserIds.Add(userId);

            var parameters = new DialogParameters { ["ClientId"] = ClientId, ["CurrentUsers"] = UserIds, ["IsMultiple"] = false };
            var dialog = DialogService.Show<SelectUsersDlg>(null, parameters);
            var result = await dialog.Result;

            if (result.Cancelled)
            {
                return;
            }

            User user = (User)result.Data;
            UserModel.CallForwarding.Destination.name = user.fullName;
            UserModel.CallForwarding.Destination.id = user.userId;
            StateHasChanged();
        }

        private async Task SelectAutoAttendant()
        {
            int autoAttendantId = 0;

            if (UserModel.CallForwarding.Destination.type.name.ToLower() == "autoattendant")
            {
                autoAttendantId = UserModel.CallForwarding.Destination.id;
            }

            List<int> autoAttendantIds = new List<int>();
            autoAttendantIds.Add(autoAttendantId);

            var parameters = new DialogParameters { ["ClientId"] = ClientId, ["CurrentAttendants"] = autoAttendantIds, ["IsMultiple"] = false };
            var dialog = DialogService.Show<SelectAutoAttendantsDlg>(null, parameters);
            var result = await dialog.Result;

            if (result.Cancelled)
            {
                return;
            }

            AutoAttendant attendant = (AutoAttendant)result.Data;
            UserModel.CallForwarding.Destination.name = attendant.planName;
            UserModel.CallForwarding.Destination.id = attendant.id;
            StateHasChanged();
        }

        private async Task SelectCallFlow()
        {
            int callFlowId = 0;

            if (UserModel.CallForwarding.Destination.type.name.ToLower() == "callflow")
            {
                callFlowId = UserModel.CallForwarding.Destination.id;
            }

            List<int> callFlowIds = new List<int>();
            callFlowIds.Add(callFlowId);

            var parameters = new DialogParameters { ["ClientId"] = ClientId, ["CurrentCallFlows"] = callFlowIds, ["IsMultiple"] = false };
            var dialog = DialogService.Show<SelectCallFlowsDlg>(null, parameters);
            var result = await dialog.Result;

            if (result.Cancelled)
            {
                return;
            }

            CallFlow callFlow = (CallFlow)result.Data;
            UserModel.CallForwarding.Destination.name = callFlow.name;
            UserModel.CallForwarding.Destination.id = callFlow.id;
            StateHasChanged();
        }

        private async Task OnSaveHandler()
        {
            await form.Validate();

            if (ValidSuccess)
            {
                IsProcessing = true;
                try
                {
                    string message = string.Empty;

                    var response = IsEditPage
                        ? await UsersService.UpdateUserAsync(Id, UserModel)
                        : await UsersService.CreateUserAsync(ClientId, UserModel);

                    if (response.Succeeded)
                    {
                        UserModel = response.Data;

                        if (IsEditPage)
                        {
                            StateHasChanged();
                        }
                        else
                        {
                            Nav.NavigateTo($"{Nav.BaseUri}{ClientId}/users/{UserModel.userId}");
                        }
                    }

                    await Layout.AddNotification(
                        response.Succeeded ? response.Message : response.Error,
                        response.Succeeded ? NotificationType.Success : NotificationType.Error);
                }
                catch (Exception ex)
                {
                    await Layout.AddNotification("Failed to save the user.", NotificationType.Error);
                    Error.ProcessError(ex);
                }
                IsProcessing = false;
            }
        }

        private async Task OnDiscardHandler()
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

        private async Task OnViewQueuesHandler()
        {
            var parameters = new DialogParameters { ["UserId"] = UserModel.userId };
            var dialog = DialogService.Show<ViewQueuesDlg>(null, parameters);
            var result = await dialog.Result;

            if (result.Cancelled)
            {
                return;
            }

            var queue = (Queue)result.Data;
            Nav.NavigateTo($"{Nav.BaseUri}{ClientId}/queues/{queue.queueId}");
        }

        private void OnSendMailHandler()
        {

        }

        private string ValidateLevel(string type)
        {
            try
            {
                LicenseLevel level = (LicenseLevel)Enum.Parse(typeof(LicenseLevel), type);

                if (IsEditPage && _currentLevel == level)
                {
                    return null;
                }

                if (level == LicenseLevel.TopLevel && _client.advancedUsers > _topUserCount)
                {
                    return null;
                }
                else if (level == LicenseLevel.MidLevel && _client.midLevelUsers > _midUserCount)
                {
                    return null;
                }
                else if (level == LicenseLevel.LowLevel && _client.basicLevelUsers > _lowUserCount)
                {
                    return null;
                }

                return "Can't create the user with this level because the count reached to limit.";
            }
            catch (Exception)
            {
                return "License Type is required!";
            }
        }

        private async Task InitVoiceMails()
        {
            if (!IsEditPage)
            {
                VoiceMails = new List<VoiceMail>();
                return;
            }
            
            var response = await VoiceMailsService.GetVoiceMailsAsync(Id, new VoiceMailListParameters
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

        private async Task ArchiveVoiceMail(Guid soundKey)
        {
            IsProcessing = true;
            try
            {
                await VoiceMailsService.ArchiveVoiceMailAsync(soundKey);
                await _table.ReloadServerData();
                await Layout.AddNotification("The Voice Mail was deleted successfully.", NotificationType.Success);
            }
            catch (Exception ex)
            {
                await Layout.AddNotification("Failed to delete the Voice Mail.", NotificationType.Error);
                Error.ProcessError(ex);
            }
            IsProcessing = false;
        }

        private async Task StopSound(VoiceMail voiceMail)
        {
            voiceMail.playStatus = !voiceMail.playStatus;
            await JsRuntime.InvokeVoidAsync("StopSound", "sound");
        }

        private async Task PlayVoiceMail(VoiceMail voiceMail)
        {
            IsProcessing = true;
            
            try
            {
                //check for other playing files
                var sound = VoiceMails.Where(x => x.playStatus).ToList();
                if (sound.Count > 0)
                {
                    await JsRuntime.InvokeVoidAsync("StopSound", "sound");
                    foreach (var x in sound)
                    {
                        if (x.SoundKey == voiceMail.SoundKey)
                        {
                            continue;
                        }
                        x.playStatus = false;
                    }
                }

                voiceMail.playStatus = !voiceMail.playStatus;

                if (voiceMail.playStatus)
                {
                    var wwwPath = WebHostEnvironment.WebRootPath;

                    var folderName = Path.Combine("assets", "sound");
                    var pathToSave = Path.Combine(WebHostEnvironment.WebRootPath, folderName);
                    if (Directory.Exists(pathToSave) == false)
                    {
                        Directory.CreateDirectory(pathToSave);
                    }

                    var fileName = voiceMail.SoundKey + ".wav";
                    var inputPath = Path.Combine(pathToSave, fileName);

                    if (File.Exists(inputPath))
                    {
                        File.Delete(inputPath);
                    }

                    if (!File.Exists(inputPath))
                    {
                        var response = await VoiceMailsService.GetSoundDataAsync(voiceMail.SoundKey);

                        if (response.Succeeded)
                        {
                            await using var stream = new FileStream(inputPath, FileMode.Create);
                            stream.Write(response.Data.data);
                            stream.Close();
                        }
                        else
                        {
                            await Layout.AddNotification(response.Error, NotificationType.Error);
                        }
                    }

                    VmSoundPath = "\\assets\\sound\\" + fileName;
                    StateHasChanged();
                    await JsRuntime.InvokeVoidAsync("PlaySound", "sound");
                }
                else
                {
                    await JsRuntime.InvokeVoidAsync("PauseSound", "sound");
                }

               
            }
            catch (Exception ex)
            {
                await Layout.AddNotification("The error has occurred in the server.", NotificationType.Error);
                Error.ProcessError(ex);
            }
            IsProcessing = false;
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
                var response = await VoiceMailsService.GetVoiceMailsAsync(Id, new VoiceMailListParameters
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
                    "new" => (VoiceMails.OrderByDirection(state.SortDirection, o => o.Played)).ToList(),
                    "sound_length" => (VoiceMails.OrderByDirection(state.SortDirection, o => o.SoundLength)).ToList(),
                    "archived" => (VoiceMails.OrderByDirection(state.SortDirection, o => o.Archived)).ToList(),
                    "expiration_date" => (VoiceMails.OrderByDirection(state.SortDirection, o => o.Archived)).ToList(),
                    _ => (VoiceMails.OrderByDirection(state.SortDirection, o => o.EntryDate)).ToList()
                };

                return new TableData<VoiceMail> { TotalItems = TotalVoices, Items = VoiceMails };
            }
            catch (Exception ex)
            {
                return null;
            }
        }
    }
}
