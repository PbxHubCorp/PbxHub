using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Fluxor;

namespace PbxHub.Admin.App.Store.Clients
{
    public class ClientsFeature : Feature<ClientsState>
    {
        public override string GetName() => "Clients";

        protected override ClientsState GetInitialState() => new(default, new());
    }
}
