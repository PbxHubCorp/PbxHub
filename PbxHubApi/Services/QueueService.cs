using Microsoft.EntityFrameworkCore;
using PbxHubApi.Models.Contexts;
using PbxHubApi.Models.PbxModels;
using PbxHubApi.Common.DtoModels;
using PbxHubApi.Common.QueueModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PbxHubApi.Services
{
    public interface IQueueService
    {
        Task<List<QueueDto>> GetQueuesByClientId(int clientId, int pageNumber, int pageSize);
        Task<int> GetQueuesCount(int clientId);
        Task<QueueDto> GetQueueDto(int id);
        Task<Pbxqueue> GetPbxQueue(int id);
        Task<List<QueueType>> GetQueueTypes();
        Task<bool> EditPbxqueue(int queueid, QueueDto pbxqueuedto);
        Task<QueueDto> PostPbxqueue(int clientid, QueueDto pbxqueuedto);
        Task<bool> DeletePbxqueue(int id);
        bool PbxqueueExists(int id);
        Task<List<QueueMemberDto>> GetMembers(int queueid);
        Task<List<UserDto>> GetEligibleMembers(int queueid);
        Task<List<QueueMemberDto>> AddMembers(int queueid, List<UserDto> Users);
        Task<bool> DeleteMember(int memberid);
        bool PbxqueueMemberExists(int memberid);
        Task<List<QueueSupervisor>> GetSupervisors(int queueid);
        Task<List<UserDto>> GetEligibleSupervisors(int queueid);
        Task<List<QueueSupervisor>> AddSupervisors(int queueid, List<UserDto> Users);
        Task<bool> DeleteSupervisor(int supervisorid);
        bool PbxqueueSupervisorExists(int supervisorid);
    }

    public class QueueService : IQueueService
    {
        private readonly CdynePBXContext _context;
        public QueueService(CdynePBXContext context)
        {
            _context = context;
        }

        public async Task<List<QueueDto>> GetQueuesByClientId(int clientId, int pageNumber, int pageSize)
        {
            var ret = new List<QueueDto>();
            var queues = await _context.Pbxqueues
                .Where(x => x.ClientId == clientId)
                .ToListAsync();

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
                toadd.QueueType = await _context.QueueTypes.FindAsync(q.QueueTypeId);
                ret.Add(toadd);
            }
            return ret;
        }

        public async Task<int> GetQueuesCount(int clientId)
        {
            return await _context.Pbxqueues
                .Where(x => x.ClientId == clientId)
                .CountAsync();
        }

        #region Queue

        public async Task<QueueDto> GetQueueDto(int id)
        {
            var queue = await _context.Pbxqueues.FindAsync(id);
            var ret = QueueDto.ToDto(queue);
            ret.QueueType = await _context.QueueTypes.FindAsync(queue.QueueTypeId);
            return ret;
        }

        public async Task<Pbxqueue> GetPbxQueue(int id)
        {
            return await _context.Pbxqueues.FindAsync(id);
        }

        public async Task<List<QueueType>> GetQueueTypes()
        {
            return await _context.QueueTypes
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<bool> EditPbxqueue(int queueid, QueueDto pbxqueuedto)
        {
            var pbxqueue = await GetPbxQueue(queueid);
            Merge(pbxqueuedto, ref pbxqueue);
            _context.Entry(pbxqueue).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateConcurrencyException)
            {
                return false; //ADDLOG
            }
        }

        public async Task<QueueDto> PostPbxqueue(int clientid, QueueDto pbxqueuedto)
        {
            var clientkey = await _context.Clients.FindAsync(clientid);
            var pbxqueue = QueueDto.FromDto(pbxqueuedto);
            pbxqueue.ClientId = clientid;
            pbxqueue.ClientKey = clientkey.LicenseKey;
            _context.Pbxqueues.Add(pbxqueue);
            await _context.SaveChangesAsync();
            return await GetQueueDto(pbxqueue.QueueId);
        }

        public async Task<bool> DeletePbxqueue(int id)
        {
            try
            {
                var memberlist = await _context.PbxqueueMembers
                    .Where(x => x.QueueId == id)
                    .ToListAsync();

                if (memberlist.Count > 0)
                {
                    _context.PbxqueueMembers.RemoveRange(memberlist);
                }
                var supervisorlist = await _context.PbxqueueSupervisors
                    .Where(x => x.QueueId == id)
                    .ToListAsync();

                if (supervisorlist.Count > 0)
                {
                    _context.PbxqueueSupervisors.RemoveRange(supervisorlist);
                }
                _context.Pbxqueues.Remove(await GetPbxQueue(id));
                await _context.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateConcurrencyException)
            {
                return false; //ADDLOG
            }
        }

        public bool PbxqueueExists(int id)
        {
            return _context.Pbxqueues.Any(e => e.QueueId == id);
        }

        private async Task<int> GetQueueClientID(int queueid)
        {
            return await _context.Pbxqueues
                .AsNoTracking()
                .Where(x => x.QueueId == queueid)
                .Select(x => x.ClientId)
                .FirstOrDefaultAsync();
        }

        private void Merge(QueueDto p, ref Pbxqueue q)
        {
            q.QueueKey = p.QueueKey;
            q.QueueName = p.QueueName;
            q.AppendCallerIdnameWith = p.AppendCallerIdnameWith;
            q.AllowFollowMe = p.AllowFollowMe;
            q.MaxQueueWait = p.MaxQueueWait;
            q.QueueTypeId = p.QueueType.QueueTypeId;
            q.OverrideRingTime = p.OverrideRingTime;
            q.AllowCallWaiting = p.AllowCallWaiting;
            q.NoAnswerAdvanceTimer = p.NoAnswerAdvanceTimer;
            q.WrapEnabled = p.WrapEnabled;
            q.WrapLength = p.WrapLength;
        }

        #endregion

        #region QueueMember

        public async Task<List<QueueMemberDto>> GetMembers(int queueid)
        {
            var clientid = await GetQueueClientID(queueid);

            var userlist = await _context.PhoneUsers
                .AsNoTracking()
                .Where(x => x.ClientId == clientid)
                .ToListAsync();

            var memberlist = await _context.PbxqueueMembers
                .AsNoTracking()
                .Where(x => x.QueueId == queueid)
                .ToListAsync();

            var ret = (from a in memberlist
                       join b in userlist on a.UserId equals b.UserId
                       select QueueMemberDto.Join(a, b)).ToList();

            return ret;
        }

        public async Task<List<UserDto>> GetEligibleMembers(int queueid)
        {
            var clientid = await GetQueueClientID(queueid);

            var memberlist = await _context.PbxqueueMembers
                .AsNoTracking()
                .Where(x => x.QueueId == queueid)
                .Select(x => x.UserId).ToListAsync();

            var userlist = await _context.PhoneUsers
                .AsNoTracking()
                .Where(x => !memberlist.Contains(x.UserId) && x.ClientId == clientid)
                .Select(x => UserDto.ToDto(x))
                .ToListAsync();

            return userlist;
        }

        public async Task<List<QueueMemberDto>> AddMembers(int queueid, List<UserDto> Users)
        {
            foreach (var x in Users)
            {
                var m = new PbxqueueMember
                {
                    QueueId = queueid,
                    UserId = (int)x.UserId,
                    EntryDate = DateTime.UtcNow
                };

                _context.PbxqueueMembers.Add(m);
                m = null;
            }

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                throw; //ADDLOG
            }

            var clientid = await GetQueueClientID(queueid);

            var userlist = _context.PhoneUsers
                .Where(x => x.ClientId == clientid)
                .Select(x => x)
                .ToListAsync().Result;

            var memberlist = _context.PbxqueueMembers
                .Where(x => x.QueueId == queueid)
                .Select(x => x)
                .ToListAsync().Result;

            var ret = (from a in memberlist
                       join b in userlist on a.UserId equals b.UserId
                       select QueueMemberDto.Join(a, b)).ToList();

            return ret;
        }

        public async Task<bool> DeleteMember(int memberid)
        {
            try
            {
                _context.PbxqueueMembers.Remove(await _context.PbxqueueMembers.FindAsync(memberid));
                await _context.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateConcurrencyException)
            {
                return false; //ADDLOG
            }
        }

        public bool PbxqueueMemberExists(int memberid)
        {
            return _context.PbxqueueMembers
                .Any(e => e.PbxqueueMemberId == memberid);
        }
        #endregion

        #region QueueSupervisor

        public async Task<List<QueueSupervisor>> GetSupervisors(int queueid)
        {

            var clientid = await GetQueueClientID(queueid);

            var userlist = await _context.PhoneUsers
                .AsNoTracking()
                .Where(x => x.ClientId == clientid)
                .ToListAsync();

            var memberlist = await _context.PbxqueueSupervisors
                .AsNoTracking()
                .Where(x => x.QueueId == queueid)
                .ToListAsync();

            var ret = (from a in memberlist
                       join b in userlist on a.UserId equals b.UserId
                       select QueueSupervisor.Join(a, b)).ToList();

            return ret;
        }

        public async Task<List<UserDto>> GetEligibleSupervisors(int queueid)
        {
            var clientid = await GetQueueClientID(queueid);

            var memberlist = await _context.PbxqueueSupervisors
                .AsNoTracking()
                .Where(x => x.QueueId == queueid)
                .Select(x => x.UserId)
                .ToListAsync();

            var userlist = await _context.PhoneUsers
                .Where(x => !memberlist.Contains(x.UserId) && x.ClientId == clientid)
                .Select(x => UserDto.ToDto(x))
                .ToListAsync();

            return userlist;
        }

        public async Task<List<QueueSupervisor>> AddSupervisors(int queueid, List<UserDto> Users)
        {
            foreach (var x in Users)
            {
                var m = new PbxqueueSupervisor
                {
                    PbxqueueSupervisorId = 0,
                    QueueId = queueid,
                    UserId = (int)x.UserId
                };

                _context.PbxqueueSupervisors.Add(m);
                m = null;
            }

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                throw; //ADDLOG
            }
            var clientid = await GetQueueClientID(queueid);

            var userlist = await _context.PhoneUsers
                .AsNoTracking()
                .Where(x => x.ClientId == clientid)
                .Select(x => x)
                .ToListAsync();

            var memberlist = await _context.PbxqueueSupervisors
                .AsNoTracking()
                .Where(x => x.QueueId == queueid)
                .Select(x => x)
                .ToListAsync();

            var ret = (from a in memberlist
                       join b in userlist on a.UserId equals b.UserId
                       select QueueSupervisor.Join(a, b)).ToList();

            return ret;
        }

        public async Task<bool> DeleteSupervisor(int supervisorid)
        {
            try
            {
                var s = await _context.PbxqueueSupervisors.FindAsync(supervisorid);
                _context.PbxqueueSupervisors.Remove(s);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateConcurrencyException)
            {
                return false; //ADDLOG
            }
        }

        public bool PbxqueueSupervisorExists(int supervisorid)
        {
            return _context.PbxqueueSupervisors
                .Any(e => e.PbxqueueSupervisorId == supervisorid);
        }
        #endregion
    }
}
