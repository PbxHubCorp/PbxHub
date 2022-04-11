using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using PbxHubApi.Common.QueueModels;
using PbxHubApi.Common.UserModels;
using PbxHubApi.Database.Contexts.SqlServer;
using PbxHubApi.Database.PbxModels;

namespace PbxHubApi.Services
{
    public interface IQueueService
    {
        Task<(List<QueueDto>, int)> GetQueuesByClientId(int clientId, int pageNumber, int pageSize, string searchText);
        Task<QueueDto> CreateQueue(int clientId, QueueDto queueDto);
        Task<QueueDto> GetQueueById(int queueId);
        Task<QueueDto> UpdateQueue(int queueId, QueueDto queueDto);
        Task<bool> DeleteQueue(int queueId);
        Task<bool> QueueExistsById(int queueId);
        Task<List<QueueTypeDto>> GetQueueTypes();
        Task<(List<QueueMemberDto>, int)> GetMembers(int queueId, int pageNumber, int pageSize);
        Task<(List<UserDto>, int)> GetEligibleMembers(int queueId, int pageNumber, int pageSize, string searchText);
        Task<List<QueueMemberDto>> AddMembers(int queueId, List<UserDto> Users);
        Task<bool> DeleteMember(int memberId);
        Task<bool> DeleteMember(int queueId, int userId);
        Task<bool> QueueMemberExistsById(int memberId);
        Task<(List<QueueSupervisorDto>, int)> GetSupervisors(int queueId, int pageNumber, int pageSize);
        Task<(List<UserDto>, int)> GetEligibleSupervisors(int queueId, int pageNumber, int pageSize, string searchText );
        Task<List<QueueSupervisorDto>> AddSupervisors(int queueId, List<UserDto> Users);
        Task<bool> DeleteSupervisor(int supervisorId);
        Task<bool> QueueSupervisorExistsById(int supervisorId);
    }

    public class QueueService : IQueueService
    {
        private readonly SCdynePBXContext _context;
        public QueueService(SCdynePBXContext context)
        {
            _context = context;
        }

        #region Queue

        public async Task<(List<QueueDto>, int)> GetQueuesByClientId(int clientId, int pageNumber, int pageSize, string searchText)
        {
            var ret = new List<QueueDto>();
            var queues = await _context.Pbxqueues
                .AsNoTracking()
                .Where(
                    x => x.ClientId == clientId &&
                    (string.IsNullOrEmpty(searchText) || x.QueueName.ToLower().Contains(searchText.ToLower())))
                .ToListAsync();

            int totalCount = queues.Count;

            if (pageSize > 0)
            {
                queues = queues
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();
            }

            foreach (var q in queues)
            {
                var toadd = QueueDto.ToDto(q);
                var queueType = await _context.QueueTypes.FindAsync(q.QueueTypeId);
                toadd.QueueType = QueueTypeDto.ToDto(queueType);
                ret.Add(toadd);
            }
            return (ret, totalCount);
        }

        public async Task<QueueDto> CreateQueue(int clientId, QueueDto queueDto)
        {
            try
            {
                var clientkey = await _context.Clients.FindAsync(clientId);
                var pbxqueue = QueueDto.FromDto(queueDto);
                pbxqueue.ClientId = clientId;
                pbxqueue.ClientKey = clientkey.LicenseKey;
                _context.Pbxqueues.Add(pbxqueue);
                await _context.SaveChangesAsync();
                return await GetQueueById(pbxqueue.QueueId);
            }
            catch (DbUpdateConcurrencyException)
            {
                return null;
            }
        }

        public async Task<QueueDto> GetQueueById(int queueId)
        {
            var queue = await _context.Pbxqueues.FindAsync(queueId);

            if (queue == null)
            {
                return null;
            }

            var ret = QueueDto.ToDto(queue);
            var queueType = await _context.QueueTypes.FindAsync(queue.QueueTypeId);
            ret.QueueType = QueueTypeDto.ToDto(queueType);
            return ret;
        }

        public async Task<QueueDto> UpdateQueue(int queueId, QueueDto queueDto)
        {
            try
            {
                var pbxqueue = await GetPbxQueue(queueId);
                QueueDto.Merge(queueDto, ref pbxqueue);
                _context.Entry(pbxqueue).State = EntityState.Modified;
                await _context.SaveChangesAsync();
                return await GetQueueById(queueId);
            }
            catch (DbUpdateConcurrencyException)
            {
                return null;
            }
        }

        public async Task<bool> DeleteQueue(int queueId)
        {
            try
            {
                var memberlist = await _context.PbxqueueMembers
                    .Where(x => x.QueueId == queueId)
                    .ToListAsync();

                if (memberlist.Count > 0)
                {
                    _context.PbxqueueMembers.RemoveRange(memberlist);
                }

                var supervisorlist = await _context.PbxqueueSupervisors
                    .Where(x => x.QueueId == queueId)
                    .ToListAsync();

                if (supervisorlist.Count > 0)
                {
                    _context.PbxqueueSupervisors.RemoveRange(supervisorlist);
                }

                _context.Pbxqueues.Remove(await GetPbxQueue(queueId));
                await _context.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateConcurrencyException)
            {
                return false; //ADDLOG
            }
        }

        public async Task<bool> QueueExistsById(int queueId)
        {
            return await _context.Pbxqueues
                .AnyAsync(e => e.QueueId == queueId);
        }

        public async Task<List<QueueTypeDto>> GetQueueTypes()
        {
            List<QueueTypeDto> ret = new List<QueueTypeDto>();

            var types = await _context.QueueTypes
                .AsNoTracking()
                .ToListAsync();

            foreach(var type in types)
            {
                ret.Add(QueueTypeDto.ToDto(type));
            }

            return ret;
        }

        #endregion

        #region QueueMember

        public async Task<(List<QueueMemberDto>, int)> GetMembers(int queueId, int pageNumber, int pageSize)
        {
            var clientid = await GetQueueClientID(queueId);

            var userlist = await _context.PhoneUsers
                .AsNoTracking()
                .Where(x => x.ClientId == clientid)
                .ToListAsync();

            var memberlist = await _context.PbxqueueMembers
                .AsNoTracking()
                .Where(x => x.QueueId == queueId)
                .ToListAsync();

            var ret = (from a in memberlist
                       join b in userlist on a.UserId equals b.UserId
                       select QueueMemberDto.ToDto(a, b)).ToList();

            int totalCount = ret.Count;

            if (pageSize > 0)
            {
                ret = ret
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();
            }

            return (ret, totalCount);
        }

        public async Task<(List<UserDto>, int)> GetEligibleMembers(int queueId, int pageNumber, int pageSize, string searchText)
        {
            var clientid = await GetQueueClientID(queueId);

            var memberlist = await _context.PbxqueueMembers
                .AsNoTracking()
                .Where(x => x.QueueId == queueId)
                .Select(x => x.UserId)
                .ToListAsync();

            var userlist = await _context.PhoneUsers
                .AsNoTracking()
                .Where(
                    x => !memberlist.Contains(x.UserId) &&
                    x.ClientId == clientid &&
                    (string.IsNullOrEmpty(searchText) || x.FirstName.ToLower().Contains(searchText.ToLower()) || x.LastName.ToLower().Contains(searchText.ToLower())))
                .Select(x => UserDto.ToDto(x))
                .ToListAsync();

            int totalCount = userlist.Count;

            if (pageSize > 0)
            {
                userlist = userlist
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();
            }

            return (userlist, totalCount);
        }

        public async Task<List<QueueMemberDto>> AddMembers(int queueId, List<UserDto> Users)
        {
            try
            {
                foreach (var x in Users)
                {
                    var m = new PbxqueueMember
                    {
                        QueueId = queueId,
                        UserId = (int)x.UserId,
                        EntryDate = DateTime.UtcNow
                    };

                    _context.PbxqueueMembers.Add(m);
                    m = null;
                }
                await _context.SaveChangesAsync();

                var clientid = await GetQueueClientID(queueId);

                var userlist = _context.PhoneUsers
                    .Where(x => x.ClientId == clientid)
                    .Select(x => x)
                    .ToListAsync().Result;

                var memberlist = _context.PbxqueueMembers
                    .Where(x => x.QueueId == queueId)
                    .Select(x => x)
                    .ToListAsync().Result;

                var ret = (from a in memberlist
                           join b in userlist on a.UserId equals b.UserId
                           select QueueMemberDto.ToDto(a, b)).ToList();

                return ret;
            }
            catch (DbUpdateConcurrencyException)
            {
                return null;
            }
        }

        public async Task<bool> DeleteMember(int memberId)
        {
            try
            {
                _context.PbxqueueMembers.Remove(await _context.PbxqueueMembers.FindAsync(memberId));
                await _context.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateConcurrencyException)
            {
                return false; //ADDLOG
            }
        }

        public async Task<bool> DeleteMember(int queueId, int userId)
        {
            try
            {
                var member = await _context.PbxqueueMembers
                    .FirstOrDefaultAsync(x => x.QueueId == queueId && x.UserId == userId);

                return await DeleteMember(member.PbxqueueMemberId);
            }
            catch (DbUpdateConcurrencyException)
            {
                return false;
            }
        }

        public async Task<bool> QueueMemberExistsById(int memberId)
        {
            return await _context.PbxqueueMembers
                .AnyAsync(e => e.PbxqueueMemberId == memberId);
        }

        #endregion

        #region QueueSupervisor

        public async Task<(List<QueueSupervisorDto>, int)> GetSupervisors(int queueId, int pageNumber, int pageSize)
        {

            var clientid = await GetQueueClientID(queueId);

            var userlist = await _context.PhoneUsers
                .AsNoTracking()
                .Where(x => x.ClientId == clientid)
                .ToListAsync();

            var memberlist = await _context.PbxqueueSupervisors
                .AsNoTracking()
                .Where(x => x.QueueId == queueId)
                .ToListAsync();

            var ret = (from a in memberlist
                       join b in userlist on a.UserId equals b.UserId
                       select QueueSupervisorDto.ToDto(a, b)).ToList();

            int totalCount = ret.Count;

            if (pageSize > 0)
            {
                ret = ret
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();
            }

            return (ret, totalCount);
        }

        public async Task<(List<UserDto>, int)> GetEligibleSupervisors(int queueId, int pageNumber, int pageSize, string searchText)
        {
            var clientId = await GetQueueClientID(queueId);

            var memberList = await _context.PbxqueueSupervisors
                .AsNoTracking()
                .Where(x => x.QueueId == queueId)
                .Select(x => x.UserId)
                .ToListAsync();

            int lt_id = _context.UserLicenseTypes
                .AsNoTracking()
                .Where(x => String.Equals(x.Description, "MidLevel", StringComparison.InvariantCultureIgnoreCase))
                .Select(x => x.LicenseTypeId)
                .FirstOrDefault();

            var userlist = await _context.PhoneUsers
                .Where(
                    x => !memberList.Contains(x.UserId) &&
                    x.ClientId == clientId &&
                    x.LicenseType != lt_id &&
                    (string.IsNullOrEmpty(searchText) || x.FirstName.ToLower().Contains(searchText.ToLower()) || x.LastName.ToLower().Contains(searchText.ToLower())))
                .Select(x => UserDto.ToDto(x))
                .ToListAsync();

            int totalCount = userlist.Count;

            if (pageSize > 0)
            {
                userlist = userlist
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();
            }

            return (userlist, totalCount);
        }

        public async Task<List<QueueSupervisorDto>> AddSupervisors(int queueId, List<UserDto> Users)
        {
            try
            {
                foreach (var x in Users)
                {
                    var m = new PbxqueueSupervisor
                    {
                        PbxqueueSupervisorId = 0,
                        QueueId = queueId,
                        UserId = (int)x.UserId
                    };

                    _context.PbxqueueSupervisors.Add(m);
                    m = null;
                }

                await _context.SaveChangesAsync();

                var clientId = await GetQueueClientID(queueId);
                var userList = await _context.PhoneUsers
                    .AsNoTracking()
                    .Where(x => x.ClientId == clientId)
                    .Select(x => x)
                    .ToListAsync();
                var memberList = await _context.PbxqueueSupervisors
                    .AsNoTracking()
                    .Where(x => x.QueueId == queueId)
                    .Select(x => x)
                    .ToListAsync();

                var ret = (from a in memberList
                           join b in userList on a.UserId equals b.UserId
                           select QueueSupervisorDto.ToDto(a, b)).ToList();

                return ret;
            }
            catch (DbUpdateConcurrencyException)
            {
                return null;
            }
        }

        public async Task<bool> DeleteSupervisor(int supervisorId)
        {
            try
            {
                var s = await _context.PbxqueueSupervisors.FindAsync(supervisorId);
                _context.PbxqueueSupervisors.Remove(s);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateConcurrencyException)
            {
                return false; //ADDLOG
            }
        }

        public async Task<bool> QueueSupervisorExistsById(int supervisorId)
        {
            return await _context.PbxqueueSupervisors
                .AnyAsync(e => e.PbxqueueSupervisorId == supervisorId);
        }

        #endregion

        private async Task<Pbxqueue> GetPbxQueue(int queueId)
        {
            return await _context.Pbxqueues
                .FindAsync(queueId);
        }

        private async Task<int> GetQueueClientID(int queueId)
        {
            return await _context.Pbxqueues
                .AsNoTracking()
                .Where(x => x.QueueId == queueId)
                .Select(x => x.ClientId)
                .FirstOrDefaultAsync();
        }
    }
}
