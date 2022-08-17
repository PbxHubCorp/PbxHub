using Microsoft.EntityFrameworkCore;
using PbxHub.Shared.Wrappers;
using PbxHubApi.Common.SoundModels;
using PbxHubApi.Common.VoiceMailModels;
using PbxHubApi.Database.Contexts.Postgresql;
using PbxHubApi.Database.Contexts.SqlServer;
using PbxHubApi.Helpers;
using Serilog;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PbxHubApi.Services
{
    public interface IVoiceMailService
    {
        Task<Response<bool>> ToggleArchiveVoiceMail(Guid soundKey);
        Task<Response<(List<VoiceMailDto> Items, int TotalRecords)>> GetVoiceMailList(int userId, int pageNumber, int pageSize, bool? showArchived);
        Task<Response<SoundData>> GetSoundFile(Guid soundKey);
        Task<Response<bool>> MarkAsPlayed(Guid soundKey);
        Task ArchiveUserVoicemails(Guid UserKey);
    }

    public class VoiceMailService : IVoiceMailService
    {
        private readonly SCdynePBXContext _context;
        private readonly PCdynePBXSoundContext _pcontext;
        private readonly ILogger _logger;

        public VoiceMailService(SCdynePBXContext context, PCdynePBXSoundContext pcontext, ILogger logger)
        {
            _context = context;
            _pcontext = pcontext;
            _logger = logger.ForContext<VoiceMailService>();
        }

        public async Task<Response<(List<VoiceMailDto> Items, int TotalRecords)>> GetVoiceMailList(int userId, int pageNumber, int pageSize, bool? showArchived)
        {
            try
            {
                var list = new List<VoiceMailDto>();
                

                var phoneUser = await _context.PhoneUsers.FindAsync(userId);

                if (phoneUser == null)
                {
                    return Response<(List<VoiceMailDto> Items, int TotalRecords)>.Failed("User Not Found");
                }

                var userKey = phoneUser.UserKey;

                var messages = await _pcontext.Messages
                    .AsNoTracking()
                    .Where(x => x.Userkey == userKey && x.Archived == showArchived)
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                var totalCount = _pcontext.Messages.Count(x => x.Userkey == userKey && x.Archived == showArchived);
                
                var callerDialed = "N/A";
                var callerIdNumber = "NotFound";
                var callerIdName = "NotFound";

                //Lets Get Some more useful info
                foreach (var message in messages)
                {
                    var args = UtilityHelper.ParseSpecialArgs(message.Callinfo);
                    if (args.TryGetValue("cdrid", out var cdrValue))
                    {
                        if (int.TryParse(cdrValue, out var cdrId))
                        {
                            var cdr = await _context.CallRecords.FirstOrDefaultAsync(x => x.CdrId == cdrId);

                            if (cdr == null) continue;

                            callerIdNumber = cdr.CallerId;
                            callerDialed = cdr.ToDial;

                            var user2 = await _context.PhoneUsers.FirstOrDefaultAsync(a => a.UserId == cdr.UserId);
                            callerIdName = user2 != null ? $"{user2.FirstName} {user2.LastName}" : cdr.CallerIdname;
                        }
                    }

                    var vm = VoiceMailDto.ToDto(message, callerIdNumber, callerIdName, callerDialed);
                    vm.SoundDuration = UtilityHelper.GetTimeFromLength(message.Soundlength);
                    list.Add(vm);
                }

                return Response<(List<VoiceMailDto> Items, int TotalRecords)>.Success((list, totalCount),"Voice Mail List Returned Successfully");
            }
            catch (Exception e)
            {
                const string error = "Failed To Get Voice Mail List!";
                _logger.Error(e, error);
                return Response<(List<VoiceMailDto> Items, int TotalRecords)>.Failed(error);
            }
        }

        public async Task<Response<bool>> ToggleArchiveVoiceMail(Guid soundKey)
        {
            try
            {
                var message = await _pcontext.Messages.FirstOrDefaultAsync(x => x.Soundkey == soundKey);
                if (message == null) return Response<bool>.Failed($"VoiceMail {soundKey} NotFound");

                message.Archived = !message.Archived;
                await _pcontext.SaveChangesAsync();

                return Response<bool>.Success(false, $"VoiceMail {soundKey} Archive = {message.Archived}");
            }
            catch (Exception e)
            {
                var error = $"Failed To Toggle Archive Flag for Voice Mail {soundKey}!";
                _logger.Error(e, error);
                return Response<bool>.Failed(error);
            }
        }

        public async Task<Response<SoundData>> GetSoundFile(Guid soundKey)
        {
            try
            {
                var message = await _pcontext.Messages.FirstOrDefaultAsync(x => x.Soundkey == soundKey);


                if (message == default)
                {
                    return Response<SoundData>.Failed("SoundData Not Found");
                }

                if (message.Soundbinary == null)
                {
                    return Response<SoundData>.Failed("Could Not Get Sound Data");
                }

                message.Played = true;
                await _context.SaveChangesAsync();

                var ms = new MemoryStream();
                var writer = new BinaryWriter(ms, Encoding.ASCII);
                writer.Write(ASCIIEncoding.ASCII.GetBytes("RIFF"));
                writer.Write(message.Soundbinary.Length + 36);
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
                writer.Write(message.Soundbinary.Length);
                writer.Write(message.Soundbinary);
                writer.Flush();
                ms.Position = 0;
                var data = ms.ToArray();

                await ms.DisposeAsync();
                await writer.DisposeAsync();

                return Response<SoundData>.Success(new SoundData { Data = data, Length = data.Length }, "SoundData Found");
            }
            catch (Exception e)
            {
                const string error = "Failed To Get SoundData!";
                _logger.Error(e, error);
                return Response<SoundData>.Failed(error);
            }
        }

        public async Task<Response<bool>> MarkAsPlayed(Guid soundKey)
        {
            try
            {
                var message = await _pcontext.Messages.FirstOrDefaultAsync(x => x.Soundkey == soundKey);
                if (message == null) return Response<bool>.Failed($"VoiceMail {soundKey} NotFound");

                message.Played = true;
                await _pcontext.SaveChangesAsync();

                return Response<bool>.Success(false, $"VoiceMail {soundKey} Marked as played");
            }
            catch (Exception e)
            {
                var error = $"Failed To Mark Voice Mail As played {soundKey}!";
                _logger.Error(e, error);
                return Response<bool>.Failed(error);
            }
        }

        public async Task ArchiveUserVoicemails(Guid UserKey)
        {
            try
            {
                await _pcontext.Messages
                    .Where(x => x.Userkey == UserKey
                    && x.Archived == false)
                    .ForEachAsync(x => x.Archived = true);
                    
                await _pcontext.SaveChangesAsync();
            }
            catch (Exception e)
            {
                var error = $"Failed To Toggle Archive UserVoiceMails {UserKey}!";
                _logger.Error(e, error);
            }
        }
    }
}
