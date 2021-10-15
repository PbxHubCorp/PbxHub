using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using PbxHubApi.Common.SoundModels;
using PbxHubApi.Database.Contexts.Postgresql;
using PbxHubApi.Database.Contexts.SqlServer;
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
        private readonly SCdynePBXSoundContext _scontext;
        private readonly PCdynePBXSoundContext _pcontext;

        public SoundFileService(SCdynePBXSoundContext scontext, PCdynePBXSoundContext pcontext)
        {
            _scontext = scontext;
            _pcontext = pcontext;
        }

        public async Task<(List<SoundFileDto>, int)> GetSoundList(int clientId, int pageNumber, int pageSize, string searchText)
        {
            var ret = new List<SoundFileDto>();
            var sounds = new List<SoundFile>();

            if (_pcontext.Database.CanConnect())
            {
                sounds = await _pcontext.SoundFiles
                .AsNoTracking()
                .Where(
                    x => x.ClientId == clientId &&
                    (string.IsNullOrEmpty(searchText) || x.SoundFileId.ToLower().Contains(searchText.ToLower())))
                .ToListAsync();
            }
            else
            {
                sounds = await _scontext.SoundFiles
                .AsNoTracking()
                .Where(
                    x => x.ClientId == clientId &&
                    (string.IsNullOrEmpty(searchText) || x.SoundFileId.ToLower().Contains(searchText.ToLower())))
                .ToListAsync();
            }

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

                if (_pcontext.Database.CanConnect())
                {
                    _pcontext.SoundFiles.Add(sf);
                    await _pcontext.SaveChangesAsync();
                }
                else
                {
                    _scontext.SoundFiles.Add(sf);
                    await _scontext.SaveChangesAsync();
                }
                
                return SoundFileDto.ToDto(sf);
            }
            catch (DbUpdateConcurrencyException)
            {
                return null;
            }
        }

        public async Task<SoundFileDto> GetSoundFileById(int Id)
        {
            SoundFile sf;
            if (_pcontext.Database.CanConnect())
            {
                sf = await _pcontext.SoundFiles
                    .AsNoTracking()
                    .Where(x => x.Id == Id)
                    .FirstOrDefaultAsync();
            }
            else
            {
                sf = await _scontext.SoundFiles
                    .AsNoTracking()
                    .Where(x => x.Id == Id)
                    .FirstOrDefaultAsync();
            }
            
            return SoundFileDto.ToDto(sf);
        }

        public async Task<SoundData> GetSoundData(Guid soundId)
        {
            SoundFile sf;

            if (_pcontext.Database.CanConnect())
            {
                sf = await _pcontext.SoundFiles
                    .AsNoTracking()
                    .Where(x => x.SoundId == soundId)
                    .FirstOrDefaultAsync();
            }
            else
            {
                sf = await _pcontext.SoundFiles
                    .AsNoTracking()
                    .Where(x => x.SoundId == soundId)
                    .FirstOrDefaultAsync();
            }
            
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
            if (_pcontext.Database.CanConnect())
            {
                return await _pcontext.SoundFiles
                    .AnyAsync(x => x.Id == Id);
            }
            else
            {
                return await _scontext.SoundFiles
                    .AnyAsync(x => x.Id == Id);
            }
        }

        public async Task<bool> SoundFileExist(SoundFileDto soundFile)
        {
            if (_pcontext.Database.CanConnect())
            {
                return await _pcontext.SoundFiles
                    .AnyAsync(x => x.SoundId == soundFile.SoundId);
            }
            else
            {
                return await _scontext.SoundFiles
                    .AnyAsync(x => x.SoundId == soundFile.SoundId);
            }            
        }

        public async Task<bool> SoundFileExistBySoundId(Guid soundId)
        {
            if (_pcontext.Database.CanConnect())
            {
                return await _pcontext.SoundFiles
                    .AnyAsync(x => x.SoundId == soundId);
            }
            else
            {
                return await _scontext.SoundFiles
                    .AnyAsync(x => x.SoundId == soundId);
            }
        }
    }
}
