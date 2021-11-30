using Microsoft.AspNetCore.Components;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MudBlazor;
using PbxHub.Common.BlockNumber;
using PbxHub.Common.ToolTip;

namespace PbxHub.Admin.Components.BlockNumbers
{
    public partial class BlockNumberEdit
    {
        [Parameter]
        public BlockNumber BlockNumberModel { get; set; }

        [Parameter]
        public bool IsEdit { get; set; }

        [Parameter]
        public EventCallback<BlockNumber> OnSaveBlockNumber { get; set; }

        [Parameter]
        public EventCallback OnDiscardBlockNumber { get; set; }

        [Parameter]
        public List<ToolTip> ToolTips { get; set; }

        private MudForm form { get; set; }
        private bool ValidSuccess { get; set; }
        private DateTime? ExpirationDate { get; set; }

        protected override void OnParametersSet()
        {
            if (BlockNumberModel != null)
            {
                if (BlockNumberModel.expiration == null)
                {
                    ExpirationDate = null;
                }
                else
                {
                    DateTime expiration;
                    DateTime.TryParse(BlockNumberModel.expiration, out expiration);
                    ExpirationDate = expiration;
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
                if (ExpirationDate != null)
                {
                    BlockNumberModel.expiration = ExpirationDate.Value.ToString("yyyy-MM-ddTHH:mm:ss");
                }
                await OnSaveBlockNumber.InvokeAsync(BlockNumberModel);
            }
        }

        private async Task OnDiscardHandler()
        {
            await OnDiscardBlockNumber.InvokeAsync();
        }

    }
}
