using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace PbxHub.Admin.Components.CallFlows
{
    public partial class EditExtension
    {
        [Parameter]
        public string ExtensionName { get; set; }

        private MudForm form { get; set; }
        private bool ValidSuccess { get; set; }

        public string OnSubmit()
        {
            form.Validate();
            if (ValidSuccess)
            {
                return ExtensionName;
            }
            else
            {
                return null;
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
