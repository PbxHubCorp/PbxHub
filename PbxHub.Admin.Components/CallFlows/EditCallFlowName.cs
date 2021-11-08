using Microsoft.AspNetCore.Components;
using System.Collections.Generic;
using MudBlazor;
using PbxHub.Common.CallFlows;
using PbxHub.Common.Shared;

namespace PbxHub.Admin.Components.CallFlows
{
    public partial class EditCallFlowName
    {
        [Parameter]
        public CallFlow CallFlowModel { get; set; }

        [Parameter]
        public List<PbxTimeZone> PbxTimeZones { get; set; }

        private MudForm form { get; set; }
        private bool ValidSuccess { get; set; }

        public CallFlow OnSubmitHandler()
        {
            form.Validate();
            if (ValidSuccess)
            {
                PbxTimeZone timeZone = PbxTimeZones.Find(x => x.standardName == CallFlowModel.timeZoneName);
                CallFlowModel.timeZone = timeZone;
                return CallFlowModel;
            }
            else
            {
                return null;
            }
        }
    }
}
