using PbxHubApi.Common.ReportingModels;

namespace PbxHub.Infrastructure.Abstraction.Features.Reporting;

public record EmailReportRequest();
public record CreateReportRequest(Guid ReportGuid, ReportDto ReportDto);
