using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using MudBlazor;
using PbxHub.Common;

namespace PbxHub.Admin.Components.CallFlows
{
    public partial class EditCallFlowNameDlg
    {
        [Parameter]
        public CallFlow CallFlowModel { get; set; }

        [Parameter]
        public List<PbxTimeZone> PbxTimeZones { get; set; }

        [CascadingParameter]
        public MudDialogInstance MudDialog { get; set; }

        private MudForm form { get; set; }
        private bool ValidSuccess { get; set; }

        private void OnSubmitHandler()
        {
            form.Validate();
            if (ValidSuccess)
            {
                PbxTimeZone timeZone = PbxTimeZones.Find(x => x.standardName == CallFlowModel.timeZoneName);
                CallFlowModel.timeZone = timeZone;
                MudDialog.Close(DialogResult.Ok<CallFlow>(CallFlowModel));
            }
        }

        private void OnCancelHandler()
        {
            MudDialog.Cancel();
        }
    }
}
