using Microsoft.AspNetCore.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Fluxor;
using Fluxor.Blazor.Web.Components;
using MudBlazor;
using PbxHub.Admin.App.MessageBoxes;
using PbxHub.Admin.App.Services;
using PbxHub.Admin.App.Store.Users;
using PbxHub.Admin.App.Store.Users.Actions;
using PbxHub.Common.Users;

namespace PbxHub.Admin.App.Pages.Users
{
    public class UsersPageBase : FluxorComponent
    {
        [Inject] private IDispatcher Dispatcher { get; set; }
        [Inject] protected IState<UsersState> State { get; set; } = null!;
        [Inject] private NavigationManager Nav { get; set; }
        [Inject] private IDialogService DialogService { get; set; }
        [Inject] private IClientsService ClientsService { get; set; }
        [Inject] private IUsersService UsersService { get; set; }
        [Parameter] public int ClientId { get; set; }

        public DeleteMessageBox MBox { get; set; }
        public string MessageText { get; set; }

        protected override Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                State.StateChanged += OnStateChanged;
                InitPage();
            }

            return base.OnAfterRenderAsync(firstRender);
        }

        protected override void Dispose(bool disposing)
        {
            State.StateChanged -= OnStateChanged;
            base.Dispose(disposing);
        }

        private void OnStateChanged(object? sender, UsersState state)
            => InvokeAsync(StateHasChanged);

        private void InitPage()
        {
            Dispatcher.Dispatch(new UserGetListAction(ClientId));
        }

        public void GotoNewURL()
        {
            Nav.NavigateTo($"{Nav.BaseUri}users/new");
        }

        public void EditUser(User user)
        {
            Nav.NavigateTo($"{Nav.BaseUri}users/{user.userId}");
        }

        public async Task DeleteUser(User user)
        {
            MessageText = $"Are you sure you want to remove this User \"{user.firstName} {user.lastName}\"?";
            bool? result = await MBox.Show();
            if (result == null)
            {
                return;
            }
        }
    }
}
