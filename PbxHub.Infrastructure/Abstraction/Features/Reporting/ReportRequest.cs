using PbxHubApi.Common.ReportingModels;

namespace PbxHub.Infrastructure.Abstraction.Features.Reporting;

public record ScheduleReportRequest(Guid ReportGuid, ReportDto ReportDto);

public record BackgroundReportRequest(Guid ReportGuid, ReportDto ReportDto);
