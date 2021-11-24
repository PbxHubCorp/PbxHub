using Microsoft.AspNetCore.Components;
using System;
using System.Threading.Tasks;
using MudBlazor;
using PbxHub.Common.AutoAttendant;
using PbxHub.Common.Shared;
using PbxHub.Common.Sounds;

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

        [Parameter]
        public EventCallback<string> OnPlaySound { get; set; }

        [Parameter]
        public EventCallback OnPauseSound { get; set; }

        private MudForm form { get; set; }
        private bool ValidSuccess { get; set; }
        private string AutoAttendantName { get; set; }
        private string GreetingTypeValue { get; set; }
        private bool PlayStatus { get; set; }
        private string SoundIcon = Icons.Material.Outlined.PlayArrow;

        protected override Task OnParametersSetAsync()
        {
            if (AutoAttendant != null)
            {
                AutoAttendantName = AutoAttendant.planName;
            }

            return base.OnParametersSetAsync();
        }

        private async Task OnPlaySoundHandler()
        {
            if (PlayStatus)
            {
                PlayStatus = false;
                SoundIcon = Icons.Material.Outlined.Stop;
                await OnPlaySound.InvokeAsync(SoundFileModel.soundId);
            }
            else
            {
                PlayStatus = true;
                SoundIcon = Icons.Material.Outlined.PlayArrow;
                await OnPauseSound.InvokeAsync();
            }
        }

        private async Task OnSelectAttendantHandler()
        {
            await OnSelectAutoAttendant.InvokeAsync();
        }

        private async Task OnAssignHandler()
        {
            await form.Validate();
            if (ValidSuccess && AutoAttendant != null)
            {
                int id = AutoAttendant.id;
                GreetingType type = (GreetingType)Enum.Parse(typeof(GreetingType), GreetingTypeValue);
                await OnAssignToAutoAttendant.InvokeAsync((id, type));
            }
        }
    }
}
