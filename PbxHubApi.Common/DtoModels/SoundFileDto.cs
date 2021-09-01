using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PbxHubApi.Database.PbxSoundModels;

namespace PbxHubApi.Common.DtoModels
{
    public class SoundFileDto
    {
        public int Id { get; set; }
        public Guid SoundId { get; set; }
        public int? ClientId { get; set; }

        public static SoundFileDto ToDto(SoundFile sf) =>
            new SoundFileDto
            {
                Id = sf.Id,
                SoundId = sf.SoundId,
                ClientId = sf.ClientId
            };
    }
}
