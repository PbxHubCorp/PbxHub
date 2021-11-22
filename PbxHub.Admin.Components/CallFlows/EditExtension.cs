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

        public bool Validate()
        {
            form.Validate();
            return ValidSuccess;
        }

        public string OnSubmit()
        {
            return ExtensionName;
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
