using System;
using System.Collections.Generic;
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
    private Report _report;
    private MudTable<ReportFileInfo> _table;
    private bool _isTableLoading;

    protected override async Task OnInitializedAsync()
    {
        await SetReportAsync();
        _isLoading = false;
    }

    private async Task SetReportAsync()
    {
        var response = await ReportingService.GetReportAsync(ReportId);

        if (!response.Succeeded)
        {
            _snackBar.Add("Failed to fetch report", Severity.Error);
        }
        else
        {
            _report = response.Data;    
        }
    }

    private async Task<TableData<ReportFileInfo>> ServerReload(TableState state)
    {
        _isTableLoading = true;
        int totalItems = default;
        var dataItems = new List<ReportFileInfo>();
            
        try
        {
            var response = await ReportingService.GetReportFilesAsync(ReportId, state.ToBaseListParameters(string.Empty));
                
            if (!response.Succeeded)
            {
                _snackBar.Add(response.Error, Severity.Error);
                return new TableData<ReportFileInfo>();
            }
                
            dataItems = response.Data.Items;
            totalItems = response.Data.TotalItems;
        }
        catch (Exception e)
        {
            _snackBar.Add("Unable to get report files.", Severity.Error);
            //Error.ProcessError(e);
        }
            
        _isTableLoading = false;
        return new TableData<ReportFileInfo> { TotalItems = totalItems, Items = dataItems };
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
            Console.WriteLine(e);

        }
    }
}