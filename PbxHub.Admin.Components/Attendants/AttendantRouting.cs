using System.Collections.Generic;
using Microsoft.AspNetCore.Components;
using PbxHub.Common;

namespace PbxHub.Admin.Components.Attendants
{
    public partial class AttendantRouting
    {
        [Parameter]
        public List<DigitRoute> DigitRoutes { get; set; }

        [Parameter]
        public List<DestinationType> DestinationTypes { get; set; }

        private RoutingEditDlg routingEditDlg { get; set; }

        private DigitRoute RoutingModel { get; set; }

        private void ShowRoutingDlg(DigitRoute routing)
        {
            RoutingModel = routing;
            StateHasChanged();
            routingEditDlg.Show();
        }
    }
}
