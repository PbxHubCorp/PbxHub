using System.Collections.Generic;
using Microsoft.AspNetCore.Components;
using PbxHub.Common;

namespace PbxHub.Admin.Components.Attendants
{
    public partial class AttendantRouting
    {
        [Parameter]
        public IEnumerable<DigitRoute> DigitRoutes { get; set; } = new List<DigitRoute>();

        [Parameter]
        public IEnumerable<DestinationType> DestinationTypes { get; set; } = new List<DestinationType>();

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
