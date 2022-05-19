namespace PbxHub.Portal.Features.Reporting;

public interface IReport
{
}

public class Report : IReport
{
    public string ReportName { get; set; }
}

public interface IReportScheduler
{
    void Execute(Report report);
}