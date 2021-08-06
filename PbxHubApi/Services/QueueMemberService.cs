using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PbxHubApi.Common.DtoModels;
using PbxHubApi.Models.Contexts;
using PbxHubApi.Models.PbxModels;


namespace PbxHubApi.Services
{
    public interface IQueueMemberService
    {
        Task<QueueMemberDto> CreateQueueMember(QueueMemberDto queueMemberDto);
        Task<QueueMemberDto> GetById(int memberId);
        Task<QueueMemberDto> UpdateQueueMember(int memberId, QueueMemberDto queueMemberDto);
        Task<bool> DeleteQueueMember(int memberId);
        Task<bool> IsExistQueueMember(int memberId);
    }

    public class QueueMemberService : IQueueMemberService
    {
        private readonly CdynePBXContext _context;

        public QueueMemberService(CdynePBXContext context)
        {
            _context = context;
        }

        public async Task<QueueMemberDto> CreateQueueMember(QueueMemberDto queueMemberDto)
        {
            var pbxqueueMember = QueueMemberDto.FromDto(queueMemberDto);

            _context.PbxqueueMembers.Add(pbxqueueMember);
            await _context.SaveChangesAsync();

            return await GetById(pbxqueueMember.PbxqueueMemberId);
        }

        public async Task<QueueMemberDto> GetById(int memberId)
        {
            var pbxQueueMember = await _context.PbxqueueMembers.FindAsync(memberId);
            return QueueMemberDto.ToDto(pbxQueueMember);
        }

        public async Task<QueueMemberDto> UpdateQueueMember(int memberId, QueueMemberDto queueMemberDto)
        {
            var actualmemeber = await _context.PbxqueueMembers.FindAsync(memberId);
            QueueMemberDto.Update(queueMemberDto, ref actualmemeber);
            _context.Entry(actualmemeber).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
            }

            return await GetById(memberId);
        }

        public async Task<bool> DeleteQueueMember(int memberId)
        {
            var pbxqueueMember = await _context.PbxqueueMembers.FindAsync(memberId);
            if (pbxqueueMember == null)
            {
                return false;
            }

            _context.PbxqueueMembers.Remove(pbxqueueMember);

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> IsExistQueueMember(int memberId)
        {
            return await _context.PbxqueueMembers
                .AnyAsync(x => x.PbxqueueMemberId == memberId);
        }
    }
}
