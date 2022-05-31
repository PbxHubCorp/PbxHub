using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PbxHubApi.Database.PbxSoundModels;

namespace PbxHubApi.Common.VoiceMailModels
{
    public class VoiceMailDto
    {
        public int Id { get; set; }
        public Guid UserKey { get; set; }
        public Guid ClientKey { get; set; }
        public DateTime? EntryDate { get; set; }
        public string CallInfo { get; set; }
        public DateTime? LastAccessDate { get; set; }
        public DateTime? ExpirationDate { get; set; }
        public bool? Played { get; set; }
        public bool? Emailed { get; set; }
        public int SoundLength { get; set; }
        public byte[] SoundBinary { get; set; }
        public Guid? SoundKey { get; set; }

        public static VoiceMailDto ToDto(Message m) =>
            new VoiceMailDto
            {
                Id = m.Id,
                UserKey = m.Userkey,
                ClientKey = m.Clientkey,
                EntryDate = m.Entrydate,
                CallInfo = m.Callinfo,
                LastAccessDate = m.Lastaccessdate,
                ExpirationDate = m.Expirationdate,
                Played = m.Played,
                Emailed = m.Emailed,
                SoundLength = m.Soundlength,
                SoundBinary = m.Soundbinary,
                SoundKey = m.Soundkey,
            };
    }
}
