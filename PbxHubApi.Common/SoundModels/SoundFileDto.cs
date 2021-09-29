using System;
using PbxHubApi.Database.PbxSoundModels;

namespace PbxHubApi.Common.SoundModels
{
    public class SoundFileDto
    {
        public int Id { get; set; }
        public Guid SoundId { get; set; }
        public string SoundFile { get; set; }
        public int? ClientId { get; set; }

        public static SoundFileDto ToDto(SoundFile sf) =>
            new SoundFileDto
            {
                Id = sf.Id,
                SoundId = sf.SoundId,
                SoundFile = sf.SoundFileId,
                ClientId = sf.ClientId
            };
    }
}
