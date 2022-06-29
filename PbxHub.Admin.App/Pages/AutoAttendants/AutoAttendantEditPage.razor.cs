using Microsoft.AspNetCore.Components;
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
using PbxHub.Shared;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace PbxHub.Admin.App.Pages.AutoAttendants
{
    public partial class AutoAttendantEditPage
    {
        [Inject]
        private IWebHostEnvironment WebHostEnvironment { get; set; }

        [Inject]
        private IJSRuntime JsRuntime { get; set; }

        [Inject]
        private IAutoAttendantsService AutoAttendantsService { get; set; }

        [Inject]
        private ISoundFilesService SoundFilesService { get; set; }

        [Inject]
        private IToolTipService ToolTipService { get; set; }

        [Inject]
        private IDialogService DialogService { get; set; }

        [Inject]
        private NavigationManager Nav { get; set; }

        [CascadingParameter]
        public MainLayout Layout { get; set; }

        [CascadingParameter]
        public Error Error { get; set; }

        [Parameter]
        public int ClientId { get; set; }

        [Parameter]
        public int Id { get; set; }

        private AutoAttendant AutoAttendant { get; set; }

        private AutoAttendantDefaults AutoAttendantDefaults { get; set; }

        public DigitRouteDefaults DigitRouteDefaults { get; set; }

        private List<DigitRoute> DigitRoutes { get; set; } = new List<DigitRoute>();
        private int TotalItems { get; set; }

        private bool IsEditPage { get => Id > 0; }

        private bool IsProcessing { get; set; }

        private List<ToolTip> ToolTips { get; set; }

        private Client _client;

        protected override void OnInitialized()
        {
            IsProcessing = true;
            ToolTips = (ToolTipService.GetToolTipsByCategory("AutoAttendants")).ToList();
            GetClientInfo();
            base.OnInitialized();
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                await InitAttendantModel();
                IsProcessing = false;
                StateHasChanged();
            }

            await base.OnAfterRenderAsync(firstRender);
        }

        private void GetClientInfo()
        {
            try
            {
                _client = Layout.Clients.Find(c => c.clientId == ClientId);
            }
            catch (Exception e)
            {
                Error.ProcessError(e);
            }
        }

        private void GotoList()
        {
            Nav.NavigateTo($"{Nav.BaseUri}client/{ClientId}/autoattendants");
        }

        private async Task SaveAutoAttendant(AutoAttendant attendant)
        {
            IsProcessing = true;
            try
            {
                var response = IsEditPage ? await AutoAttendantsService.UpdateAutoAttendantAsync(Id, attendant) : await AutoAttendantsService.CreateAutoAttendantAsync(ClientId, attendant);
                if (response.Succeeded)
                {
                    AutoAttendant = response.Data;
                    if (IsEditPage)
                    {
                        StateHasChanged();
                    }
                    else
                    {
                        var response1 = await AutoAttendantsService.UpdateDigitRoutesAsync(AutoAttendant.id, DigitRoutes);
                        if (response1.Succeeded)
                        {
                            Nav.NavigateTo($"{Nav.BaseUri}{ClientId}/autoattendants/{AutoAttendant.id}");
                        }

                        await Layout.AddNotification(response1.Succeeded ? response1.Message : response1.Error, response1.Succeeded ? NotificationType.Success : NotificationType.Error);
                    }
                }

                await Layout.AddNotification(response.Succeeded ? response.Message : response.Error, response.Succeeded ? NotificationType.Success : NotificationType.Error);
            }
            catch (Exception ex)
            {
                await Layout.AddNotification("Failed to save the auto attendant.", NotificationType.Error);
                Error.ProcessError(ex);
            }

            IsProcessing = false;
        }

        private async Task DiscardAutoAttendant()
        {
            await InitAttendantModel();
            StateHasChanged();
        }

        private async Task InitAttendantModel()
        {
            try
            {
                var response = IsEditPage ? await AutoAttendantsService.GetAutoAttendantAsync(Id) : await AutoAttendantsService.GetTemplateAutoAttendantAsync(ClientId);
                await GetDefaults();
                if (!response.Succeeded)
                {
                    AutoAttendant = new AutoAttendant();
                    await Layout.AddNotification(response.Error, NotificationType.Error);
                }
                else
                {
                    AutoAttendant = response.Data;
                    if (!IsEditPage)
                    {
                        if (!_client.tts)
                        {
                            AutoAttendant.closedGreetingSoundFile = AutoAttendantDefaults.ClosedGreetingSound;
                            AutoAttendant.openGreetingSoundFile = AutoAttendantDefaults.OpenGreetingSound;
                            AutoAttendant.ttsForGreeting = false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                await Layout.AddNotification("The error has occurred in the server.", NotificationType.Error);
                Error.ProcessError(ex);
            }
        }

        private async Task GetDefaults()
        {
            var response = await AutoAttendantsService.GetDefaultsAsync(ClientId);
            if (!response.Succeeded)
            {
                await Layout.AddNotification(response.Error, NotificationType.Error);
                return;
            }

            AutoAttendantDefaults = response.Data;
        }

        private async Task ReloadDigitRoutesTable(ListParameters param)
        {
            IsProcessing = true;
            try
            {
                var response = IsEditPage ? await AutoAttendantsService.GetDigitRoutesAsync(Id, param) : await AutoAttendantsService.GetTemplateDigitRoutesAsync(param);
                if (response.Succeeded)
                {
                    DigitRoutes = response.Data;
                    TotalItems = response.TotalRecords;
                }
                else
                {
                    await Layout.AddNotification(response.Error, NotificationType.Error);
                }
            }
            catch (Exception ex)
            {
                await Layout.AddNotification("The error has occurred in the server.", NotificationType.Error);
                Error.ProcessError(ex);
            }

            IsProcessing = false;
        }

        public async Task GetDigitRouteDefaults()
        {
            var response = await AutoAttendantsService.GetDigitRouteDefaultsAsync(ClientId);
            if (!response.Succeeded)
            {
                await Layout.AddNotification(response.Error, NotificationType.Error);
                return;
            }

            DigitRouteDefaults = response.Data;
        }

        private async Task EditRouting(DigitRoute routing)
        {
            await GetDigitRouteDefaults();
            var parameters = new DialogParameters { ["RoutingModel"] = routing, ["ClientId"] = ClientId, ["Client"] = _client, ["DigitRouteDefaults"] = DigitRouteDefaults };
            var dialog = DialogService.Show<EditRoutingDlg>(null, parameters);
            var result = await dialog.Result;
            if (result.Cancelled)
            {
                return;
            }

            routing = (DigitRoute)result.Data;
            int index = DigitRoutes.FindIndex(dr => dr.digit == routing.digit);
            DigitRoutes[index] = routing;
            IsProcessing = true;
            try
            {
                if (IsEditPage)
                {
                    var response = await AutoAttendantsService.UpdateDigitRoutesAsync(Id, DigitRoutes);
                    if (response.Succeeded)
                    {
                        StateHasChanged();
                    }

                    await Layout.AddNotification(response.Succeeded ? response.Message : response.Error, response.Succeeded ? NotificationType.Success : NotificationType.Error);
                }
            }
            catch (Exception ex)
            {
                await Layout.AddNotification("Failed to save the call flow.", NotificationType.Error);
                Error.ProcessError(ex);
            }

            IsProcessing = false;
        }
    }
}