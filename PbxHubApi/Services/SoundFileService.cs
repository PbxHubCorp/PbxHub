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
        Task<SoundFileDto> GetSoundFileBySoundId(Guid soundId);
        Task<SoundData> GetSoundData(Guid soundId);
        Task<bool> DeleteSoundFile(Guid soundId);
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
            int totalCount = 0;

            if (_pcontext.Database.CanConnect())
            {
                totalCount = _pcontext.SoundFiles
                    .Where(
                        x => x.ClientId == clientId &&
                        (string.IsNullOrEmpty(searchText) || x.SoundFileId.ToLower().Contains(searchText.ToLower())))
                    .Count();

                sounds = await _pcontext.SoundFiles
                    .AsNoTracking()
                    .Where(
                        x => x.ClientId == clientId &&
                        (string.IsNullOrEmpty(searchText) || x.SoundFileId.ToLower().Contains(searchText.ToLower())))
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();
            }

            if (sounds.Count == 0)
            {
                totalCount = _scontext.SoundFiles
                    .Where(
                        x => x.ClientId == clientId &&
                        (string.IsNullOrEmpty(searchText) || x.SoundFileId.ToLower().Contains(searchText.ToLower())))
                    .Count();

                sounds = await _scontext.SoundFiles
                    .AsNoTracking()
                    .Where(
                        x => x.ClientId == clientId &&
                        (string.IsNullOrEmpty(searchText) || x.SoundFileId.ToLower().Contains(searchText.ToLower())))
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();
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
            SoundFile sf = null;

            if (sf == null && _pcontext.Database.CanConnect())
            {
                sf = await _pcontext.SoundFiles
                    .AsNoTracking()
                    .Where(x => x.Id == Id)
                    .FirstOrDefaultAsync();
            }

            if (sf == null && _scontext.Database.CanConnect())
            {
                sf = await _scontext.SoundFiles
                    .AsNoTracking()
                    .Where(x => x.Id == Id)
                    .FirstOrDefaultAsync();
            }
            
            if (sf != null)
            {
                return SoundFileDto.ToDto(sf);
            }
            else
            {
                return null;
            }
        }

        public async Task<SoundFileDto> GetSoundFileBySoundId(Guid soundId)
        {
            SoundFile sf = null;

            if (sf == null && _pcontext.Database.CanConnect())
            {
                sf = await _pcontext.SoundFiles
                    .AsNoTracking()
                    .Where(x => x.SoundId == soundId)
                    .FirstOrDefaultAsync();
            }

            if (sf == null && _scontext.Database.CanConnect())
            {
                sf = await _scontext.SoundFiles
                    .AsNoTracking()
                    .Where(x => x.SoundId == soundId)
                    .FirstOrDefaultAsync();
            }

            if (sf != null)
            {
                return SoundFileDto.ToDto(sf);
            }
            else
            {
                return null;
            }
        }

        public async Task<SoundData> GetSoundData(Guid soundId)
        {
            SoundFile sf = null;

            if (sf == null && _pcontext.Database.CanConnect())
            {
                sf = await _pcontext.SoundFiles
                    .AsNoTracking()
                    .Where(x => x.SoundId == soundId)
                    .FirstOrDefaultAsync();
            }

            if (sf == null && _scontext.Database.CanConnect())
            {
                sf = await _scontext.SoundFiles
                    .AsNoTracking()
                    .Where(x => x.SoundId == soundId)
                    .FirstOrDefaultAsync();
            }
            
            if (sf != null)
            {
                var sd = new SoundData();

                sd.Length = sf.SoundLength.Value;

                if (sd.Length > 0)
                {
                    sd.Data = new byte[sd.Length];
                    sd.Data = sf.SoundBinary.ToArray();
                }
                return sd;
            }
            else
            {
                return null;
            }
        }

        public async Task<bool> DeleteSoundFile(Guid soundId)
        {
            try
            {
                SoundFile sf = null;

                if (sf == null && _pcontext.Database.CanConnect())
                {
                    sf = await _pcontext.SoundFiles
                        .AsNoTracking()
                        .Where(x => x.SoundId == soundId)
                        .FirstOrDefaultAsync();

                    if (sf != null)
                    {
                        _pcontext.SoundFiles.Remove(sf);
                        await _pcontext.SaveChangesAsync();
                        return true;
                    }                    
                }

                if (sf == null && _scontext.Database.CanConnect())
                {
                    sf = await _scontext.SoundFiles
                        .AsNoTracking()
                        .Where(x => x.SoundId == soundId)
                        .FirstOrDefaultAsync();

                    if (sf != null)
                    {
                        _scontext.SoundFiles.Remove(sf);
                        await _scontext.SaveChangesAsync();
                        return true;
                    }                    
                }

                return false;
            }
            catch (DbUpdateConcurrencyException)
            {
                return false;
            }
        }

        public async Task<bool> SoundFileExistById(int Id)
        {
            bool ret = false;

            if (_pcontext.Database.CanConnect())
            {
                ret = await _pcontext.SoundFiles
                    .AnyAsync(x => x.Id == Id);
            }

            if (ret == false && _scontext.Database.CanConnect())
            {
                ret = await _scontext.SoundFiles
                    .AnyAsync(x => x.Id == Id);
            }

            return ret;
        }

        public async Task<bool> SoundFileExist(SoundFileDto soundFile)
        {
            bool ret = false;

            if (_pcontext.Database.CanConnect())
            {
                ret = await _pcontext.SoundFiles
                    .AnyAsync(x => x.SoundId == soundFile.SoundId);
            }

            if (ret == false && _scontext.Database.CanConnect())
            {
                ret = await _scontext.SoundFiles
                    .AnyAsync(x => x.SoundId == soundFile.SoundId);
            }

            return ret;
        }

        public async Task<bool> SoundFileExistBySoundId(Guid soundId)
        {
            bool ret = false;

            if (_pcontext.Database.CanConnect())
            {
                ret = await _pcontext.SoundFiles
                    .AnyAsync(x => x.SoundId == soundId);
            }

            if (ret == false && _scontext.Database.CanConnect())
            {
                ret = await _scontext.SoundFiles
                    .AnyAsync(x => x.SoundId == soundId);
            }

            return ret;
        }
    }
}
