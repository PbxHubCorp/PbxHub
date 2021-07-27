using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Components;
using MudBlazor;
using PbxHub.Common;

namespace PbxHub.Admin.Components.Maintenance
{
    public partial class NewPhoneNumberDlg
    {
        [Parameter]
        public long PhoneNumber { get; set; } = 11111111111;

        [Parameter]
        public List<Client> Clients { get; set; }

        [CascadingParameter]
        public MudDialogInstance MudDialog { get; set; }

        private string ClientName { get; set; }
        private MudForm form { get; set; }
        private bool ValidSuccess { get; set; }

        private void OnSubmitHandler()
        {
            form.Validate();
            if (ValidSuccess)
            {
                Client client = Clients.Find(x => x.clientName == ClientName);
                PhoneNumber phoneNumber = new PhoneNumber
                {
                    clientId = client.clientId,
                    phoneNumber1 = PhoneNumber,
                    entryDate = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss.fffZ")
                };
                MudDialog.Close(DialogResult.Ok<PhoneNumber>(phoneNumber));
            }
        }

        private void OnCancelHandler()
        {
            MudDialog.Cancel();
        }

        private string ValidatePhoneNumber(long phoneNumber)
        {
            if (phoneNumber.ToString().Length < 11 || phoneNumber.ToString().Substring(0, 1) != "1")
            {
                return "The phone number is invalid value!";
            }
            return null;
        }
    }
}
