using Microsoft.EntityFrameworkCore;
using PbxHubApi.Common.SoundModels;
using PbxHubApi.Database.Contexts.Postgresql;
using PbxHubApi.Database.PbxSoundModels;
using Serilog;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PbxHubApi.Services
{
    public interface ISoundFileService
    {
        Task<(List<SoundFileDto>, int)> GetSoundList(int clientId, int pageNumber, int pageSize, string searchText);
        Task<SoundFileDto> CreateSoundFile(int clientId, string filename, byte[] soundData);
        Task<SoundFileDto> GetSoundFileById(int Id);
        Task<SoundFileDto> GetSoundFileBySoundId(Guid soundId);
        Task<SoundData> GetSoundData(Guid soundId);
        Task<bool> DeleteSoundFile(Guid soundId);
        Task<bool> SoundFileExistById(int id);
        Task<bool> SoundFileExist(SoundFileDto soundFile);
        Task<bool> SoundFileExistBySoundId(Guid soundId);
    }

    public class SoundFileService : ISoundFileService
    {
        private readonly PCdynePBXSoundContext _context;
        private readonly ILogger _logger;

        public SoundFileService(PCdynePBXSoundContext context, ILogger logger)
        {
            _context = context;
            _logger = logger.ForContext<SoundFileService>();
        }

        public async Task<(List<SoundFileDto>, int)> GetSoundList(int clientId, int pageNumber, int pageSize, string searchText)
        {
            try
            {
                var totalCount = _context.SoundFiles
                      .Count(x => x.ClientId == clientId &&
                                  (string.IsNullOrEmpty(searchText) || x.SoundFileId.ToLower().Contains(searchText.ToLower())));

                if (totalCount == 0) return (new List<SoundFileDto>(), 0);

                var sounds = await _context.SoundFiles
                    .AsNoTracking()
                    .Where(
                        x => x.ClientId == clientId &&
                        (string.IsNullOrEmpty(searchText) || x.SoundFileId.ToLower().Contains(searchText.ToLower())))
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                var ret = new List<SoundFileDto>();

                ret.AddRange(sounds.Select(SoundFileDto.ToDto));

                return (ret, totalCount);
            }
            catch (Exception e)
            {
                const string error = "Failed To Get Sound List!";
                _logger.Error(e, error);
                return (new List<SoundFileDto>(), 0);
            }
        }

        public async Task<SoundFileDto> CreateSoundFile(int clientId, string filename, byte[] SoundData)
        {
            try
            {
                var sf = new SoundFile
                {
                    ClientId = clientId,
                    SoundId = Guid.NewGuid(),
                    SoundFileId = filename,
                    SoundBinary = SoundData,
                    SoundLength = SoundData.Length
                };

                _context.SoundFiles.Add(sf);
                await _context.SaveChangesAsync();

                return SoundFileDto.ToDto(sf);
            }
            catch (Exception e)
            {
                const string error = "Failed To Create Sound File!";
                _logger.Error(e, error);
                return new SoundFileDto();
            }
        }

        public async Task<SoundFileDto> CreateSoundFileOld(int clientId, string filename, FileStream fs)
        {
            try
            {
                var br = new BinaryReader(fs);
                var dataLength = (int)fs.Length - 44;
                fs.Position = 44;
                var data = br.ReadBytes(dataLength);
                br.Close();
                fs.Close();

                var sf = new SoundFile
                {
                    ClientId = clientId,
                    SoundId = Guid.NewGuid(),
                    SoundFileId = filename,
                    SoundBinary = data,
                    SoundLength = dataLength
                };

                _context.SoundFiles.Add(sf);
                await _context.SaveChangesAsync();

                return SoundFileDto.ToDto(sf);
            }
            catch (Exception e)
            {
                const string error = "Failed To Create Sound File!";
                _logger.Error(e, error);
                return new SoundFileDto();
            }
        }

        public async Task<SoundFileDto> GetSoundFileById(int Id)
        {
            try
            {
                var sf = await _context.SoundFiles
                       .AsNoTracking()
                       .Where(x => x.Id == Id)
                       .FirstOrDefaultAsync();

                return sf == null ? null : SoundFileDto.ToDto(sf);
            }
            catch (Exception e)
            {
                const string error = "Failed To Get Sound File by Id!";
                _logger.Error(e, error);
                return new SoundFileDto();
            }
        }

        public async Task<SoundFileDto> GetSoundFileBySoundId(Guid soundId)
        {
            try
            {
                var sf = await _context.SoundFiles
                       .AsNoTracking()
                       .Where(x => x.SoundId == soundId)
                       .FirstOrDefaultAsync();

                return sf == null ? null : SoundFileDto.ToDto(sf);
            }
            catch (Exception e)
            {
                const string error = "Failed To Get Sound File by SoundId!";
                _logger.Error(e, error);
                return new SoundFileDto();
            }
        }

        public async Task<SoundData> GetSoundData(Guid soundId)
        {
            try
            {
                var sf = await _context.SoundFiles
                         .AsNoTracking()
                         .Where(x => x.SoundId == soundId)
                         .FirstOrDefaultAsync();

                if (sf == null || sf.SoundLength <= 0) return null;

                var sd = new SoundData
                {
                    Length = sf.SoundLength
                };

                sd.Data = new byte[sd.Length];
                sd.Data = sf.SoundBinary.ToArray();

                //TODO: Need a way to identify files that were saved from TTS so we can run the code below to convert it.
                //var sa = new short[sd.Data.Length];
                //for (var i = 0; i < sa.Length; i++)
                //{
                //    sa[i] = Helpers.AudioCodecs.MuLawDecoder.MuLawDecompressTable[sd.Data[i]];
                //}
                //var test = UtilityHelper.ConvertSoundData(sa);

                var ms = new MemoryStream();
                var writer = new BinaryWriter(ms, Encoding.ASCII);
                writer.Write(ASCIIEncoding.ASCII.GetBytes("RIFF"));
                writer.Write(sd.Length + 36);
                writer.Write(ASCIIEncoding.ASCII.GetBytes("WAVE"));
                writer.Write(ASCIIEncoding.ASCII.GetBytes("fmt "));
                writer.Write(16); // subchunk size: 16 for pcm
                writer.Write((short)1); // pcm
                writer.Write((short)1); // mono
                writer.Write(8000); // 8000 hz
                writer.Write(16000); // sample times BlockAlign
                writer.Write((short)2); // (short)(channels * (bits / 8));
                writer.Write((short)16);
                writer.Write(ASCIIEncoding.ASCII.GetBytes("data"));
                writer.Write(sd.Length);
                writer.Write(sd.Data);
                writer.Flush();
                ms.Position = 0;
                sd.Data = ms.ToArray();

                await ms.DisposeAsync();
                await writer.DisposeAsync();

                return sd;
            }
            catch (Exception e)
            {
                const string error = "Failed To Get Sound Data!";
                _logger.Error(e, error);
                return new SoundData();
            }
        }

        public async Task<bool> DeleteSoundFile(Guid soundId)
        {
            try
            {
                var sf = await _context.SoundFiles
                    .AsNoTracking()
                    .Where(x => x.SoundId == soundId)
                    .FirstOrDefaultAsync();

                if (sf == null) return false;

                _context.SoundFiles.Remove(sf);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception e)
            {
                const string error = "Failed To Delete Sound File!";
                _logger.Error(e, error);
                return false;
            }
        }

        public async Task<bool> SoundFileExistById(int id) => await _context.SoundFiles
            .AnyAsync(x => x.Id == id);

        public async Task<bool> SoundFileExist(SoundFileDto soundFile) =>
            await _context.SoundFiles
                .AnyAsync(x => x.SoundId == soundFile.SoundId);

        public async Task<bool> SoundFileExistBySoundId(Guid soundId) =>
            await _context.SoundFiles
                .AnyAsync(x => x.SoundId == soundId);
    }
}
