using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using PbxHubApi.Helpers;
using PbxHubApi.Common.Constants;
using PbxHubApi.Common.NumberRouteModels;
using PbxHubApi.Database.Contexts.SqlServer;
using PbxHubApi.Database.PbxModels;

namespace PbxHubApi.Services
{
    public interface ICallerIdPoolService
    {
        Task<(List<CallerIdPool>, int)> GetCallerIdPoolsByClientId(int clientId, int pageNumber, int pageSize, string searchText);
        Task<int> GetCallerIdPoolsCount(int clientId, string searchText);
        Task<CallerIdPool> CreateCallerIdPool(CallerIdPool pool);
        Task<CallerIdPool> GetCallerIdPoolById(int poolId);
        Task<CallerIdPool> UpdateCallerIdPool(int poolId, CallerIdPool pool);
        Task<bool> DeleteCallerIdPool(int poolId);
        Task<bool> CallerIdPoolExistsById(int poolId);
        Task<List<PoolType>> GetCallerIdPoolTypes();
    }

    public class CallerIdPoolService : ICallerIdPoolService
    {
        private readonly SCdynePBXContext _context;

        public CallerIdPoolService(SCdynePBXContext context)
        {
            _context = context;
        }

        public async Task<(List<CallerIdPool>, int)> GetCallerIdPoolsByClientId(int clientId, int pageNumber, int pageSize, string searchText)
        {
            var ret = new List<CallerIdPool>();
            var npl = await _context.NumberPoolNames
                .AsNoTracking()
                .Where(
                    x => x.ClientId == clientId &&
                    x.DialPlanId != default &&
                    (string.IsNullOrEmpty(searchText) || x.NumberPoolName1.ToLower().Contains(searchText.ToLower())))
                .ToListAsync();

            int totalCount = npl.Count;

            if (pageSize > 0)
            {
                npl = npl
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();
            }

            var nptl = await _context.NumberPoolTypes
                .AsNoTracking()
                .ToListAsync();

            foreach (var np in npl)
            {
                var cp = new CallerIdPool();
                cp.PoolId = np.NumberPoolNameId;
                cp.PoolName = np.NumberPoolName1;

                var pt = nptl
                    .Where(x => x.NumberPoolTypeId == np.DefaultNumberPoolTypeId)
                    .FirstOrDefault();

                cp.ClientId = np.ClientId;
                cp.PoolType.Id = pt.NumberPoolTypeId;
                cp.PoolType.Name = pt.NumberPoolTypeName;
                ret.Add(cp);
                cp = null;
            }
            return (ret, totalCount);
        }

        public async Task<int> GetCallerIdPoolsCount(int clientId, string searchText)
        {
            return await _context.NumberPoolNames
                .AsNoTracking()
                .Where(
                    x => x.ClientId == clientId &&
                    x.DialPlanId != default &&
                    (string.IsNullOrEmpty(searchText) || x.NumberPoolName1.ToLower().Contains(searchText.ToLower())))
                .CountAsync();
        }

        public async Task<CallerIdPool> CreateCallerIdPool(CallerIdPool pool)
        {
            try
            {
                // TODO: Add the ability to assign these to a user and make the dialplan to go back to the default dial plan after a system dial plan
                var toadd = new NumberPoolName();
                toadd.NumberPoolName1 = pool.PoolName;
                toadd.DefaultNumberPoolTypeId = (byte)pool.PoolType.Id;
                toadd.ClientId = pool.ClientId;
                _context.NumberPoolNames.Add(toadd);
                await _context.SaveChangesAsync();

                var dptoadd = new DialPlan();
                dptoadd.PlanName = toadd.NumberPoolName1;
                dptoadd.Type = (int)DialplanType.System;
                dptoadd.ClientId = toadd.ClientId;
                _context.DialPlans.Add(dptoadd);
                await _context.SaveChangesAsync();

                toadd.DialPlanId = dptoadd.DialPlanId;
                _context.Entry(toadd).State = EntityState.Modified;

                var dpml = new List<DialPlanMember>();
                var dpm1 = new DialPlanMember();
                var dpm2 = new DialPlanMember();
                dpm1.DialPlanId = dptoadd.DialPlanId;
                dpm1.ExtensionLineNum = 1;
                dpm1.Note = toadd.NumberPoolName1;
                dpm1.ApplicationId = (int)Applications.NumberPool;
                var (error1, specialargs1) = UtilityHelper.SpecialArgsBuilder(Applications.NumberPool.ToString(), toadd);

                dpm2.ExtensionLineNum = 2;
                if (!error1)
                {
                    dpm1.SpecialArgs = specialargs1;
                    dpml.Add(dpm1);
                }
                else
                {
                    dpm2.ExtensionLineNum = 1; // incase line one fails we can still have the user dial out. May require a manual fix in the db for now.
                    //ADDLOG: Add Logging Debug.WriteLine(specialargs)
                }

                dpm2.DialPlanId = dptoadd.DialPlanId;
                dpm2.Note = "Goto Default Dial Plan";
                dpm2.ApplicationId = (int)Applications.Goto;
                dpm2.SpecialArgs = $"dialplan=8dfebfb1-322c-46aa-a952-687551c99cdc"; // todo need to get this from somewhere
                dpml.Add(dpm2);

                _context.DialPlanMembers.AddRange(dpml);
                await _context.SaveChangesAsync();

                return await GetCallerIdPoolById(toadd.NumberPoolNameId);
            }
            catch (DbUpdateConcurrencyException)
            {
                return null;
            }
        }

        public async Task<CallerIdPool> GetCallerIdPoolById(int poolId)
        {
            var cp = new CallerIdPool();
            var np = await _context.NumberPoolNames
                .AsNoTracking()
                .Where(x => x.NumberPoolNameId == poolId)
                .FirstOrDefaultAsync();

            cp.PoolId = np.NumberPoolNameId;
            cp.PoolName = np.NumberPoolName1;
            cp.ClientId = np.ClientId;

            var pt = await _context.NumberPoolTypes
                .AsNoTracking()
                .Where(x => x.NumberPoolTypeId == np.DefaultNumberPoolTypeId)
                .FirstOrDefaultAsync();

            cp.PoolType.Id = pt.NumberPoolTypeId;
            cp.PoolType.Name = pt.NumberPoolTypeName;
            return cp;
        }

        public async Task<CallerIdPool> UpdateCallerIdPool(int poolId, CallerIdPool pool)
        {
            try
            {
                //we can really only change the name and type so the dial plan doesnt need an edit.
                var toedit = await _context.NumberPoolNames.FindAsync(poolId);
                bool edit = false;
                if (!string.IsNullOrEmpty(pool.PoolName))
                {
                    if (toedit.NumberPoolName1 != pool.PoolName)
                    {
                        toedit.NumberPoolName1 = pool.PoolName;
                        edit = true;
                        var dptoedit = await _context.DialPlans.FindAsync(toedit.DialPlanId);
                        dptoedit.PlanName = pool.PoolName;
                        _context.Entry(dptoedit).State = EntityState.Modified;
                    }
                }

                if (pool.PoolType != null)
                {
                    if (toedit.DefaultNumberPoolTypeId != pool.PoolType.Id)
                    {
                        toedit.DefaultNumberPoolTypeId = (byte)pool.PoolType.Id;
                        edit = true;
                    }
                }

                if (edit)
                {
                    _context.Entry(toedit).State = EntityState.Modified;
                    await _context.SaveChangesAsync();
                }

                return await GetCallerIdPoolById(toedit.NumberPoolNameId);
            }
            catch (DbUpdateConcurrencyException)
            {
                return null;
            }
        }

        public async Task<bool> DeleteCallerIdPool(int poolId)
        {
            try
            {
                var toremove = await _context.NumberPoolNames.FindAsync(poolId);

                //clean up NumberPools that used it
                var nrlist = await _context.NumberPools
                    .Where(x => x.NumberPoolNameId == poolId)
                    .ToListAsync();

                foreach (var x in nrlist)
                {
                    x.NumberPoolNameId = default;
                    _context.Entry(x).State = EntityState.Modified;
                }
                await _context.SaveChangesAsync();

                //clean up OutboundDialPlans that used it
                var odplist = await _context.OutboundDialPlans
                    .Where(x => x.CallerIdnumberPoolId == poolId)
                    .ToListAsync();

                foreach (var x in odplist)
                {
                    x.CallerIdnumberPoolId = default;
                    x.CallerIdnumberPoolTypeId = default;
                    _context.Entry(x).State = EntityState.Modified;
                }
                await _context.SaveChangesAsync();

                var dp = await _context.DialPlans
                    .Where(x => x.DialPlanId == toremove.DialPlanId)
                    .FirstOrDefaultAsync();

                var dpkey = dp.DialPlanKey;

                var defaultdialplan = await _context.DialPlans
                    .AsNoTracking()
                    .Where(x => x.DialPlanId == 11)
                    .FirstOrDefaultAsync();

                var users = await _context.PhoneUsers
                    .Where(x => x.DefaultDialPlan == dpkey)
                    .ToListAsync();

                foreach (var u in users)
                {
                    u.DefaultDialPlan = defaultdialplan.DialPlanKey;
                    _context.Entry(u).State = EntityState.Modified;
                }
                await _context.SaveChangesAsync();

                //Remove its DialPlan after the user incase it fails for some reason. We dont want users with an invalid dial plan
                if (dp != null)
                {
                    _context.DialPlans.Remove(dp);
                    await _context.SaveChangesAsync();
                }

                //Remove its DialPlanMembers
                var dpmlist = await _context.DialPlanMembers
                    .Where(x => x.DialPlanId == toremove.DialPlanId)
                    .ToArrayAsync();

                if (dpmlist.Length > 0)
                {
                    _context.DialPlanMembers.RemoveRange(dpmlist);
                    await _context.SaveChangesAsync();
                }

                _context.NumberPoolNames.Remove(toremove); // we remove it last incase the others throw an exception for some reason. 
                await _context.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateConcurrencyException)
            {
                return false;
            }
        }

        public async Task<bool> CallerIdPoolExistsById(int poolId)
        {
            return await _context.NumberPoolNames
                .AnyAsync(x => x.NumberPoolNameId == poolId && x.DialPlanId != default);
        }

        public async Task<List<PoolType>> GetCallerIdPoolTypes()
        {
            var ret = new List<PoolType>();
            var types = await _context.NumberPoolTypes.ToListAsync();

            foreach (var x in types)
            {
                ret.Add(new PoolType() { Id = x.NumberPoolTypeId, Name = x.NumberPoolTypeName });
            }

            return ret;
        }
    }
}
