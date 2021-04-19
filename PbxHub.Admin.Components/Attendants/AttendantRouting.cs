using System.Collections.Generic;
using Microsoft.AspNetCore.Components;
using PbxHub.Common;

namespace PbxHub.Admin.Components.Attendants
{
    public partial class AttendantRouting : ComponentBase
    {
        [Parameter]
        public IEnumerable<Routing> Routings { get; set; } = new List<Routing>();
        private RoutingEditDlg routingEditDlg { get; set; }
        private Routing model { get; set; }

        private void ShowRoutingDlg(Routing routing)
        {
            model = routing;
            StateHasChanged();
            routingEditDlg.Show();
        }
    }
}
