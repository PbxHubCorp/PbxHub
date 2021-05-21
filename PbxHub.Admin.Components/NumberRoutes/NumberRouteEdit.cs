using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using MudBlazor;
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
        public List<CallerIdPool> CallerIdPools { get; set; }

        [Parameter]
        public EventCallback<NumberRoute> OnSaveNumberRoute { get; set; }

        [Parameter]
        public EventCallback OnDiscardNumberRoute { get; set; }

        private MudForm form { get; set; }
        private bool ValidSuccess { get; set; }

        private async Task OnSaveHandler()
        {
            form.Validate();
            if (ValidSuccess)
            {
                DestinationType type = DestinationTypes.Find(x => x.name == NumberRouteModel.destinationType.name);
                NumberRouteModel.destinationType = type;
                CallerIdPool callerIdPool = CallerIdPools.Find(x => x.poolName == NumberRouteModel.callerIdPoolName);
                NumberRouteModel.callerIdPool = callerIdPool;
                await OnSaveNumberRoute.InvokeAsync(NumberRouteModel);
            }            
        }

        private async Task OnDiscardHandler()
        {
            await OnDiscardNumberRoute.InvokeAsync();
        }

        private void OnDestinationTypeChanged(string value)
        {
            
        }
    }
}
