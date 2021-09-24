using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using PbxHubApi.Common.DtoModels;
using PbxHubApi.Common.SharedModels;
using PbxHubApi.Common.SoundModels;
using PbxHubApi.Database.PbxModels;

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
        public GreetingSound OpenGreetingSoundFile { get; set; }
        public GreetingSound ClosedGreetingSoundFile { get; set; }
        public PbxTimeZone TimeZone { get; set; }
    }
}
