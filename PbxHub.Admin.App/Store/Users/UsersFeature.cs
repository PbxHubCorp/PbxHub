using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Fluxor;

namespace PbxHub.Admin.App.Store.Users
{
    public class UsersFeature : Feature<UsersState>
    {
        public override string GetName() => "Users";

        protected override UsersState GetInitialState() => new(default, new());
    }
}
