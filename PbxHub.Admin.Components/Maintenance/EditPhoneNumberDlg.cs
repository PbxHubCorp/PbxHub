using Microsoft.AspNetCore.Components;
using System;
using System.Collections.Generic;
using MudBlazor;
using PbxHub.Common;
using System.Threading.Tasks;

namespace PbxHub.Admin.Components.Maintenance
{
    public partial class EditPhoneNumberDlg
    {
        [Parameter]
        public RootPhoneNumber RootPhoneNumber { get; set; }

        [Parameter]
        public bool IsEdit { get; set; }

        [Parameter]
        public List<Client> Clients { get; set; }

        [CascadingParameter]
        public MudDialogInstance MudDialog { get; set; }

        private long PhoneNumber { get; set; }
        private string ClientName { get; set; }
        private int ClientId { get; set; }
        private MudForm form { get; set; }
        private bool ValidSuccess { get; set; }

        protected override Task OnParametersSetAsync()
        {
            if (RootPhoneNumber != null)
            {
                ClientName = RootPhoneNumber.clientName;

                if (RootPhoneNumber.phoneNumber != null)
                {
                    PhoneNumber = RootPhoneNumber.phoneNumber.phoneNumber1;
                    ClientId = RootPhoneNumber.phoneNumber.clientId;
                }
            }
            return base.OnParametersSetAsync();
        }

        private void OnSubmitHandler()
        {
            form.Validate();
            if (ValidSuccess)
            {
                Client client = Clients.Find(x => x.clientName == ClientName);

                if (IsEdit)
                {
                    RootPhoneNumber.phoneNumber.clientId = client.clientId;
                    MudDialog.Close(DialogResult.Ok<PhoneNumber>(RootPhoneNumber.phoneNumber));
                }
                else
                {
                    PhoneNumber phoneNumber = new PhoneNumber
                    {
                        clientId = client.clientId,
                        phoneNumber1 = PhoneNumber,
                        entryDate = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss.fffZ")
                    };

                    MudDialog.Close(DialogResult.Ok<PhoneNumber>(phoneNumber));
                }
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
