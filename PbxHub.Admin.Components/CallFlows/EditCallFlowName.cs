using Microsoft.AspNetCore.Components;
using System.Collections.Generic;
using MudBlazor;
using PbxHub.Common;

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
        private string CallFlowName { get; set; }
        private string TimeZoneName { get; set; }

        protected override void OnParametersSet()
        {
            CallFlowName = CallFlowModel.name;
            TimeZoneName = CallFlowModel.timeZoneName;
            base.OnParametersSet();
        }

        public CallFlow OnSubmitHandler()
        {
            form.Validate();
            if (ValidSuccess)
            {
                CallFlowModel.name = CallFlowName;
                PbxTimeZone timeZone = PbxTimeZones.Find(x => x.standardName == TimeZoneName);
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
