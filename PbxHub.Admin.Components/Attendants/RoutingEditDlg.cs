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
                
        private void OnCancelHandler()
        {
            MudDialog.Cancel();
        }

        private void OnSubmitHandler()
        {
            if (RoutingModel.destinationType.ToLower() == "user")
            {
                User user = Users.Find(x => x.fullName == RoutingModel.destinationName);
                RoutingModel.destinationId = user.userId;
            }
            if (RoutingModel.destinationType.ToLower() == "autoattendant")
            {
                AutoAttendant attendant = AutoAttendants.Find(x => x.planName == RoutingModel.destinationName);
                RoutingModel.destinationId = attendant.id;
            }
            if (RoutingModel.destinationType.ToLower() == "callflow")
            {
                CallFlow callflow = CallFlows.Find(x => x.name == RoutingModel.destinationName);
                RoutingModel.destinationId = callflow.id;
            }
            MudDialog.Close(DialogResult.Ok<DigitRoute>(RoutingModel));
        }
    }
}