using Microsoft.AspNetCore.Components;
using System.Collections.Generic;
using System.Threading.Tasks;
using MudBlazor;
using PbxHub.Common.NumberRoutes;
using PbxHub.Common.Shared;
using PbxHub.Common.ToolTip;

namespace PbxHub.Admin.Components.NumberRoutes
{
    public partial class NumberRouteEdit
    {
        [Parameter]
        public NumberRoute NumberRouteModel { get; set; }

        [Parameter]
        public List<DestinationType> DestinationTypes { get; set; }

        [Parameter]
        public EventCallback OnSelectNumber { get; set; }

        [Parameter]
        public EventCallback OnSelectCallerIdPool { get; set; }

        [Parameter]
        public EventCallback OnSelectFirstUser { get; set; }

        [Parameter]
        public EventCallback OnSelectUser { get; set; }

        [Parameter]
        public EventCallback OnSelectAutoAttendant { get; set; }

        [Parameter]
        public EventCallback OnSelectCallFlow { get; set; }

        [Parameter]
        public EventCallback<NumberRoute> OnSaveNumberRoute { get; set; }

        [Parameter]
        public EventCallback OnDiscardNumberRoute { get; set; }
        
        [Parameter]
        public List<ToolTip> ToolTips { get; set; }

        private MudForm form { get; set; }
        private bool ValidSuccess { get; set; }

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

        private async Task OnSelectNumberHandler()
        {
            await OnSelectNumber.InvokeAsync();
        }

        private async Task OnSelectCallerIdPoolHandler()
        {
            await OnSelectCallerIdPool.InvokeAsync();
        }

        private async Task OnSelectFirstUserHandler()
        {
            await OnSelectFirstUser.InvokeAsync();
        }

        private async Task OnSelectDestinationHandler()
        {
            if (NumberRouteModel.destinationTypeName.ToLower() == "user")
            {
                await OnSelectUser.InvokeAsync();
            }
            else if (NumberRouteModel.destinationTypeName.ToLower() == "autoattendant")
            {
                await OnSelectAutoAttendant.InvokeAsync();
            }
            else if (NumberRouteModel.destinationTypeName.ToLower() == "callflow")
            {
                await OnSelectCallFlow.InvokeAsync();
            }
        }

        private async Task OnSaveHandler()
        {
            await form.Validate();
            if (ValidSuccess)
            {
                await OnSaveNumberRoute.InvokeAsync(NumberRouteModel);
            }
        }

        private async Task OnDiscardHandler()
        {
            await OnDiscardNumberRoute.InvokeAsync();
        }

        private void OnTypeChangedHandler(string value)
        {
            NumberRouteModel.destinationTypeName = value;
            DestinationType type = DestinationTypes.Find(x => x.name.ToLower() == value.ToLower());
            NumberRouteModel.destination.type = type;
        }
    }
}