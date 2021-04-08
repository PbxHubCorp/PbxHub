using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using PbxHub.Admin.App.Services;
using PbxHub.Admin.App.Models;
using Microsoft.AspNetCore.Components;
using System.Linq;

namespace PbxHub.Admin.App.Pages.Components.ClientInfo
{
    public partial class ClientInfo
    {
        public string Version = "0.1";

        public bool ShowDialog { get; set; }

        public void Show()
        {
            ShowDialog = true;
            //StateHasChanged();
        }

        public void Close()
        {
            ShowDialog = false;
            //StateHasChanged();
        }

        private void OnClickHandler(string button)
        {

        }

        private EditClient model;
        private bool loading;
        
        [Parameter]
        public int Id { get; set; }

        [Inject]
        public IClientService ClientService { get; set; }

        protected override async Task OnInitializedAsync()
        {
            var client = await ClientService.GetById(Id);
            model = new EditClient(client);
        }

        private async void OnValidSubmit()
        {
            loading = true;
            try
            {
                await ClientService.Update(Id, model);
                /*NavigationManager.NavigateTo("users");*/
            }
            catch (Exception ex)
            {
                loading = false;
                StateHasChanged(); 
        }
        }
    }
}