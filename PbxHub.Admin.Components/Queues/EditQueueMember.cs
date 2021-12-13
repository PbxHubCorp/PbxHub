using Microsoft.AspNetCore.Components;
using System.Collections.Generic;
using MudBlazor;
using PbxHub.Common.ToolTip;

namespace PbxHub.Admin.Components.Queues
{
    public partial class EditQueueMember
    {
        [Parameter]
        public int MemberPriority { get; set; }

        [Parameter]
        public List<ToolTip> ToolTips { get; set; }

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
