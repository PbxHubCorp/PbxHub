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

        [CascadingParameter]
        public MudDialogInstance MudDialog { get; set; }

        [Inject]
        public IDialogService DialogService { get; set; }

        private void OnClickHandler(string button)
        {
            if (button == "Cancel")
            {
                MudDialog.Cancel();
            }
        }

        private async Task ShowDestinationListDlg()
        {
            var parameters = new DialogParameters { ["DestinationTypes"] = DestinationTypes };
            var dialog = DialogService.Show<DestinationListDlg>(null, parameters);
            var result = await dialog.Result;
            if (!result.Cancelled)
            {
                HashSet<Destination> data = (HashSet<Destination>)result.Data;
            }

        }
    }
}
