using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using MudBlazor;
using PbxHub.Admin.Components.PopUpBoxes;
using PbxHub.Common;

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

        private async Task OnSubmitHandler()
        {
            form.Validate();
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
