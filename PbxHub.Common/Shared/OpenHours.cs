using System;

namespace PbxHub.Common.Shared
{
    public class OpenHours
    {        
        public DayOfWeek startDay { get; set; }
        public DayOfWeek endDay { get; set; }
        public string startTime { get; set; }
        public string endTime { get; set; }

        public OpenHours()
        {
            startDay = DayOfWeek.Monday;
            endDay = DayOfWeek.Saturday;
            startTime = DateTime.Now.ToString("yyyy-MM-ddTHH:mm");
            endTime = DateTime.Now.ToString("yyyy-MM-ddTHH:mm");
        }
    }
}