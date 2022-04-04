using Microsoft.AspNetCore.Components;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using MudBlazor;
using PbxHub.Common.Reporting;
using PbxHub.Common.ToolTip;
using PbxHub.Common.Shared;
using PbxHub.Shared;

namespace PbxHub.Admin.Components.Reporting
{
    public partial class ReportList
    {
        [Parameter] public int ClientId { get; set; }

        [Parameter] public List<Report> Reports { get; set; }

        [Parameter] public int TotalItems { get; set; }

        [Parameter] public EventCallback<Report> OnEditReport { get; set; }

        [Parameter] public EventCallback<Report> OnDeleteReport { get; set; }

        [Parameter] public EventCallback<ListParameters> OnReloadTable { get; set; }

        [Parameter] public List<ToolTip> ToolTips { get; set; }

        private MudTable<Report> table;
        private string SearchText = null;
        private int _clientId;

        protected override void OnInitialized()
        {
            _clientId = ClientId;
            base.OnInitialized();
        }

        protected override void OnParametersSet()
        {
            if (_clientId != ClientId)
            {
                _clientId = ClientId;
                _ = table.ReloadServerData();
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

        private void OnSearchHandler(string text)
        {
            SearchText = text;
            table.ReloadServerData();
        }

        private async Task OnEditHandler(Report report)
        {
            await OnEditReport.InvokeAsync(report);
        }

        private async Task OnDeleteHandler(Report report)
        {
            await OnDeleteReport.InvokeAsync(report);
            _ = table.ReloadServerData();
        }

        private async Task<TableData<Report>> Reload(TableState state)
        {
            await OnReloadTable.InvokeAsync(
                new ListParameters
                {
                    PageNumber = state.Page + 1,
                    PageSize = state.PageSize,
                    SearchText = SearchText
                }
            );

            switch (state.SortLabel)
            {
                case "report_name":
                    Reports = (Reports.OrderByDirection(state.SortDirection, o => o.reportName)).ToList();
                    break;
                case "delivery":
                    Reports = (Reports.OrderByDirection(state.SortDirection, o => o.deliveryStr)).ToList();
                    break;
                case "type":
                    Reports = (Reports.OrderByDirection(state.SortDirection, o => o.typeStr)).ToList();
                    break;
                case "schedule":
                    Reports = (Reports.OrderByDirection(state.SortDirection, o => o.scheduleStr)).ToList();
                    break;
            }

            return new TableData<Report> { TotalItems = TotalItems, Items = Reports };
        }
    }
}
