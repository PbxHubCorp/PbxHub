using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using MudBlazor;
using PbxHub.Admin.App.Helpers;
using PbxHub.Admin.App.Services;
using PbxHub.Common.Reporting;

namespace PbxHub.Admin.App.Pages.Reporting;

public partial class ReportFiles
{
    [Parameter] public int ClientId { get; set; }
    [Parameter] public int ReportId { get; set; }
    [Parameter] public Guid ReportGuid { get; set; }
    [Inject] private IReportingService ReportingService { get; set; }
    [Inject] private IJSRuntime JsRuntime { get; set; }

    private bool _isLoading = true;
    private MudTable<ReportFileInfo> _table;
    private bool _isTableLoading;
    private bool _canTriggerReport = false;
    private bool _processingReport = false;

    protected override void OnInitialized()
    {
        _isLoading = false;
    }


    private async Task<TableData<ReportFileInfo>> ServerReload(TableState state)
    {
        var tableData = new TableData<ReportFileInfo>();
        if (ReportGuid == Guid.Empty) return tableData;

        _isTableLoading = true;
        _canTriggerReport = true;
        StateHasChanged();
        try
        {
            var response = await ReportingService.GetReportFilesAsync(ReportGuid, state.ToBaseListParameters(string.Empty));
                
            if (!response.Succeeded)
            {
                _snackBar.Add(response.Error, Severity.Error);
                return tableData;
            }

            var items = response.Data.Items;

            tableData.Items = state.SortLabel switch
            {
                "create_date" => items.OrderByDirection(state.SortDirection, o => o.CreateDateTimeUtc),
                _ => items
            };

            tableData.TotalItems = response.Data.TotalItems;
        }
        catch (Exception e)
        {
            _snackBar.Add("Unable to get report files.", Severity.Error);
        }
            
        _isTableLoading = false;
        StateHasChanged();
        return tableData;
    }

    private async Task OnDownload(ReportFileInfo context)
    {
        try
        {
            var response = await ReportingService.DownloadReportAsync(context.ReportGuid);
            if (!response.Succeeded) throw new Exception();

            var fileMetaData = response.Data;

            await JsRuntime.DownloadFile(fileMetaData.FileName, fileMetaData.ContentType, fileMetaData.Bytes);

        }
        catch (Exception e)
        {
            _snackBar.Add("Failed to download file", Severity.Error);
        }
    }

    private async Task TriggerReportAsync()
    {
        _processingReport = true;
        try
        {
            var response = await ReportingService.TriggerReportAsync(ReportGuid);

            if (response.Succeeded)
            {
                _snackBar.Add(string.IsNullOrEmpty(response.Message) ? "Processing report" : response.Message, Severity.Success);

                await _table.ReloadServerData(); //todo: wire up signalR hub and receive message that report is ready
            }
            else
            {
                _snackBar.Add(response.Error, Severity.Error);
            }
        }
        catch (Exception e)
        {
            //todo: add logging
            _snackBar.Add("Unable to trigger report at this time.", Severity.Error);
        }
        
        _processingReport = false;
    }
}