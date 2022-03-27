using System;
using PbxHubApi.Common.DtoHelpers;
using PbxHubApi.Database.PbxModels;

namespace PbxHubApi.Common.MaintenanceModels
{
    public class MonitorStorageLocationDto
    {
        public short MonitorStorageLocationId { get; set; }
        public string MonitorStorageLocationName { get; set; }
        public DateTime EntryDate { get; set; }
        public short LocationId { get; set; }
        public bool Enabled { get; set; }
        public string Unclocation { get; set; }
        public DateTime? LastFileDate { get; set; }
        public string MonitorServerIp { get; set; }
        public short? Parent { get; set; }
        public bool Available { get; set; }
        public DateTime? FailedAt { get; set; }
        public DateTime? LastPing { get; set; }
        public string HeartBeatServerIp { get; set; }

        public static MonitorStorageLocationDto ToDto(MonitorStorageLocation p) =>
            new MonitorStorageLocationDto
            {
                MonitorStorageLocationId = p.MonitorStorageLocationId,
                MonitorStorageLocationName = p.MonitorStorageLocationName,
                EntryDate = p.EntryDate,
                LocationId = p.LocationId,
                Enabled = p.Enabled,
                Unclocation = p.Unclocation,
                LastFileDate = p.LastFileDate,
                MonitorServerIp = IPConvertHelper.IntToIPString(p.MonitorServerIp),
                Parent = p.Parent,
                Available = p.Available,
                FailedAt = p.FailedAt,
                LastPing = p.LastPing,
                HeartBeatServerIp = IPConvertHelper.IntToIPString(p.HeartBeatServerIp)
            };

        public static MonitorStorageLocation FromDto(MonitorStorageLocationDto p) =>
            new MonitorStorageLocation
            {
                MonitorStorageLocationId = p.MonitorStorageLocationId,
                MonitorStorageLocationName = p.MonitorStorageLocationName,
                EntryDate = p.EntryDate,
                LocationId = p.LocationId,
                Enabled = p.Enabled,
                Unclocation = p.Unclocation,
                LastFileDate = p.LastFileDate,
                MonitorServerIp = IPConvertHelper.IPStringToInt(p.MonitorServerIp),
                Parent = p.Parent,
                Available = p.Available,
                FailedAt = p.FailedAt,
                LastPing = p.LastPing,
                HeartBeatServerIp = IPConvertHelper.IPStringToInt(p.HeartBeatServerIp)
            };

        public static void Merge(MonitorStorageLocationDto p, ref MonitorStorageLocation d)
        {
            d.MonitorStorageLocationId = p.MonitorStorageLocationId;
            d.MonitorStorageLocationName = p.MonitorStorageLocationName;
            d.EntryDate = p.EntryDate;
            d.LocationId = p.LocationId;
            d.Enabled = p.Enabled;
            d.Unclocation = p.Unclocation;
            d.LastFileDate = p.LastFileDate;
            d.MonitorServerIp = IPConvertHelper.IPStringToInt(p.MonitorServerIp);
            d.Parent = p.Parent;
            d.Available = p.Available;
            d.FailedAt = p.FailedAt;
            d.LastPing = p.LastPing;
            d.HeartBeatServerIp = IPConvertHelper.IPStringToInt(p.HeartBeatServerIp);
        }
    }
}
