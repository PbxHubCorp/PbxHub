using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Http;
using Microsoft.JSInterop;
using MudBlazor;
using PbxHub.Admin.App.Helpers;
using PbxHub.Admin.App.Services;
using PbxHub.Common.Reporting;
using PbxHub.Shared;

namespace PbxHub.Admin.App.Pages.Reporting;

public partial class ReportFiles
{
    [Parameter] public int ClientId { get; set; }
    [Inject] private IReportingService _reportingService { get; set; }
    [Inject] private IJSRuntime _jsRuntime { get; set; }

    private MudTable<ReportFileInfo> _table;
    private bool _isTableLoading;


    private async Task<TableData<ReportFileInfo>> ServerReload(TableState state)
    {
        _isTableLoading = true;
        int totalItems = default;
        var dataItems = new List<ReportFileInfo>();
            
        try
        {
            var response = await _reportingService.GetReportFilesAsync(ClientId, state.ToBaseListParameters(string.Empty));
                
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
            Error.ProcessError(e);
        }
            
        _isTableLoading = false;
        return new TableData<ReportFileInfo> { TotalItems = totalItems, Items = dataItems };
    }

    private async Task OnDownload(ReportFileInfo context)
    {
        try
        {
            var response = await _reportingService.DownloadReportAsync(context.ReportGuid);
            if (!response.Succeeded) throw new Exception();

            var fileMetaData = response.Data;

            await _jsRuntime.DownloadFile(fileMetaData.FileName, fileMetaData.ContentType, fileMetaData.Bytes);

        }
        catch (Exception e)
        {
            _snackBar.Add("Failed to download file", Severity.Error);
            Console.WriteLine(e);

        }
    }
}