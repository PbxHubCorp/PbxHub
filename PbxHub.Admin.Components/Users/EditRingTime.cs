using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace PbxHub.Admin.Components.Users
{
    public partial class EditRingTime
    {
        [Parameter]
        public int RingTime { get; set; }

        private MudForm form { get; set; }
        private bool ValidSuccess { get; set; }

        public bool Validate()
        {
            form.Validate();
            return ValidSuccess;
        }

        public int OnSubmit()
        {
            return RingTime;
        }
    }
}
