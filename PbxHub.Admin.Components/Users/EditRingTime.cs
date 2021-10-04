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

        public int OnSubmit()
        {
            form.Validate();
            if (ValidSuccess)
            {
                return RingTime;
            }
            else
            {
                return 0;
            }
        }
    }
}
