using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Fluxor;

namespace PbxHub.Admin.App.Store.CallerIdPools
{
    public class CallerIdPoolsFeature : Feature<CallerIdPoolsState>
    {
        public override string GetName() => "CallerIdPools";

        protected override CallerIdPoolsState GetInitialState() => new(default, new());
    }
}
