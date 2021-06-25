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

        [Inject]
        public IDialogService DialogService { get; set; }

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

        private async Task ShowNewStepDlg()
        {
            var dialog = DialogService.Show<NewStepDlg>(null);
            var result = await dialog.Result;
            if (!result.Cancelled)
            {
            }
        }

        private async Task ShowEditStepDlg(Sale sale)
        {
            if (sale.application.ToLower() == "queue")
            {
                var parameters = new DialogParameters { ["Title"] = $"Step {sale.step} {sale.extension}", ["Sale"] = sale };
                var dialog = DialogService.Show<EditStepQueueDlg>(null, parameters);
                var result = await dialog.Result;
                if (!result.Cancelled)
                {

                }
            }
            if (sale.application.ToLower() == "time check")
            {
                var parameters = new DialogParameters { ["Title"] = $"Step {sale.step} {sale.extension}" , ["Sale"] = sale };
                var dialog = DialogService.Show<EditStepTimecheckDlg>(null, parameters);
                var result = await dialog.Result;
                if (!result.Cancelled)
                {

                }
            }
            if (sale.application.ToLower() == "voicemail")
            {
                var parameters = new DialogParameters { ["Title"] = $"Step {sale.step} {sale.extension}", ["Sale"] = sale };
                var dialog = DialogService.Show<EditStepVoicemailDlg>(null, parameters);
                var result = await dialog.Result;
                if (!result.Cancelled)
                {

                }
            }
        }
    }
}
