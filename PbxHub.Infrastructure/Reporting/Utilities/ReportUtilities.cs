using Hangfire;
using PbxHub.Portal.Features.Reporting.Enums;

namespace PbxHub.Infrastructure.Reporting.Utilities;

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
            _ => throw new ArgumentOutOfRangeException(nameof(schedule), schedule, null)
        };
    }
}