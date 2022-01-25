using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PbxHub.Common.Clients;

namespace PbxHub.Admin.App.Store.Clients.Actions
{
    public record ClientEditAction(int ClientId, Client Model)
    {
        public record Success(Client client);
        public record Failure(string ErrorMessage);
    }
}
