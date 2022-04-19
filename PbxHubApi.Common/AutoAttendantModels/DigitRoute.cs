using System.ComponentModel.DataAnnotations;
using PbxHubApi.Common.Constants;
using PbxHubApi.Common.SoundModels;
using PbxHubApi.Database.PbxModels;

namespace PbxHubApi.Common.AutoAttendantModels
{
    public class DigitRoute
    {
        [StringLength(50)]
        public string Digit { get; set; }
        public short ExtensionLineNum { get; set; }
        public Applications ApplicationId { get; set; }
        public string DestinationType { get; set; }
        [StringLength(5000)]
        public string DestinationName { get; set; }
        /// <summary>
        /// Primary Key for the Destination
        /// </summary>
        public int DestinationId { get; set; }
        /// <summary>
        /// Plays the specified text as an audio file when this digit is pressed
        /// </summary>
        public string TransferMessage { get; set; }

        public bool TtsEnabled { get; set; }

        public GreetingSound TransferSound { get; set; }

        public static DigitRoute GetDigitTemplate(DialPlanMember d) =>
            new DigitRoute
            {
                Digit = d.DialPlanExtension,
                ExtensionLineNum = d.ExtensionLineNum,
                ApplicationId = (Applications)d.ApplicationId,
                DestinationType = ((Applications)d.ApplicationId).ToString()
            };
    }
}
