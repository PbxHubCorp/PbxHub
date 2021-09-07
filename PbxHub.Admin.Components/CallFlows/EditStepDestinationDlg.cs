using Microsoft.AspNetCore.Components;
using System.Collections.Generic;
using MudBlazor;
using PbxHub.Common;

namespace PbxHub.Admin.Components.CallFlows
{
    public partial class EditStepDestinationDlg
    {
        [Parameter]
        public string Title { get; set; }

        [Parameter]
        public Step StepModel { get; set; }

        [Parameter]
        public List<DestinationType> DestinationTypes { get; set; }

        [Parameter]
        public List<User> VoicemailUsers { get; set; } = new List<User>();

        [Parameter]
        public List<AutoAttendant> AutoAttendants { get; set; } = new List<AutoAttendant>();

        [Parameter]
        public List<CallFlow> CallFlows { get; set; } = new List<CallFlow>();

        [Parameter]
        public List<Queue> Queues { get; set; } = new List<Queue>();

        [CascadingParameter]
        public MudDialogInstance MudDialog { get; set; }

        private MudForm form { get; set; }
        private bool ValidSuccess { get; set; }

        private string DestinationTypeName { get; set; }
        private string DestinationName { get; set; }
        private string Description { get; set; }

        protected override void OnParametersSet()
        {
            DestinationTypeName = StepModel.destinationTypeName;
            DestinationName = StepModel.destinationName;
            Description = StepModel.description;
            base.OnParametersSet();
        }

        private void OnSubmitHandler()
        {
            form.Validate();
            if (ValidSuccess == false)
            {
                return;
            }

            StepModel.application = CallFlowApplication.Destination;
            StepModel.description = Description;

            if (StepModel.destination == null)
            {
                StepModel.destination = new Destination();
            }

            StepModel.destination.type = DestinationTypes.Find(type => type.name == DestinationTypeName);

            if (DestinationTypeName.ToLower() == "user" || DestinationTypeName.ToLower() == "voicemail")
            {
                User user = VoicemailUsers.Find(x => x.fullName == DestinationName);
                StepModel.destination.id = user.userId;
                StepModel.destination.name = user.fullName;
            }
            if (DestinationTypeName.ToLower() == "autoattendant")
            {
                AutoAttendant autoAttendant = AutoAttendants.Find(x => x.planName == DestinationName);
                StepModel.destination.id = autoAttendant.id;
                StepModel.destination.name = autoAttendant.planName;
            }
            if (DestinationTypeName.ToLower() == "callflow")
            {
                CallFlow callFlow = CallFlows.Find(x => x.name == DestinationName);
                StepModel.destination.id = callFlow.id;
                StepModel.destination.name = callFlow.name;
            }
            if (DestinationTypeName.ToLower() == "queue")
            {
                Queue queue = Queues.Find(x => x.queueName == DestinationName);
                StepModel.destination.id = queue.queueId;
                StepModel.destination.name = queue.queueName;
            }
            
            MudDialog.Close(DialogResult.Ok<Step>(StepModel));
        }

        private void OnCancelHandler()
        {
            MudDialog.Cancel();
        }
    }
}