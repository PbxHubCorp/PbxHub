using System.Collections.Generic;
using Microsoft.AspNetCore.Components;
using MudBlazor;
using PbxHub.Common;

namespace PbxHub.Admin.Components.CallFlows
{
    public partial class EditCallFlowDlg
    {
        [Parameter]
        public CallFlow CallFlowModel { get; set; }

        [Parameter]
        public List<PbxTimeZone> PbxTimeZones { get; set; }

        [CascadingParameter]
        public MudDialogInstance MudDialog { get; set; }

        private MudForm form { get; set; }
        private bool ValidSuccess { get; set; }
        private string CallFlowName { get; set; }
        private string TimeZoneName { get; set; }

        protected override void OnParametersSet()
        {
            CallFlowName = CallFlowModel.name;
            TimeZoneName = CallFlowModel.timeZoneName;
            base.OnParametersSet();
        }

        private void OnSubmitHandler()
        {
            form.Validate();
            if (ValidSuccess)
            {
                CallFlowModel.name = CallFlowName;
                PbxTimeZone timeZone = PbxTimeZones.Find(x => x.standardName == TimeZoneName);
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