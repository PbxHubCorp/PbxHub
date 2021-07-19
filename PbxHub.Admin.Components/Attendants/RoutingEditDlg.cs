using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using MudBlazor;
using PbxHub.Common;

namespace PbxHub.Admin.Components.Attendants
{
    public partial class RoutingEditDlg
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

        [CascadingParameter]
        public MudDialogInstance MudDialog { get; set; }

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

        private void OnCancelHandler()
        {
            MudDialog.Cancel();
        }

        private void OnSubmitHandler()
        {
            if (DestinationTypeName.ToLower() == "user")
            {
                User user = Users.Find(x => x.fullName == DestinationName);
                RoutingModel.destinationId = user.userId;
            }
            if (DestinationTypeName.ToLower() == "autoattendant")
            {
                AutoAttendant attendant = AutoAttendants.Find(x => x.planName == DestinationName);
                RoutingModel.destinationId = attendant.id;
            }
            if (DestinationTypeName.ToLower() == "callflow")
            {
                CallFlow callflow = CallFlows.Find(x => x.name == DestinationName);
                RoutingModel.destinationId = callflow.id;
            }
            RoutingModel.destinationType = DestinationTypeName;
            RoutingModel.destinationName = DestinationName;
            RoutingModel.transferMessage = TransferMessage;
            MudDialog.Close(DialogResult.Ok<DigitRoute>(RoutingModel));
        }
    }
}