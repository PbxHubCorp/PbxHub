using Microsoft.AspNetCore.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Fluxor;
using Fluxor.Blazor.Web.Components;
using MudBlazor;
using PbxHub.Admin.App.Services;
using PbxHub.Admin.App.Store.Clients;
using PbxHub.Common.Clients;

namespace PbxHub.Admin.App.Pages.Clients
{
    public class ClientEditPageBase : FluxorComponent
    {
        [Inject] private IDispatcher Dispatcher { get; set; }
        [Inject] protected IState<ClientsState> State { get; set; } = null!;
        [Inject] private IDialogService DialogService { get; set; }
        [Inject] private IClientsService ClientsService { get; set; }
        [Inject] private NavigationManager Nav { get; set; }

        [Parameter] public int Id { get; set; }

        public AddEditClientCommand ClientModel { get; set; }
        private bool IsEditPage { get => Id > 0; }

        protected override async Task OnParametersSetAsync()
        {
            if (IsEditPage)
            {
                var client = await ClientsService.GetClient(Id);
                ClientModel = AddEditClientCommand.FromClient(client);
            }
            else
            {
                ClientModel = new AddEditClientCommand();
            }
            /*try
            {
                if (IsEditPage)
                {
                    var client = await ClientsService.GetClient(Id);
                    ClientModel = AddEditClientCommand.FromClient(client);
                }
                else
                {
                    ClientModel = new AddEditClientCommand();
                }

            }
            catch (Exception ex)
            {
                await Layout.AddNotification("The error has occurred in the server.", NotificationType.Error);
                Error.ProcessError(ex);
            }*/
        }

        public void GotoList()
        {
            Nav.NavigateTo($"{Nav.BaseUri}clients");
        }

        public async Task SaveClient(AddEditClientCommand client)
        {
            try
            {
                string message = string.Empty;
                if (IsEditPage)
                {
                    /*var(_client, _message) = await ClientsService.UpdateClient(Id, client);
                    Client = _client;
                    message = _message;*/
                    Dispatcher.Dispatch(new ClientAddEditAction(client));
                    StateHasChanged();
                }
                else
                {
                    /*var(_client, _message) = await ClientsService.CreateClient(client);
                    Client = _client;
                    message = _message;*/
                    Dispatcher.Dispatch(new ClientAddEditAction(client));
                    /*Nav.NavigateTo($"{Nav.BaseUri}clients/{Client.clientId}");
                    await Layout.ReloadClients();*/
                }
                /*await Layout.AddNotification(message, NotificationType.Success);*/
            }
            catch (Exception ex)
            {
                /*await Layout.AddNotification("Failed to save the client.", NotificationType.Error);
                Error.ProcessError(ex);*/
            }
            /*IsProcessing = false;*/
        }

        public async Task DiscardClient()
        {
            if (IsEditPage)
            {
                var client = await ClientsService.GetClient(Id);
                ClientModel = AddEditClientCommand.FromClient(client);
            }
            else
            {
                ClientModel = new AddEditClientCommand();
            }
            /*try
            {
                if (IsEditPage)
                {
                    Client = await ClientsService.GetClient(Id);
                }
                else
                {
                    Client = new Client();
                }
                StateHasChanged();
            }
            catch (Exception ex)
            {
                await Layout.AddNotification("The error has occurred in the server.", NotificationType.Error);
                Error.ProcessError(ex);
            }
            IsProcessing = false;*/
        }
    }
}
