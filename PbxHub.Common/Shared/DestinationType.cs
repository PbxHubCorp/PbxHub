using System;
using System.Globalization;

namespace PbxHub.Common.Shared
{
    public class DestinationType
    {
        public int id { get; set; }
        public string name { get; set; }
    }
    
    public enum DestinationTypes
    {
        Unassigned,
        User,
        AutoAttendant,
        CallFlow,
        Queue,
        Voicemail,
        Legacy
    }
}