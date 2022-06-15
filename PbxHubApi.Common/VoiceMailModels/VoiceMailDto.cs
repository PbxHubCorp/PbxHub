using PbxHubApi.Database.PbxSoundModels;
using System;

namespace PbxHubApi.Common.VoiceMailModels
{
    public class VoiceMailDto
    {
        public int Id { get; set; }
        public Guid UserKey { get; set; }
        public Guid ClientKey { get; set; }
        public DateTime? EntryDate { get; set; }
        public string CallerId { get; set; }
        public string CallerIdName { get; set; }
        public string CallerDialed { get; set; }
        public DateTime? LastAccessDate { get; set; }
        public DateTime? ExpirationDate { get; set; }
        public bool? New { get; set; }
        public bool? Emailed { get; set; }
        public int SoundLength { get; set; }
        public string SoundDuration { get; set; }
        public Guid? SoundKey { get; set; }
        public bool? Archived { get; set; }

        public static VoiceMailDto ToDto(Message m, string callerId, string callerIdName, string callerDialed) =>
            new VoiceMailDto
            {
                Id = m.Id,
                UserKey = m.Userkey,
                ClientKey = m.Clientkey,
                EntryDate = m.Entrydate,
                CallerId = callerId,
                CallerIdName = callerIdName,
                CallerDialed = callerDialed,
                LastAccessDate = m.Lastaccessdate,
                ExpirationDate = m.Expirationdate,
                New = m.Played != true,
                Emailed = m.Emailed,
                SoundLength = m.Soundlength,
                SoundKey = m.Soundkey,
                Archived = m.Archived
            };
    }
}
