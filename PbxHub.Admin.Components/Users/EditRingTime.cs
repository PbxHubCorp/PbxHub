using Microsoft.AspNetCore.Components;
using System.Collections.Generic;
using MudBlazor;
using PbxHub.Common.ToolTip;

namespace PbxHub.Admin.Components.Users
{
    public partial class EditRingTime
    {
        [Parameter]
        public int RingTime { get; set; }

        [Parameter]
        public List<ToolTip> ToolTips { get; set; } = new List<ToolTip>();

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
    }
}
