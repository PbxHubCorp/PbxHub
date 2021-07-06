using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using MudBlazor;
using PbxHub.Common;

namespace PbxHub.Admin.Components.CallFlows
{
    public partial class NewStepDlg
    {
        [Parameter]
        public Step StepModel { get; set; }

        [Parameter]
        public List<Extension> Extensions { get; set; }

        [Parameter]
        public List<DestinationType> DestinationTypes { get; set; }

        [Parameter]
        public List<User> VoicemailUsers { get; set; }

        [CascadingParameter]
        public MudDialogInstance MudDialog { get; set; }
                
        private string Destination { get; set; }
        private MudForm form { get; set; }
        private bool ValidSuccess { get; set; }

        private void OnSubmitHandler()
        {
            form.Validate();
            if (ValidSuccess == false)
            {
                return;
            }            

            if (StepModel.applicationName == CallFlowApplication.NoOp.ToString())
            {
                StepModel.application = CallFlowApplication.NoOp;
                StepModel.destination = null;                
            }

            if (StepModel.applicationName == CallFlowApplication.Destination.ToString())
            {
                StepModel.application = CallFlowApplication.Destination;
                if (StepModel.destination == null)
                {
                    StepModel.destination = new Destination();
                }

                StepModel.destination.type = DestinationTypes.Find(type => type.name == StepModel.destinationTypeName);
                
                if (StepModel.destinationTypeName.ToLower() == "user" || StepModel.destinationTypeName.ToLower() == "voicemail")
                {
                    User user = VoicemailUsers.Find(x => x.fullName == StepModel.destinationName);
                    StepModel.destination.id = user.userId;
                    StepModel.destination.name = user.fullName;
                }
            }

            if (StepModel.applicationName == CallFlowApplication.TimeCheck.ToString())
            {
                StepModel.application = CallFlowApplication.TimeCheck;
                StepModel.destination = null;
            }

            MudDialog.Close(DialogResult.Ok<Step>(StepModel));
        }

        private void OnCancelHandler()
        {
            MudDialog.Cancel();
        }

        private string ValidateStepNumber(int stepNumber)
        {
            if (stepNumber < 1)
            {
                return "The step number cannot be zero.";
            }
            return null;
        }
    }
}
