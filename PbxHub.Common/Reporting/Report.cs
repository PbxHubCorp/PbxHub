using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PbxHub.Common.Reporting
{
    public enum Delivery
    {
        Email = 1,
        Folder,
        Manual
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
        Mannual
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
}
