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
    [Inject] private IReportingService ReportingService { get; set; }
    [Inject] private IJSRuntime JsRuntime { get; set; }

    private bool _isLoading = true;
    private MudTable<ReportFileInfo> _table;
    private bool _isTableLoading;
    private bool _isDownloading;

    protected override void OnInitialized()
    {
        _isLoading = false;
    }


    private async Task<TableData<ReportFileInfo>> ServerReload(TableState state)
    {
        var tableData = new TableData<ReportFileInfo>();
        if (ReportId == 0) return tableData;

        _isTableLoading = true;
        StateHasChanged();
        try
        {
            var response = await ReportingService.GetReportFilesAsync(ReportId, state.ToBaseListParameters(string.Empty));
                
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
            //Error.ProcessError(e);
        }
            
        _isTableLoading = false;
        StateHasChanged();
        return tableData;
    }

    private async Task OnDownload(ReportFileInfo context)
    {
        try
        {
            _isDownloading = true;
            StateHasChanged();
            await Task.Delay(3000);
            var response = await ReportingService.DownloadReportAsync(context.ReportGuid);
            if (!response.Succeeded) throw new Exception();

            var fileMetaData = response.Data;

            await JsRuntime.DownloadFile(fileMetaData.FileName, fileMetaData.ContentType, fileMetaData.Bytes);

        }
        catch (Exception e)
        {
            _snackBar.Add("Failed to download file", Severity.Error);
            Console.WriteLine(e);

        }
        _isDownloading = false;
        StateHasChanged();
    }
}