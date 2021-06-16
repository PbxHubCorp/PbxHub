using System.Collections.Generic;
using System.Linq;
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

        [CascadingParameter]
        public List<User> Users { get; set; }

        [CascadingParameter]
        public List<AutoAttendant> AutoAttendants { get; set; }

        [Parameter]
        public EventCallback<DigitRoute> OnChangedDigitRoute { get; set; }

        [Inject]
        public IDialogService DialogService { get; set; }

        private async Task ShowRoutingDlg(DigitRoute routing)
        {
            var parameters = new DialogParameters { ["RoutingModel"] = routing, ["DestinationTypes"] = DestinationTypes, ["Users"] = Users, ["AutoAttendants"] = AutoAttendants };
            var dialog = DialogService.Show<RoutingEditDlg>(null, parameters);
            var result = await dialog.Result;
            if (!result.Cancelled)
            {
                routing = (DigitRoute)result.Data;
                await OnChangedDigitRoute.InvokeAsync(routing);
            }
        }
    }
}
