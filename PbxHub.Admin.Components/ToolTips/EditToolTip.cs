using Microsoft.AspNetCore.Components;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MudBlazor;
using PbxHub.Common.ToolTip;

namespace PbxHub.Admin.Components.ToolTips
{
    public partial class EditToolTip
    {
        [Parameter]
        public ToolTip ToolTip { get; set; }

        private MudForm form { get; set; }
        private bool ValidSuccess { get; set; }

        protected override Task OnParametersSetAsync()
        {
            return base.OnParametersSetAsync();
        }

        public bool Validate()
        {
            form.Validate();
            return ValidSuccess;
        }

        public ToolTip OnSubmit()
        {
            return ToolTip;
        }
    }
}
