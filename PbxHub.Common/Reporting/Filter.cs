using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PbxHub.Common.Reporting
{
    public enum FilterType
    {
        CallState = 1,
        UserState
    }

    public class Filter
    {
        public int filterId { get; set; }
        public string filterName { get; set; }
        public FilterType type { get; set; }
        public int stateId { get; set; }
        public int clientId { get; set; }

        public string typeStr
        {
            get
            {
                return Enum.GetName<FilterType>(type);
            }
            set
            {
                type = Enum.Parse<FilterType>(value);
            }
        }
    }
}
