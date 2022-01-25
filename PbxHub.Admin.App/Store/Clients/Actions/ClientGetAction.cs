using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PbxHub.Common.Clients;

namespace PbxHub.Admin.App.Store.Clients.Actions
{
    public record ClientGetAction(int ClientId)
    {
        public record Success(Client Client);
        public record Failure(string ErrorMessage);
    }
}
