using Microsoft.AspNetCore.Components;
using System.Collections.Generic;
using PbxHub.Common.AutoAttendant;
using PbxHub.Common.CallFlows;
using PbxHub.Common.Shared;
using PbxHub.Common.Users;

namespace PbxHub.Admin.Components.AutoAttendants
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

        private void OnTypeChangedHandler(string value)
        {
            DestinationTypeName = value;
            RoutingModel.destinationType = value;
        }

        private void OnDestinationChangedHandler(string value)
        {
            DestinationName = value;
            RoutingModel.destinationName = value;
            
            if (DestinationTypeName.ToLower() == "user")
            {
                User user = Users.Find(x => x.fullName == value);
                RoutingModel.destinationId = user.userId;
            }
            else if (DestinationTypeName.ToLower() == "autoattendant")
            {
                AutoAttendant autoAttendant = AutoAttendants.Find(x => x.planName == value);
                RoutingModel.destinationId = autoAttendant.id;
            }
            else if (DestinationTypeName.ToLower() == "callflow")
            {
                CallFlow callFlow = CallFlows.Find(x => x.name == value);
                RoutingModel.destinationId = callFlow.id;
            }
            else
            {
                RoutingModel.destinationId = 0;
            }
        }

        private void OnTransferMessageChangedHandler(string value)
        {
            TransferMessage = value;
            RoutingModel.transferMessage = value;
        }
    }
}
