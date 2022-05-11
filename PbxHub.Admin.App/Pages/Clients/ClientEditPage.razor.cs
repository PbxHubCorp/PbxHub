using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using MudBlazor;
using PbxHub.Admin.App.Helpers;
using PbxHub.Admin.App.Services;
using PbxHub.Admin.App.Shared;
using PbxHub.Common.Auth;
using PbxHub.Common.Clients;
using PbxHub.Common.ToolTip;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Threading.Tasks;
using PbxHub.Common.Shared.Validation;

namespace PbxHub.Admin.App.Pages.Clients
{
    public partial class ClientEditPage
    {
        [Inject] private IClientsService ClientsService { get; set; }

        [Inject] private IToolTipService ToolTipService { get; set; }

        [Inject] private NavigationManager Nav { get; set; }

        [Inject] private IDialogService DialogService { get; set; }

        [CascadingParameter] public Task<AuthenticationState> AuthenticationState { get; set; }

        [CascadingParameter] public MainLayout Layout { get; set; }

        [CascadingParameter] public Error Error { get; set; }

        [Parameter] public int Id { get; set; }

        private Client Client { get; set; }
        private bool IsEditPage { get => Id > 0; }
        private bool IsProcessing { get; set; }
        private List<ToolTip> ToolTips { get; set; }
        private int ClientId { get; set; }
        private MudForm form { get; set; }
        private UserRole Permission { get; set; }
        private bool ValidSuccess { get; set; }
        private DateTime ClientEntryDate { get; set; }
        private readonly FluentValueValidator<string> _uriValidator = new(uri => uri.AbsoluteUri());

        protected override void OnInitialized()
        {
            IsProcessing = true;
            ToolTips = (ToolTipService.GetToolTipsByCategory("Clients")).ToList();
            base.OnInitialized();
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                await InitClient();
                await GetClientIdFromUser();
                IsProcessing = false;
                StateHasChanged();
            }

            await base.OnAfterRenderAsync(firstRender);
        }

        private async Task GetClientIdFromUser()
        {
            var AuthState = await AuthenticationState;
            var user = AuthState.User;

            Permission = GetPermission(user);
            ClientId = Int32.Parse(user.FindFirst("ClientId").Value);

            if (Permission is UserRole.Administrator or UserRole.CustomerService)
            {
                ClientId = 0;
            }
        }

        private static UserRole GetPermission(IPrincipal principal)
        {
            var roles = Enum.GetValues(typeof(UserRole)).Cast<UserRole>().ToList();

            return roles.First(r => principal.IsInRole(r.ToString()));
        }

        private void GotoList()
        {
            Nav.NavigateTo($"{Nav.BaseUri}clients");
        }

        private async Task SaveClient(Client client)
        {
            IsProcessing = true;
            try
            {
                string message = string.Empty;
                var response = IsEditPage
                    ? await ClientsService.UpdateClientAsync(Id, client)
                    : await ClientsService.CreateClientAsync(client);

                if (response.Succeeded)
                {
                    Client = response.Data;
                    await Layout.LoadClients(ClientId);

                    if (IsEditPage)
                    {
                        StateHasChanged();
                    }
                    else
                    {
                        Nav.NavigateTo($"{Nav.BaseUri}clients/{Client.clientId}");
                    }
                }

                await Layout.AddNotification(
                    response.Succeeded ? response.Message : response.Error,
                    response.Succeeded ? NotificationType.Success : NotificationType.Error);
            }
            catch (Exception ex)
            {
                await Layout.AddNotification("Failed to save the client.", NotificationType.Error);
                Error.ProcessError(ex);
            }
            IsProcessing = false;
        }

        private async Task InitClient()
        {
            try
            {
                if (IsEditPage)
                {
                    var response = await ClientsService.GetClientAsync(Id);
                    Client = response.Succeeded ? response.Data : new Client();
                }
                else
                {
                    Client = new Client();
                }
                SetClientEntryDate();
            }
            catch (Exception ex)
            {
                await Layout.AddNotification("The error has occurred in the server.", NotificationType.Error);
                Error.ProcessError(ex);
            }
        }

        private async Task DiscardClient()
        {
            IsProcessing = true;
            await InitClient();
            IsProcessing = false;
        }

        private bool ReadOnly => Permission == UserRole.CustomerAdmin;

        private async Task OnSubmitHandler()
        {
            await form.Validate();
            if (ValidSuccess)
            {
                Client.entryDate = ClientEntryDate.ToString("yyyy-MM-ddTHH:mm:ss");
                await SaveClient(Client);
            }
        }

        private string ValidateHistories(int value)
        {
            if (value >= 0 && value <= 365)
            {
                return null;
            }
            return "The history is value of 0~365!";
        }

        private void SetClientEntryDate()
        {
            if (Client != null)
            {
                if (Client.entryDate == "0001-01-01T00:00:00" || Client.entryDate == null)
                {
                    ClientEntryDate = DateTime.UtcNow;
                }
                else
                {
                    DateTime entryDate;
                    DateTime.TryParse(Client.entryDate, out entryDate);
                    ClientEntryDate = entryDate;
                }
            }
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

        private async Task OnTtsCheckChanged(bool isChecked)
        {
            if (IsEditPage && Client.tts && !isChecked)
            {
                //they are attempting to disable tts - check that we can based on rules (autoattendants dont exist with tts)
                var CheckForTtsResponse = await ClientsService.CheckForTts(Client.clientId);

                if (CheckForTtsResponse != null)
                {
                    if (CheckForTtsResponse.Data)
                    {
                        _ = await DialogService.ShowMessageBox("Note",
                       "Unable to disable TTS at client level because AutoAttendants exist with TTS! Please update TTS AutoAttendants and try again.", "Dismiss");
                        await InvokeAsync(StateHasChanged);
                        return;
                    }
                }
            }

            //toggle model value
            Client.tts = isChecked;
        }
    }
}