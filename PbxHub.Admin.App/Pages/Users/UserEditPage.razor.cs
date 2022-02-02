using Microsoft.AspNetCore.Components;
using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using Fluxor;
using Fluxor.Blazor.Web.Components;
using MudBlazor;
using PbxHub.Admin.App.Services;
using PbxHub.Admin.App.Dialogs.Shared;
using PbxHub.Admin.App.Dialogs.Users;
using PbxHub.Admin.App.Store.Users;
using PbxHub.Admin.App.Store.Users.Actions;
using PbxHub.Common.Users;
using PbxHub.Common.NumberRoutes;
using PbxHub.Common.Shared;
using PbxHub.Common.CallerIdPools;
using PbxHub.Common.Auth;
using PbxHub.Common.Queues;

namespace PbxHub.Admin.App.Pages.Users
{
    public class UserEditPageBase : FluxorComponent
    {
        [Inject] private IDispatcher Dispatcher { get; set; }
        [Inject] protected IState<UsersState> UsersState { get; set; } = null!;
        [Inject] protected IState<AuthLevelsState> AuthLevelsState { get; set; } = null!;
        [Inject] protected IState<LicenseTypesState> LicenseTypesState { get; set; } = null!;
        [Inject] private NavigationManager Nav { get; set; }
        [Inject] private IDialogService DialogService { get; set; }
        [Inject] private IAuthService AuthService { get; set; }
        [Parameter] public int ClientId { get; set; }
        [Parameter] public int UserId { get; set; }

        private bool IsEditPage { get => UserId > 0; }

        protected override Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                UsersState.StateChanged += OnUsersStateChanged;
                AuthLevelsState.StateChanged += OnAuthLevelStateChanged;
                LicenseTypesState.StateChanged += OnLicenseTypeStateChanged;
                InitPage();
            }

            return base.OnAfterRenderAsync(firstRender);
        }

        protected override void Dispose(bool disposing)
        {
            UsersState.StateChanged -= OnUsersStateChanged;
            AuthLevelsState.StateChanged -= OnAuthLevelStateChanged;
            LicenseTypesState.StateChanged -= OnLicenseTypeStateChanged;
            base.Dispose(disposing);
        }

        private void OnUsersStateChanged(object? sender, UsersState state)
            => InvokeAsync(StateHasChanged);

        private void OnAuthLevelStateChanged(object? sender, AuthLevelsState state)
            => InvokeAsync(StateHasChanged);

        private void OnLicenseTypeStateChanged(object? sender, LicenseTypesState state)
            => InvokeAsync(StateHasChanged);

        private void InitPage()
        {
            Dispatcher.Dispatch(new AuthLevelGetListAction());
            Dispatcher.Dispatch(new LicenseTypeGetListAction());

            if (IsEditPage)
            {
                Dispatcher.Dispatch(new UserGetAction(UserId));
            }
            else
            {
                Dispatcher.Dispatch(new UserGetAction(0));
            }

            return;
        }

        public void GotoList()
        {
            Nav.NavigateTo($"{Nav.BaseUri}client/{ClientId}/users");
        }

        public async Task EditFollowMes(User user)
        {
            var parameters = new DialogParameters { ["FollowMes"] = user.followMes == null ? new List<FollowMe>() : user.followMes };
            var dialog = DialogService.Show<EditFollowMesDlg>(null, parameters);
            var result = await dialog.Result;

            if (result.Cancelled)
            {
                return;
            }

            user.followMes = (List<FollowMe>)result.Data;
            StateHasChanged();
        }

        public void ShowDids(List<Did> dids)
        {
            var parameters = new DialogParameters { ["Dids"] = dids == null ? new List<Did>() : dids };
            DialogService.Show<ShowDidsDlg>(null, parameters);
        }

        public async Task EditSipPassword(User user)
        {
            var dialog = DialogService.Show<EditSipPasswordDlg>(null);
            var result = await dialog.Result;

            if (result.Cancelled)
            {
                return;
            }

            user.sipPassword = result.Data.ToString();
            StateHasChanged();
        }

        public async Task SelectCallerId(User user)
        {
            List<long> numbers = new List<long>();
            numbers.Add(user.callerId);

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
                user.callerId = number.phoneNumber1;
            }
            StateHasChanged();
        }

        public async Task SelectCallerIdPool(User user)
        {
            List<int> CallerIdPoolIds = new List<int>();

            if (user.callerIdPool != null)
            {
                CallerIdPoolIds.Add(user.callerIdPool.poolId);
            }

            var parameters = new DialogParameters { ["ClientId"] = ClientId, ["CallerIds"] = CallerIdPoolIds, ["IsMultiple"] = false };
            var dialog = DialogService.Show<SelectCallerIdPoolsDlg>(null, parameters);
            var result = await dialog.Result;

            if (result.Cancelled)
            {
                return;
            }

            user.callerIdPool = (CallerIdPool)result.Data;
            StateHasChanged();
        }

        public async Task EditUserPassword(User user)
        {
            var parameters = new DialogParameters { ["Email"] = user.portalEmail };
            var dialog = DialogService.Show<EditUserPasswordDlg>(null, parameters);
            var result = await dialog.Result;

            if (result.Cancelled)
            {
                return;
            }

            try
            {
                LoginInfo loginInfo = (LoginInfo)result.Data;
                await AuthService.SetUserPassword(UserId, loginInfo);
            }
            catch (Exception)
            {
            }
        }

        public void SaveUser(User user)
        {
            if (IsEditPage)
            {
                Dispatcher.Dispatch(new UserEditAction(UserId, user));
            }
            else
            {
                Dispatcher.Dispatch(new UserCreateAction(ClientId, user));
            }
        }

        public void DiscardUser()
        {
            InitPage();
        }

        public async Task ViewQueues(User user)
        {
            var parameters = new DialogParameters { ["UserId"] = user.userId };
            var dialog = DialogService.Show<ViewQueuesDlg>(null, parameters);
            var result = await dialog.Result;

            if (result.Cancelled)
            {
                return;
            }

            var queue = (Queue)result.Data;
            Nav.NavigateTo($"{Nav.BaseUri}{ClientId}/queues/{queue.queueId}");
        }
    }
}
