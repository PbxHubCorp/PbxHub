using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using MudBlazor;
using PbxHub.Common;

namespace PbxHub.Admin.Components.CallFlows
{
    public partial class EditExtensionDlg
    {
        [Parameter]
        public string ExtensionName { get; set; }

        [CascadingParameter]
        public MudDialogInstance MudDialog { get; set; }

        private MudForm form { get; set; }
        private bool ValidSuccess { get; set; }

        private void OnSubmitHandler()
        {
            form.Validate();
            if (ValidSuccess)
            {
                MudDialog.Close(DialogResult.Ok<string>(ExtensionName));
            }
        }

        private void OnCancelHandler()
        {
            MudDialog.Cancel();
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
