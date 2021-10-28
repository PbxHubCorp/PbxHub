using System;

namespace PbxHub.Common.MonitorStorageLocations
{
    public class MonitorStorageLocation
    {
        public int monitorStorageLocationId { get; set; }
        public string monitorStorageLocationName { get; set; }
        public DateTime entryDate { get; set; }
        public int locationId { get; set; }
        public bool enabled { get; set; }
        public string unclocation { get; set; }
        public DateTime? lastFileDate { get; set; }
        public string monitorServerIp { get; set; }
        public Nullable<int> parent { get; set; }
        public bool available { get; set; }
        public DateTime? faileAt { get; set; }
        public DateTime? lastPing { get; set; }
        public string heartBeatServerIp { get; set; }

        public string availableValue
        {
            get
            {
                return available.ToString();
            }
            set
            {
                available = value == "True";
            }
        }

        public string enabledValue
        {
            get
            {
                return enabled.ToString();
            }
            set
            {
                enabled = value == "True";
            }
        }
    }
}
