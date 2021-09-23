using Microsoft.AspNetCore.Components;
using System;
using System.Threading.Tasks;
using MudBlazor;
using PbxHub.Common;

namespace PbxHub.Admin.Components.SoundFiles
{
    public partial class SoundFileEdit
    {
        [Parameter]
        public SoundFile SoundFileModel { get; set; }

        [Parameter]
        public AutoAttendant AutoAttendant { get; set; }

        [Parameter]
        public EventCallback OnSelectAutoAttendant { get; set; }

        [Parameter]
        public EventCallback<(int, GreetingType)> OnAssignToAutoAttendant { get; set; }

        private MudForm form { get; set; }
        private bool ValidSuccess { get; set; }
        private string AutoAttendantName { get; set; }
        private string GreetingTypeValue { get; set; }

        protected override Task OnParametersSetAsync()
        {
            if (AutoAttendant != null)
            {
                AutoAttendantName = AutoAttendant.planName;
            }

            return base.OnParametersSetAsync();
        }

        private async Task OnSelectAttendantHandler()
        {
            await OnSelectAutoAttendant.InvokeAsync();
        }

        private async Task OnAssignHandler()
        {
            form.Validate();
            if (ValidSuccess && AutoAttendant != null)
            {
                int id = AutoAttendant.id;
                GreetingType type = (GreetingType)Enum.Parse(typeof(GreetingType), GreetingTypeValue);
                await OnAssignToAutoAttendant.InvokeAsync((id, type));
            }
        }
    }
}
