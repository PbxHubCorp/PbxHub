using PbxHubApi.Common.Databases.Microsoft.Pbx.Models;
using PbxHubApi.Common.Dto;
using PbxHubApi.Common.SharedModels;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace PbxHubApi.Common.AutoAttendantModels
{
    public class AutoAttendant
    {
        /// <summary>
        /// This is also the DialplanID
        /// </summary>
        public int id { get; set; }
        [StringLength(50)]
        public string PlanName { get; set; }
        public int? ClientId { get; set; }
        public int? Type { get; set; }
        public List<DidDto> DidList { get; set; }
        public OpenHours OpenHours1 { get; set; }
        public OpenHours OpenHours2 { get; set; }
        public OpenHours OpenHours3 { get; set; }
        public List<DigitRoute> Routing { get; set; }
        public bool TtsForOpenGreeting { get; set; }
        public bool TtsForClosedGreeting { get; set; }
        public string OpenGreetingText { get; set; }
        public string ClosedGreetingText { get; set; }
        public string OpenGreetingSoundFileName { get; set; }
        public string ClosedGreetingSoundFileName { get; set; }
        public PbxTimeZone TimeZone { get; set; }
    }

}
