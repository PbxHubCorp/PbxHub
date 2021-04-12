using System;
using System.Threading.Tasks;
using PbxHub.Admin.App.Services;
using PbxHub.Admin.App.Models;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Components;

namespace PbxHub.Admin.App.Pages.Clients
{
    public partial class Users
    {

        [Parameter]
        public int Id { get; set; }

        [Inject]
        public IClientService ClientService { get; set; }

        public IEnumerable<Models.User> users { get; set; } = new List<Models.User>();

        protected override async Task OnInitializedAsync()
        {
            users = await ClientService.GetUsersByClientId(Id);
            Console.WriteLine("My debug output.");

        }

    }
}
