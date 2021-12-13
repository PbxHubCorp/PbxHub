using Microsoft.AspNetCore.Components;
using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using MudBlazor;
using PbxHub.Common.Auth;
using PbxHub.Common.Clients;
using PbxHub.Common.ToolTip;

namespace PbxHub.Admin.Components.Clients
{
    public partial class ClientEdit
    {
        [Parameter]
        public Client ClientModel { get; set; }

        [Parameter]
        public UserRole Permission { get; set; }

        [Parameter]
        public EventCallback<Client> OnSaveClient { get; set; }

        [Parameter]
        public EventCallback OnDiscardClient { get; set; }

        [Parameter]
        public List<ToolTip> ToolTips { get; set; }

        private MudForm form { get; set; }
        private bool ValidSuccess { get; set; }
        private DateTime ClientEntryDate { get; set; }

        private bool ReadOnly {
            get
            {
                return Permission == UserRole.CustomerAdmin;
            } 
        }

        protected override void OnParametersSet()
        {
            if (ClientModel != null)
            {
                if (ClientModel.entryDate == "0001-01-01T00:00:00" || ClientModel.entryDate == null)
                {
                    ClientEntryDate = DateTime.UtcNow;
                }
                else
                {
                    DateTime entryDate;
                    DateTime.TryParse(ClientModel.entryDate, out entryDate);
                    ClientEntryDate = entryDate;
                }
            }
            base.OnParametersSet();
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

        private async Task OnSubmitHandler()
        {
            await form.Validate();
            if (ValidSuccess)
            {
                ClientModel.entryDate = ClientEntryDate.ToString("yyyy-MM-ddTHH:mm:ss");
                await OnSaveClient.InvokeAsync(ClientModel);
            }
        }

        private async Task OnDiscardHandler()
        {
            await OnDiscardClient.InvokeAsync();
        }

        private string ValidateHistories(int value)
        {
            if (value >= 0 && value <= 365)
            {
                return null;
            }
            return "The history is value of 0~365!";
        }
    }
}