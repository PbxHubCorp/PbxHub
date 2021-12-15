using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace PbxHub.Common.Reporting
{
    public enum CallDirectionType
    {
        Any = 1,
        Inbound,
        Outbound
    }

    public enum CallResultType
    {
        Any = 1,
        Answered,
        Abandoned,
        WentToVoicemail
    }

    public enum FieldType
    {
        CallerIdNumber = 1,
        CallerIdName,
        NumberDialed,
        UserName,
        CallLength,
        CallCostPerMinute,
        CallCostTotal,
        CallSegmentCount,
        ChannelCount,
        Direction
    }

    public enum IncludeSegmentType
    {
        Count = 1,
        Detail
    }

    public enum SegmentFieldType
    {
        QueueName = 1,
        CallFlowName,
        SegmentLength,
        SegmentType,
        UserName,
        ChannelState,
        Miscinfo
    }

    public enum TimespanType
    {
        Today = 1,
        Yesterday,
        Last24Hours,
        Last8Hours,
        ThisWeek,
        LastWeek,
        ThisMonth,
        LastMonth
    }

    public class CallStateFilter
    {
        public int stateId { get; set; }
        public CallDirectionType callDirection { get; set; }
        public List<int> userIds { get; set; }
        public List<int> queueIds { get; set; }
        public List<int> callFlowIds { get; set; }
        public List<int> numberIds { get; set; }
        public List<int> callerIds { get; set; }
        public TimespanType timeSpan { get; set; }
        public CallResultType callResult { get; set; }
        public int minLength { get; set; }
        public int maxLength { get; set; }
        public List<FieldType> fields { get; set; }
        public IncludeSegmentType includeSegment { get; set; }
        public List<SegmentFieldType> segmentFields { get; set; }
        public int clientId { get; set; }

        public string callDirectionStr
        {
            get
            {
                return Enum.GetName<CallDirectionType>(callDirection);
            }
            set
            {
                callDirection = Enum.Parse<CallDirectionType>(value);
            }
        }

        public string callResultStr
        {
            get
            {
                return Enum.GetName<CallResultType>(callResult);
            }
            set
            {
                callResult = Enum.Parse<CallResultType>(value);
            }
        }

        public string includeSegmentStr
        {
            get
            {
                return Enum.GetName<IncludeSegmentType>(includeSegment);
            }
            set
            {
                includeSegment = Enum.Parse<IncludeSegmentType>(value);
            }
        }

        public string timeSpanStr
        {
            get
            {
                switch (timeSpan)
                {
                    case TimespanType.Today:
                        return "Today";
                    case TimespanType.Yesterday:
                        return "Yesterday";
                    case TimespanType.Last24Hours:
                        return "Last 24 Hours";
                    case TimespanType.Last8Hours:
                        return "Last 8 Hours";
                    case TimespanType.ThisWeek:
                        return "This Week";
                    case TimespanType.LastWeek:
                        return "Last Week";
                    case TimespanType.ThisMonth:
                        return "This Month";
                    case TimespanType.LastMonth:
                        return "Last Month";
                    default:
                        return null;
                }
            }
            set
            {
                timeSpan = Enum.Parse<TimespanType>(Regex.Replace(value, @"\s+", String.Empty));
            }
        }

        public static string timeSpanString(TimespanType timeSpan)
        {
            switch (timeSpan)
            {
                case TimespanType.Today:
                    return "Today";
                case TimespanType.Yesterday:
                    return "Yesterday";
                case TimespanType.Last24Hours:
                    return "Last 24 Hours";
                case TimespanType.Last8Hours:
                    return "Last 8 Hours";
                case TimespanType.ThisWeek:
                    return "This Week";
                case TimespanType.LastWeek:
                    return "Last Week";
                case TimespanType.ThisMonth:
                    return "This Month";
                case TimespanType.LastMonth:
                    return "Last Month";
                default:
                    return null;
            }
        }
    }
}
