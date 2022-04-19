using Microsoft.AspNetCore.Components;
using System.Collections.Generic;
using System.Threading.Tasks;
using MudBlazor;
using PbxHub.Common.AutoAttendant;
using PbxHub.Common.CallFlows;
using PbxHub.Common.Shared;
using PbxHub.Common.Users;
using PbxHub.Common.ToolTip;
using PbxHub.Common.Clients;
using PbxHub.Common.Sounds;

namespace PbxHub.Admin.Components.AutoAttendants
{
    public partial class DigitRoutingEdit
    {
        [Parameter] public DigitRoute RoutingModel { get; set; }

        [Parameter] public List<DestinationType> DestinationTypes { get; set; }

        [Parameter] public List<User> Users { get; set; }

        [Parameter] public List<AutoAttendant> AutoAttendants { get; set; }

        [Parameter] public List<CallFlow> CallFlows { get; set; }

        [Parameter] public List<ToolTip> ToolTips { get; set; }

        private string DestinationTypeName { get; set; }
        private string DestinationName { get; set; }
        private string TransferMessage { get; set; }

        private MudForm form { get; set; }
        private bool ValidSuccess { get; set; }
        [Parameter] public Client Client { get; set; } = null!;

        public bool Validate()
        {
            form.Validate();
            return ValidSuccess;
        }

        public DigitRoute OnSubmitHandler()
        {
            RoutingModel.destinationType = DestinationTypeName;

            RoutingModel.destinationName = DestinationName;
            if (DestinationTypeName.ToLower() == "user")
            {
                User user = Users.Find(x => x.fullName == DestinationName);
                RoutingModel.destinationId = user.userId;
            }
            else if (DestinationTypeName.ToLower() == "autoattendant")
            {
                AutoAttendant autoAttendant = AutoAttendants.Find(x => x.planName == DestinationName);
                RoutingModel.destinationId = autoAttendant.id;
            }
            else if (DestinationTypeName.ToLower() == "callflow")
            {
                CallFlow callFlow = CallFlows.Find(x => x.name == DestinationName);
                RoutingModel.destinationId = callFlow.id;
            }
            else
            {
                RoutingModel.destinationId = 0;
            }

            RoutingModel.transferMessage = TransferMessage;

            return RoutingModel;
        }

        protected override void OnParametersSet()
        {
            DestinationTypeName = RoutingModel.destinationType;
            DestinationName = RoutingModel.destinationName;
            TransferMessage = RoutingModel.transferMessage;
            base.OnParametersSet();
        }

        private string GetToolTip(string name)
        {
            if (ToolTips == null)
            {
                return string.Empty;
            }

            var tooltip = ToolTips.Find(x => x.name.ToLower() == name.ToLower());

            if (tooltip == null)
            {
                return string.Empty;
            }
            else
            {
                return tooltip.description;
            }
        }

        private void OnTypeChangedHandler(string value)
        {
            DestinationTypeName = value;
        }

        private void OnDestinationChangedHandler(string value)
        {
            DestinationName = value;
        }

        private void OnTransferMessageChangedHandler(string value)
        {
            TransferMessage = value;
        }

        private void OnTtsChanged()
        {
            RoutingModel.TtsEnabled = !RoutingModel.TtsEnabled;
        }

        private async Task SetTransferSoundSoundHandler()
        {
            var parameters = new DialogParameters { ["ClientId"] = ClientId, ["CurrentSound"] = curSound != null ? curSound.soundId : null };
            var dialog = DialogService.Show<SelectSoundFileDlg>(null, parameters);
            var result = await dialog.Result;

            if (result.Cancelled)
            {
                return;
            }

            RoutingModel.TransferSound.soundFile = 
        }
    }
}
