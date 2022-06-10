using Hangfire;
using PbxHubApi.Common.ReportingModels;

namespace PbxHub.Infrastructure.Features.Reporting;

public static class ReportUtilities
{
    public static string ToCron(this Schedule schedule, DateTime dateTime)
    {
        var dateTimeUtc = dateTime.ToUniversalTime();
        var hour = dateTimeUtc.Hour;
        var minute = dateTimeUtc.Minute;
        var dow = dateTime.DayOfWeek;

        return schedule switch
        {
            Schedule.Daily => Cron.Daily(hour, minute),
            Schedule.Weekly => Cron.Weekly(dow, hour, minute),
            Schedule.Monthly => Cron.Monthly(dateTime.Day, dateTimeUtc.Hour, dateTimeUtc.Minute),
            Schedule.Once => throw new ArgumentOutOfRangeException(nameof(schedule), schedule, "Cannot assign cron schedule for fire-and-forget"),
            _ => throw new ArgumentOutOfRangeException(nameof(schedule), schedule, "Unknown schedule")
        };
    }

    public static bool CanProcess(Schedule schedule, DateTime lastProcessedDateUtc)
        => schedule switch
        {
            Schedule.Daily => lastProcessedDateUtc.AddDays(1) <= DateTime.UtcNow,
            Schedule.Monthly => lastProcessedDateUtc.AddMonths(1) <= DateTime.UtcNow,
            Schedule.Weekly => lastProcessedDateUtc.AddDays(7) <= DateTime.UtcNow,
            Schedule.Once => false,
            _ => throw new ArgumentOutOfRangeException(nameof(schedule), schedule, null)
        };
}