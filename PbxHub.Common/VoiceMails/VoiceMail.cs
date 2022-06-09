using System;

namespace PbxHub.Common.VoiceMails
{
    public class VoiceMail
    {
        public int Id { get; set; }
        public Guid UserKey { get; set; }
        public Guid ClientKey { get; set; }
        public DateTime EntryDate { get; set; }
        public string CallerId { get; set; }
        public string CallerIdName { get; set; }
        public string CallerDialed { get; set; }
        public string lastAccessDate { get; set; }
        public DateTime ExpirationDate { get; set; }
        public bool Played { get; set; }
        public bool Emailed { get; set; }
        public int SoundLength { get; set; }
        public string SoundDuration { get; set; }
        public Guid SoundKey { get; set; }
        public bool Archived { get; set; }
        public bool playStatus { get; set; }
    }
}
