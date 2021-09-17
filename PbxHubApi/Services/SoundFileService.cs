using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using PbxHubApi.Common.DtoModels;
using PbxHubApi.Database.Contexts;
using PbxHubApi.Database.PbxSoundModels;

namespace PbxHubApi.Services
{
    public interface ISoundFileService
    {
        Task<SoundFileDto> CreateSoundFile(int clientId, string filename, MemoryStream stream);
    }

    public class SoundFileService : ISoundFileService
    {
        private readonly CdynePBXSoundContext _context;

        public SoundFileService(CdynePBXSoundContext context)
        {
            _context = context;
        }

        public async Task<SoundFileDto> CreateSoundFile(int clientId, string filename, MemoryStream stream)
        {
            SoundFile sf = new SoundFile();

            sf.ClientId = clientId;
            sf.SystemSound = true;
            sf.SoundFileId = filename;
            sf.EntryDate = DateTime.UtcNow;
            sf.LastAccessDate = DateTime.UtcNow;
            sf.ExpirationDate = DateTime.UtcNow.AddYears(1);
            sf.SoundBinary = stream.ToArray();
            sf.SoundLength = stream.ToArray().Length;

            _context.SoundFiles.Add(sf);
            await _context.SaveChangesAsync();

            return SoundFileDto.ToDto(sf);
        }
    }
}
