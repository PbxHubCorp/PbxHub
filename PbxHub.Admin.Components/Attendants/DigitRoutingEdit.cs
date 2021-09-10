using Microsoft.AspNetCore.Components;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using MudBlazor;
using PbxHub.Common;

namespace PbxHub.Admin.Components.Attendants
{
    public partial class DigitRoutingEdit
    {
        [Parameter]
        public DigitRoute RoutingModel { get; set; }

        [Parameter]
        public List<DestinationType> DestinationTypes { get; set; }

        [Parameter]
        public List<User> Users { get; set; }

        [Parameter]
        public List<AutoAttendant> AutoAttendants { get; set; }

        [Parameter]
        public List<CallFlow> CallFlows { get; set; }

        private string DestinationTypeName { get; set; }
        private string DestinationName { get; set; }
        private string TransferMessage { get; set; }

        protected override void OnParametersSet()
        {
            DestinationTypeName = RoutingModel.destinationType;
            DestinationName = RoutingModel.destinationName;
            TransferMessage = RoutingModel.transferMessage;
            base.OnParametersSet();
        }
    }
}
