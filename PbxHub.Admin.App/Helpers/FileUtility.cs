using System;
using System.Threading.Tasks;
using Microsoft.JSInterop;

namespace PbxHub.Admin.App.Helpers;

public static class FileUtility
{
    public static ValueTask<object> DownloadFile(this IJSRuntime js, string filename, string contentType, byte[] data)
        => js.InvokeAsync<object>("downloadFile", filename, contentType, data);

}