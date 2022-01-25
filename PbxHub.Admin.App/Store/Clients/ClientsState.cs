using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PbxHub.Common.Clients;

namespace PbxHub.Admin.App.Store.Clients
{
    public record ClientsState(
        List<Client> Clients,
        Client CurClient,
        int ClientId = 0,
        bool IsLoading = false
    );
}
