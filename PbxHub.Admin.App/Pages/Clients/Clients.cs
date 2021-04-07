using PbxHub.Admin.App.Pages.Components.ClientInfo;
using System;
using System.Threading.Tasks;
using PbxHub.Admin.App.Services;
using PbxHub.Admin.App.Models;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Components;

namespace PbxHub.Admin.App.Pages.Clients
{
    public partial class Clients
    {
        protected ClientInfo _clientinfo { get; set; }

        [Inject]
        public IClientService ClientService { get; set; }

        public IEnumerable<Client> clients { get; set; } = new List<Client>();

        protected override async Task OnInitializedAsync()
        {
            clients = (await ClientService.GetAll()).ToList();
            Console.WriteLine("My debug output.");

        }


        protected void ShowClientInfo()
        {
            _clientinfo.Show();
        }
    }
}
