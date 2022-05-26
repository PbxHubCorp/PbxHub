using PbxHubApi.Common.ReportingModels;

namespace PbxHub.Portal.Features.Reporting;

public record EmailReportRequest();
public record ReportRequest(string Name);
public record CreateReportRequest(Guid ReportGuid, ReportDto ReportDto);
