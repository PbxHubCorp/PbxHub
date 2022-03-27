using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using PbxHubApi.Common.QueueModels;
using PbxHubApi.Database.Contexts.SqlServer;

namespace PbxHubApi.Services
{
    public interface IQueueMemberService
    {
        Task<QueueMemberDto> CreateQueueMember(QueueMemberDto queueMemberDto);
        Task<QueueMemberDto> GetQueueMemberById(int memberId);
        Task<QueueMemberDto> UpdateQueueMember(int memberId, QueueMemberDto queueMemberDto);
        Task<bool> DeleteQueueMember(int memberId);
        Task<bool> QueueMemberExistsById(int memberId);
    }

    public class QueueMemberService : IQueueMemberService
    {
        private readonly SCdynePBXContext _context;

        public QueueMemberService(SCdynePBXContext context)
        {
            _context = context;
        }

        public async Task<QueueMemberDto> CreateQueueMember(QueueMemberDto queueMemberDto)
        {
            try
            {
                var pbxqueueMember = QueueMemberDto.FromDto(queueMemberDto);

                _context.PbxqueueMembers.Add(pbxqueueMember);
                await _context.SaveChangesAsync();

                return await GetQueueMemberById(pbxqueueMember.PbxqueueMemberId);
            }
            catch (DbUpdateConcurrencyException)
            {
                return null;
            }
        }

        public async Task<QueueMemberDto> GetQueueMemberById(int memberId)
        {
            var pbxQueueMember = await _context.PbxqueueMembers.FindAsync(memberId);

            if (pbxQueueMember == null)
            {
                return null;
            }

            return QueueMemberDto.ToDto(pbxQueueMember);
        }

        public async Task<QueueMemberDto> UpdateQueueMember(int memberId, QueueMemberDto queueMemberDto)
        {
            try
            {
                var actualmemeber = await _context.PbxqueueMembers.FindAsync(memberId);
                QueueMemberDto.Merge(queueMemberDto, ref actualmemeber);
                _context.Entry(actualmemeber).State = EntityState.Modified;
                await _context.SaveChangesAsync();
                return await GetQueueMemberById(memberId);
            }
            catch (DbUpdateConcurrencyException)
            {
                return null;
            }
        }

        public async Task<bool> DeleteQueueMember(int memberId)
        {
            try
            {
                var pbxqueueMember = await _context.PbxqueueMembers.FindAsync(memberId);
                _context.PbxqueueMembers.Remove(pbxqueueMember);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateConcurrencyException)
            {
                return false;
            }
        }

        public async Task<bool> QueueMemberExistsById(int memberId)
        {
            return await _context.PbxqueueMembers
                .AnyAsync(x => x.PbxqueueMemberId == memberId);
        }
    }
}
