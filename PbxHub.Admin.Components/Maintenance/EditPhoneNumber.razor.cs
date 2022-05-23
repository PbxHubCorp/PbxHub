using Microsoft.AspNetCore.Components;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MudBlazor;
using PbxHub.Common.Clients;
using PbxHub.Common.NumberRoutes;
using PbxHub.Common.ToolTip;

namespace PbxHub.Admin.Components.Maintenance
{
    public partial class EditPhoneNumber
    {
        [Parameter] public RootPhoneNumber RootPhoneNumber { get; set; }

        [Parameter] public bool IsEdit { get; set; }

        [Parameter] public List<Client> Clients { get; set; }

        [Parameter] public List<ToolTip> ToolTips { get; set; }

        private long PhoneNumber { get; set; } = 11111111111;
        private int ClientId { get; set; }
        private string ClientName { get; set; }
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

        public bool Validate()
        {
            form.Validate();
            return ValidSuccess;
        }

        public PhoneNumber OnSubmit()
        {
            Client client = Clients.Find(x => x.clientName == ClientName);

            if (client is null)
            {
                return null;
            }

            if (IsEdit)
            {
                RootPhoneNumber.phoneNumber.clientId = client.clientId;
                return RootPhoneNumber.phoneNumber;
            }
            else
            {
                PhoneNumber phoneNumber = new PhoneNumber
                {
                    clientId = client.clientId,
                    phoneNumber1 = PhoneNumber,
                    entryDate = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ")
                };

                return phoneNumber;
            }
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
