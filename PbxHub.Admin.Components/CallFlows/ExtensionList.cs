using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using MudBlazor;
using PbxHub.Common;

namespace PbxHub.Admin.Components.CallFlows
{
    public partial class ExtensionList
    {
        [Parameter]
        public List<Extension> Extensions { get; set; }

        [Parameter]
        public EventCallback<int> OnDeleteExtension { get; set; }

        private MudMessageBox MBox { get; set; }
        private Extension SelectedExtesion { get; set; }

        private async Task DeleteExtension(int id)
        {
            SelectedExtesion = Extensions.Find(x => x.id == id);
            bool? result = await MBox.Show();
            if (result != null)
            {
                await OnDeleteExtension.InvokeAsync(id);
            }
        }
    }
}
