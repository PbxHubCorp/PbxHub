using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PbxHubApi.Common.VoiceMailModels;
using PbxHubApi.Database.Contexts.Postgresql;
using PbxHubApi.Database.Contexts.SqlServer;
using PbxHubApi.Database.PbxSoundModels;

namespace PbxHubApi.Services
{
    public interface IVoiceMailService
    {
        Task<(List<VoiceMailDto>, int)> GetVoiceMailList(int userId, int pageNumber, int pageSize);
    }

    public class VoiceMailService : IVoiceMailService
    {
        private readonly SCdynePBXContext _context;
        private readonly PCdynePBXSoundContext _pcontext;

        public VoiceMailService(SCdynePBXContext context, PCdynePBXSoundContext pcontext)
        {
            _context = context;
            _pcontext = pcontext;
        }

        public async Task<(List<VoiceMailDto>, int)> GetVoiceMailList(int userId, int pageNumber, int pageSize)
        {
            var list = new List<VoiceMailDto>();
            int totalCount = 0;

            var phoneUser = await _context.PhoneUsers.FindAsync(userId);

            if (phoneUser == null)
            {
                return (null, 0);
            }

            Guid userKey = phoneUser.UserKey;

            var messages = await _pcontext.Messages
                .AsNoTracking()
                .Where(x => x.Userkey == userKey)
                .ToListAsync();

            totalCount = messages.Count;

            if (pageSize > 0)
            {
                messages = messages
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();
            }

            foreach (var message in messages)
            {
                list.Add(VoiceMailDto.ToDto(message));
            }

            return (list, totalCount);
        }
    }
}
