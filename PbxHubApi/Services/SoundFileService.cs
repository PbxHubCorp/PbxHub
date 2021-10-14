using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using PbxHubApi.Common.SoundModels;
using PbxHubApi.Database.Contexts;
using PbxHubApi.Database.PbxSoundModels;

namespace PbxHubApi.Services
{
    public interface ISoundFileService
    {
        Task<(List<SoundFileDto>, int)> GetSoundList(int clientId, int pageNumber, int pageSize, string searchText);
        Task<SoundFileDto> CreateSoundFile(int clientId, string filename, MemoryStream stream);
        Task<SoundFileDto> GetSoundFileById(int Id);
        Task<SoundData> GetSoundData(Guid soundId);
        Task<bool> SoundFileExistById(int Id);
        Task<bool> SoundFileExist(SoundFileDto soundFile);
        Task<bool> SoundFileExistBySoundId(Guid soundId);
    }

    public class SoundFileService : ISoundFileService
    {
        private readonly CdynePBXSoundContext _context;
        //private readonly PbxSoundDbContext _context;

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
            try
            {
                SoundFile sf = new SoundFile();

                sf.ClientId = clientId;
                sf.SoundId = Guid.NewGuid();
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
            catch (DbUpdateConcurrencyException)
            {
                return null;
            }
        }

        public async Task<SoundFileDto> GetSoundFileById(int Id)
        {
            var sf = await _context.SoundFiles
                .AsNoTracking()
                .Where(x => x.Id == Id)
                .FirstOrDefaultAsync();

            return SoundFileDto.ToDto(sf);
        }

        public async Task<SoundData> GetSoundData(Guid soundId)
        {
            var sf = await _context.SoundFiles
                .AsNoTracking()
                .Where(x => x.SoundId == soundId)
                .FirstOrDefaultAsync();

            var sd = new SoundData();

            sd.Length = sf.SoundLength.Value;

            if (sd.Length > 0)
            {
                sd.Data = new byte[sd.Length];
                sd.Data = sf.SoundBinary.ToArray();                
            }
            return sd;
        }

        public async Task<bool> SoundFileExistById(int Id)
        {
            return await _context.SoundFiles
                .AnyAsync(x => x.Id == Id);
        }

        public async Task<bool> SoundFileExist(SoundFileDto soundFile)
        {
            return await _context.SoundFiles
                .AnyAsync(x => x.SoundId == soundFile.SoundId);
        }

        public async Task<bool> SoundFileExistBySoundId(Guid soundId)
        {
            return await _context.SoundFiles
                .AnyAsync(x => x.SoundId == soundId);
        }
    }
}
