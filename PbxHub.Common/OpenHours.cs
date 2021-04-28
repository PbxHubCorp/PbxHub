using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PbxHub.Common
{
    public class OpenHours
    {
        public DayOfWeek startDay { get; set; }
        public DayOfWeek endDay { get; set; }
        public string startTime { get; set; }
        public string endTime { get; set; }
    }
}
