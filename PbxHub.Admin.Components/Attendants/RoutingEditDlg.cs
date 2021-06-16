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

        [CascadingParameter]
        public MudDialogInstance MudDialog { get; set; }
                
        private void OnCancelHandler()
        {
            MudDialog.Cancel();
        }

        private void OnSubmitHandler()
        {
            MudDialog.Close(DialogResult.Ok<DigitRoute>(RoutingModel));
        }
    }
}
