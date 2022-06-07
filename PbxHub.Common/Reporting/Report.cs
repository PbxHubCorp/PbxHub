using System;

namespace PbxHub.Common.Reporting
{
    public enum Delivery
    {
        Email = 1,
        Folder,
        Browser
    }

    public enum ReportType
    {
        Excel = 1,
        CSV,
        Graph
    }

    public enum Schedule
    {
        Daily = 1,
        Weekly,
        Monthly,
        Once
    }

    public class Report
    {
        public int reportId { get; set; }
        public string reportName { get; set; }
        public Delivery delivery { get; set; }
        public ReportType type { get; set; }
        public Schedule schedule { get; set; }
        public int filterId { get; set; }
        public string filterName { get; set; }
        public DateTime time { get; set; }
        public int clientId { get; set; }
        public Guid reportGuid { get; set; }

        public string deliveryStr
        {
            get
            {
                return Enum.GetName<Delivery>(delivery);
            }
            set
            {
                delivery = Enum.Parse<Delivery>(value);
            }
        }

        public string typeStr
        {
            get
            {
                return Enum.GetName<ReportType>(type);
            }
            set
            {
                type = Enum.Parse<ReportType>(value);
            }
        }

        public string scheduleStr
        {
            get
            {
                return Enum.GetName<Schedule>(schedule);
            }
            set
            {
                schedule = Enum.Parse<Schedule>(value);
            }
        }
    }

    public class ReportFileInfo
    {
        public int ReportId { get; set; }
        public string ReportName { get; set; }
        public Guid ReportGuid { get; set; }
        public string FileName { get; set; }
        public DateTime CreateDateTimeUtc { get; set; }
    }
}
