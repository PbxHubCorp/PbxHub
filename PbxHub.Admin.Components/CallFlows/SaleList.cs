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
    public partial class SaleList
    {
        [Parameter]
        public List<Sale> Sales { get; set; }

        [Parameter]
        public EventCallback<int> OnDeleteSale { get; set; }

        private MudMessageBox MBox { get; set; }
        private Sale SelectedSale { get; set; }

        private async Task DeleteSale(int id)
        {
            SelectedSale = Sales.Find(x => x.id == id);
            bool? result = await MBox.Show();
            if (result != null)
            {
                await OnDeleteSale.InvokeAsync(id);
            }
        }
    }
}
