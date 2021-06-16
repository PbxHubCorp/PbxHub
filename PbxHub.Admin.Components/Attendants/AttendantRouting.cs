using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using MudBlazor;
using PbxHub.Common;

namespace PbxHub.Admin.Components.Attendants
{
    public partial class AttendantRouting
    {
        [Parameter]
        public List<DigitRoute> DigitRoutes { get; set; }

        [CascadingParameter]
        public List<DestinationType> DestinationTypes { get; set; }

        [Inject]
        public IDialogService DialogService { get; set; }

        private async Task ShowRoutingDlg(DigitRoute routing)
        {
            DigitRoute routingModel = routing;
            var parameters = new DialogParameters { ["RoutingModel"] = routingModel, ["DestinationTypes"] = DestinationTypes };
            var dialog = DialogService.Show<RoutingEditDlg>(null, parameters);
            var result = await dialog.Result;
            if (!result.Cancelled)
            {
                _ = (DigitRoute)result.Data;
            }
        }
    }
}
