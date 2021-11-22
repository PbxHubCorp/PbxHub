using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace PbxHub.Admin.Components.Queues
{
    public partial class EditQueueMember
    {
        [Parameter]
        public int MemberPriority { get; set; }

        private MudForm form { get; set; }
        private bool ValidSuccess { get; set; }

        public bool Validate()
        {
            form.Validate();
            return ValidSuccess;
        }

        public int OnSubmit()
        {
            return MemberPriority;
        }

        private string ValidatePriority(int priority)
        {
            if (priority < 1 || priority > 100)
            {
                return "Value for Priority must be between 1 and 100.";
            }
            return null;
        }
    }
}
