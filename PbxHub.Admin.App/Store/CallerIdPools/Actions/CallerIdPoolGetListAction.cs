using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PbxHub.Common.CallerIdPools;

namespace PbxHub.Admin.App.Store.CallerIdPools.Actions
{
    public record CallerIdPoolGetListAction(int ClientId)
    {
        public record Success(List<CallerIdPool> CallerIdPools);
        public record Failure(string ErrorMessage);
    }
}
