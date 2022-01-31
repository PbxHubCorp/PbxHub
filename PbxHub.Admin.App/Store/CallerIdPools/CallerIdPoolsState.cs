using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PbxHub.Common.CallerIdPools;

namespace PbxHub.Admin.App.Store.CallerIdPools
{
    public record CallerIdPoolsState(
        List<CallerIdPool> CallerIdPools,
        int ClientId = 0,
        bool IsLoading = false
    );
}
