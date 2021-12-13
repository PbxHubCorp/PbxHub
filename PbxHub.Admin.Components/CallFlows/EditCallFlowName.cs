using Microsoft.AspNetCore.Components;
using System.Collections.Generic;
using MudBlazor;
using PbxHub.Common.CallFlows;
using PbxHub.Common.Shared;
using PbxHub.Common.ToolTip;

namespace PbxHub.Admin.Components.CallFlows
{
    public partial class EditCallFlowName
    {
        [Parameter]
        public CallFlow CallFlowModel { get; set; }

        [Parameter]
        public List<PbxTimeZone> PbxTimeZones { get; set; }

        [Parameter]
        public List<ToolTip> ToolTips { get; set; }

        private MudForm form { get; set; }
        private bool ValidSuccess { get; set; }

        public bool Validate()
        {
            form.Validate();
            return ValidSuccess;
        }

        public CallFlow OnSubmitHandler()
        {
            PbxTimeZone timeZone = PbxTimeZones.Find(x => x.standardName == CallFlowModel.timeZoneName);
            CallFlowModel.timeZone = timeZone;
            return CallFlowModel;
        }

        private string GetToolTip(string name)
        {
            if (ToolTips == null)
            {
                return string.Empty;
            }

            var tooltip = ToolTips.Find(x => x.name.ToLower() == name.ToLower());

            if (tooltip == null)
            {
                return string.Empty;
            }
            else
            {
                return tooltip.description;
            }
        }
    }
}
