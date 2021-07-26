using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using MudBlazor;
using PbxHub.Admin.Components.PopUpBoxes;
using PbxHub.Common;

namespace PbxHub.Admin.Components.NumberRoutes
{
    public partial class NumberRouteEdit
    {
        [Parameter]
        public NumberRoute NumberRouteModel { get; set; }

        [Parameter]
        public List<DestinationType> DestinationTypes { get; set; }

        [Parameter]
        public List<User> Users { get; set; }

        [Parameter]
        public List<AutoAttendant> AutoAttendants { get; set; }

        [Parameter]
        public List<CallFlow> CallFlows { get; set; }

        [Parameter]
        public List<CallerIdPool> CallerIdPools { get; set; }

        [Parameter]
        public List<PhoneNumber> EligibleNumbers { get; set; }

        [Parameter]
        public EventCallback<NumberRoute> OnSaveNumberRoute { get; set; }

        [Parameter]
        public EventCallback OnDiscardNumberRoute { get; set; }

        [Inject]
        public IDialogService DialogService { get; set; }

        private MudForm form { get; set; }
        private bool ValidSuccess { get; set; }

        private async Task ShowNumberListDlg()
        {
            PhoneNumber selPhoneNumber = EligibleNumbers.Find(x => x.phoneNumber1 == NumberRouteModel.phoneNumber);
            var parameters = new DialogParameters { ["PhoneNumbers"] = EligibleNumbers, ["SelectedNumber"] = selPhoneNumber };
            var dialog = DialogService.Show<PhoneNumberListDlg>(null, parameters);
            var result = await dialog.Result;
            if (!result.Cancelled && NumberRouteModel != null)
            {
                PhoneNumber number = (PhoneNumber)result.Data;
                if (number != null)
                {
                    NumberRouteModel.phoneNumber = number.phoneNumber1;
                }
            }
        }

        private async Task ShowCallerIdPoolListDlg()
        {
            CallerIdPool selCallerIdPool = NumberRouteModel.callerIdPool;
            var parameters = new DialogParameters { ["CallerIdPools"] = CallerIdPools, ["SelectedCallerIdPool"] = selCallerIdPool };
            var dialog = DialogService.Show<CallerIdPoolListDlg>(null, parameters);
            var result = await dialog.Result;
            if (!result.Cancelled && NumberRouteModel != null)
            {
                NumberRouteModel.callerIdPool = (CallerIdPool)result.Data;
            }
        }

        private void SetDestinationName()
        {
            DestinationType type = DestinationTypes.Find(x => x.name == NumberRouteModel.destinationTypeName);
            NumberRouteModel.destination.type = type;
            if (type.name.ToLower() == "unnasigned")
            {
                NumberRouteModel.destination.id = 0;
                NumberRouteModel.destination.name = null;
            }
            if (type.name.ToLower() == "user")
            {
                if (NumberRouteModel.userFirstName == "None")
                {
                    User user = Users.Find(x => x.fullName == NumberRouteModel.destinationName);
                    NumberRouteModel.destination.id = user.userId;
                    NumberRouteModel.destination.name = user.fullName;
                }
                else
                {
                    NumberRouteModel.destination.id = 0;
                    NumberRouteModel.destination.name = null;
                    NumberRouteModel.destination.type = null;
                }
            }
            if (type.name.ToLower() == "autoattendant")
            {
                AutoAttendant autoAttendant = AutoAttendants.Find(x => x.planName == NumberRouteModel.destinationName);
                NumberRouteModel.destination.id = autoAttendant.id;
                NumberRouteModel.destination.name = autoAttendant.planName;
            }
            if (type.name.ToLower() == "callflow")
            {
                CallFlow callFlow = CallFlows.Find(x => x.name == NumberRouteModel.destinationName);
                NumberRouteModel.destination.id = callFlow.id;
                NumberRouteModel.destination.name = callFlow.name;
            }
        }

        private void SetUserFirst()
        {
            if (NumberRouteModel.userFirstName == "None")
            {
                NumberRouteModel.userFirst.id = 0;
                NumberRouteModel.userFirst.firstName = null;
                NumberRouteModel.userFirst.lastName = null;
            }
            else
            {
                User userFirst = Users.Find(x => x.fullName == NumberRouteModel.userFirstName);
                NumberRouteModel.userFirst.id = userFirst.userId;
                NumberRouteModel.userFirst.firstName = userFirst.firstName;
                NumberRouteModel.userFirst.lastName = userFirst.lastName;
            }
        }

        private async Task OnSaveHandler()
        {
            form.Validate();
            if (ValidSuccess)
            {
                SetUserFirst();
                SetDestinationName();
                CallerIdPool callerIdPool = CallerIdPools.Find(x => x.poolName == NumberRouteModel.callerIdPoolName);
                NumberRouteModel.callerIdPool = callerIdPool;
                await OnSaveNumberRoute.InvokeAsync(NumberRouteModel);
            }
        }

        private async Task OnDiscardHandler()
        {
            await OnDiscardNumberRoute.InvokeAsync();
        }

        private void ChangedUserFirst(string value)
        {
            NumberRouteModel.destinationTypeName = "Unnasigned";
            NumberRouteModel.userFirstName = value;
        }
    }
}