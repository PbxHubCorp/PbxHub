using System;

namespace PbxHubApi.Common.ReportingModels;

public class ReportFileInfo
{
    public int ReportId { get; set; }
    public string ReportName { get; set; }
    public Guid ReportGuid { get; set; }
    public string FileName { get; set; }
    public DateTime CreateDateTimeUtc { get; set; }
}