using System.Collections.Generic;
using Microsoft.AspNetCore.Components;
using MudBlazor;
using PbxHub.Common.ToolTip;

namespace PbxHub.Admin.Components.CallFlows
{
    public partial class EditExtension
    {
        [Parameter]
        public string ExtensionName { get; set; }

        [Parameter]
        public List<ToolTip> ToolTips { get; set; }

        private MudForm form { get; set; }
        private bool ValidSuccess { get; set; }

        public bool Validate()
        {
            form.Validate();
            return ValidSuccess;
        }

        public string OnSubmit()
        {
            return ExtensionName;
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

        private string ValidateExtensionName(string extensionName)
        {
            if (extensionName != null && extensionName.Contains(' '))
            {
                return "Extension name couldn't contain the spaces.";
            }
            return null;
        }
    }
}
