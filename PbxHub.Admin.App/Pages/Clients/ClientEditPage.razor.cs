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
using PbxHub.Admin.App.Store.Clients.Actions;
using PbxHub.Common.Clients;

namespace PbxHub.Admin.App.Pages.Clients
{
    public class ClientEditPageBase : FluxorComponent
    {
        [Inject] private IDispatcher Dispatcher { get; set; }
        [Inject] protected IState<ClientsState> State { get; set; } = null!;
        [Inject] private NavigationManager Nav { get; set; }

        [Parameter] public int ClientId { get; set; }

        private bool IsEditPage { get => ClientId > 0; }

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

        private void OnStateChanged(object? sender, ClientsState state)
            => InvokeAsync(StateHasChanged);

        private void InitPage()
        {
            if (IsEditPage)
            {
                Dispatcher.Dispatch(new ClientGetAction(ClientId));
            }

            return;
        }

        public void GotoList()
        {
            Nav.NavigateTo($"{Nav.BaseUri}clients");
        }

        public void SaveClient(Client client)
        {
            if (IsEditPage)
            {
                Dispatcher.Dispatch(new ClientEditAction(ClientId, client));
            }
            else
            {
                Dispatcher.Dispatch(new ClientCreateAction(client));
            }    
            /*try
            {
                string message = string.Empty;
                if (IsEditPage)
                {
                    *//*var(_client, _message) = await ClientsService.UpdateClient(Id, client);
                    Client = _client;
                    message = _message;*//*
                    Dispatcher.Dispatch(new ClientAddEditAction(client));
                    StateHasChanged();
                }
                else
                {
                    *//*var(_client, _message) = await ClientsService.CreateClient(client);
                    Client = _client;
                    message = _message;*//*
                    Dispatcher.Dispatch(new ClientAddEditAction(client));
                    *//*Nav.NavigateTo($"{Nav.BaseUri}clients/{Client.clientId}");
                    await Layout.ReloadClients();*//*
                }
                *//*await Layout.AddNotification(message, NotificationType.Success);*//*
            }
            catch (Exception ex)
            {
                *//*await Layout.AddNotification("Failed to save the client.", NotificationType.Error);
                Error.ProcessError(ex);*//*
            }*/
            /*IsProcessing = false;*/
        }

        public async Task DiscardClient()
        {
            /*if (IsEditPage)
            {
                var client = await ClientsService.GetClient(ClientId);
                ClientModel = AddEditClientCommand.FromClient(client);
            }
            else
            {
                ClientModel = new AddEditClientCommand();
            }*/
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
