using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PbxHubApi.Common.DtoModels;
using PbxHubApi.Database.Contexts;
using PbxHubApi.Database.PbxSoundModels;

namespace PbxHubApi.Services
{
    public interface ISoundFileService
    {
        Task<(List<SoundFileDto>, int)> GetSoundList(int clientId, int pageNumber, int pageSize, string searchText);
        Task<SoundFileDto> CreateSoundFile(int clientId, string filename, MemoryStream stream);
    }

    public class SoundFileService : ISoundFileService
    {
        private readonly CdynePBXSoundContext _context;

        public SoundFileService(CdynePBXSoundContext context)
        {
            _context = context;
        }

        public async Task<(List<SoundFileDto>, int)> GetSoundList(int clientId, int pageNumber, int pageSize, string searchText)
        {
            var ret = new List<SoundFileDto>();

            var sounds = await _context.SoundFiles
                .AsNoTracking()
                .Where(
                    x => x.ClientId == clientId &&
                    string.IsNullOrEmpty(x.SoundFileId) &&
                    x.SoundBinary.Count() > 0 &&
                    (string.IsNullOrEmpty(searchText) || x.SoundFileId.ToLower().Contains(searchText.ToLower())))
                .ToListAsync();

            int totalCount = sounds.Count;

            if (pageSize > 0)
            {
                sounds = sounds
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();
            }

            if (sounds.Count > 0)
            {
                foreach(var x in sounds)
                {
                    var soundFile = SoundFileDto.ToDto(x);
                    ret.Add(soundFile);
                }
            }

            return (ret, totalCount);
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
