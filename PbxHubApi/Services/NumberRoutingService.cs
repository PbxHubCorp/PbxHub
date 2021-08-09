using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PbxHubApi.Models.Contexts;
using PbxHubApi.Models.PbxModels;
using PbxHubApi.Common.Constants;
using PbxHubApi.Common.NumberRouteModels;
using PbxHubApi.Common.SharedModels;

namespace PbxHubApi.Services
{
    public interface INumberRoutingService
    {
        Task<NumberRoute> AddNumberPool(int clientid, NumberRoute nr);
        Task<(string Error, bool saved, NumberRoute nr)> EditNumberPool(int clientid, NumberRoute nr);
        Task<List<NumberRoute>> GetNumberRoutesByClientId(int clientId, int pageNumber, int pageSize);
        Task<int> GetNumberRoutesCount(int clientId);
        Task<NumberRoute> GetNumberRoute(int Routeid);
        Task<bool> DeleteNumberPool(int id);
        Task<NumberRoute> ToNumberRoute(NumberPool np);
        Task<List<PhoneNumber>> GetClientPhoneNumbers(int clientid);
        Task<bool> NumberPoolExists(int id);
        Task<CallerIdPool> GetCallerIdPool(int id);
        Task<List<CallerIdPool>> GetCallerIdPoolsByClientId(int clientId, int pageNumber, int pageSize);
        Task<int> GetCallerIdPoolsCount(int clientId);
        Task<CallerIdPool> PostCallerIdPool(CallerIdPool pool);
        Task<CallerIdPool> PutCallerIdPool(CallerIdPool pool);
        Task<bool> DeleteCallerIdPool(int poolid);
        Task<List<PoolType>> GetCallerIdPoolTypes();
        Task<bool> NumberPoolNameExists(int id);
    }

    public class NumberRoutingService : INumberRoutingService
    {
        private readonly CdynePBXContext _context;

        public NumberRoutingService(CdynePBXContext context)
        {
            _context = context;
        }

        #region NumberRoute
        public async Task<NumberRoute> AddNumberPool(int clientid, NumberRoute nr) //TODO : Make this Match EDIT better
        {
            var toadd = new NumberPool();
            if (nr.UserFirst == null && nr.Destination != null)
            {
                toadd.PhoneNumber = nr.PhoneNumber; //TODO: make sure we can clean this and reject the request if not. We can add the clean number method to the utility service and reject it at the controller level 
                toadd.CallerId = nr.CallerId != default ? nr.CallerId : default;
                toadd.ClientId = clientid;
                toadd.Description = !string.IsNullOrEmpty(nr.Description) ? nr.Description.Trim().Length > 20 ? nr.Description.Substring(0, 20) : nr.Description : default;
                toadd.AssignDate = DateTime.Now;
                if (nr.CallerIdPool != default)
                {
                    toadd.NumberPoolNameId = nr.CallerIdPool.PoolId;
                }

                switch ((DestinationTypes)nr.Destination.Type.id)
                {
                    case DestinationTypes.Unnasigned:
                        // nothing to assign just add what we have
                        break;
                    case DestinationTypes.AutoAttendant:
                        var dp = await _context.DialPlans
                            .Where(x => x.DialPlanId == nr.Destination.id)
                            .FirstOrDefaultAsync();

                        if (dp != null && dp.Type == (int)DestinationTypes.AutoAttendant)
                        {
                            toadd.DialPlanId = nr.Destination.id;
                        }
                        break;
                    case DestinationTypes.CallFlow:
                        var cf = await _context.DialPlans
                            .Where(x => x.DialPlanId == nr.Destination.id)
                            .FirstOrDefaultAsync();

                        if (cf != null && cf.Type == (int)DestinationTypes.CallFlow)
                        {
                            toadd.DialPlanId = nr.Destination.id;
                        }
                        break;
                    case DestinationTypes.User:
                        var user = await _context.PhoneUsers
                            .Where(x => x.UserId == nr.Destination.id)
                            .FirstOrDefaultAsync();

                        if (user != null)
                        {
                            toadd.UserId = nr.Destination.id;
                        }
                        break;
                    default:
                        //ADDLOG
                        break;
                }
                await _context.NumberPools.AddAsync(toadd);

            }
            else if (nr.UserFirst != null && nr.UserFirst.id != 0)
            {
                var user = await _context.PhoneUsers
                    .FindAsync(nr.UserFirst.id); // check if user is real 

                var dialplan = await _context.DialPlans
                    .Where(x => x.DialPlanId == nr.Destination.id && x.Type == nr.Destination.Type.id)
                    .FirstOrDefaultAsync(); // check if dial plan is real

                toadd.PhoneNumber = nr.PhoneNumber; //TODO: make sure we can clean this and reject the request if not. We can add the clean number method to the utility service and reject it at the controller level 
                toadd.CallerId = nr.CallerId != default ? nr.CallerId : default;
                toadd.Description = !string.IsNullOrEmpty(nr.Description) ? nr.Description.Trim().Length > 20 ? nr.Description.Substring(0, 20) : nr.Description : default;
                toadd.ClientId = clientid;
                toadd.DialPlanId = 96;
                toadd.UserId = user.UserId;
                toadd.AssignDate = DateTime.Now;
                if (nr.CallerIdPool != default)
                {
                    toadd.NumberPoolNameId = nr.CallerIdPool.PoolId;
                }

                var uservartoadd = new UserVariable();
                uservartoadd.UserId = nr.UserFirst.id;
                uservartoadd.VariableName = "userfirstdestination"; //MAYBEDO : Move to a settings file ? 
                uservartoadd.VariableValue = dialplan.DialPlanKey.ToString();
                await _context.NumberPools.AddAsync(toadd);
            }
            else
            {
                toadd.PhoneNumber = nr.PhoneNumber;
                toadd.ClientId = clientid;
                toadd.CallerId = nr.CallerId != default ? nr.CallerId : default;
                toadd.Description = !string.IsNullOrEmpty(nr.Description) ? nr.Description.Trim().Length > 20 ? nr.Description.Substring(0, 20) : nr.Description : default;
                if (nr.CallerIdPool != default)
                {
                    toadd.NumberPoolNameId = nr.CallerIdPool.PoolId;
                }
                await _context.NumberPools.AddAsync(toadd);
            }
            await _context.SaveChangesAsync();
            return await GetNumberRoute(toadd.NumberPoolId);
        }

        public async Task<(string Error, bool saved, NumberRoute nr)> EditNumberPool(int clientid, NumberRoute nr)
        {
            var toedit = await _context.NumberPools.FindAsync(nr.NumberRouteId);
            if (toedit == null)
            {
                return ("Number Route Does not Exist", false, nr);
            }

            if (nr.CallerIdPool != null)
            {
                var calleridpool = await _context.NumberPoolNames
                    .Where(x => x.ClientId == clientid && x.NumberPoolNameId == nr.CallerIdPool.PoolId)
                    .FirstOrDefaultAsync();

                if (calleridpool != null)
                {
                    toedit.NumberPoolNameId = nr.CallerIdPool.PoolId;
                }
                else
                {
                    return ("CallerID Pool Does not Exist", false, nr);
                }
            }
            else
            {
                toedit.NumberPoolNameId = default;
            }
            toedit.PhoneNumber = nr.PhoneNumber; //TODO: make sure we can clean this and reject the request if not. We can add the clean number method to the utility service and reject it at the controller level 
            toedit.CallerId = nr.CallerId != default ? nr.CallerId : default;
            toedit.Description = !string.IsNullOrEmpty(nr.Description) ? nr.Description.Trim().Length > 20 ? nr.Description.Substring(0, 20) : nr.Description : default;
            toedit.AssignDate = DateTime.Now;

            if (nr.UserFirst == null && nr.Destination != null)
            {
                if (toedit.UserId != null)
                {
                    toedit.UserId = default;
                }

                if (toedit.DialPlanId != nr.Destination.id)
                {
                    switch ((DestinationTypes)nr.Destination.Type.id)
                    {
                        case DestinationTypes.Unnasigned:
                            toedit.DialPlanId = default;
                            toedit.UserId = default;
                            break;
                        case DestinationTypes.AutoAttendant:
                            var dp = await _context.DialPlans
                                .Where(x => x.DialPlanId == nr.Destination.id)
                                .FirstOrDefaultAsync();

                            if (dp != null && dp.Type == (int)DestinationTypes.AutoAttendant)
                            {
                                toedit.DialPlanId = nr.Destination.id;
                            }
                            else
                            {
                                return ("Dial Plan Does not Exist", false, nr);
                            }
                            break;
                        case DestinationTypes.CallFlow:
                            var cf = await _context.DialPlans
                                .Where(x => x.DialPlanId == nr.Destination.id)
                                .FirstOrDefaultAsync();

                            if (cf != null && cf.Type == (int)DestinationTypes.CallFlow)
                            {
                                toedit.DialPlanId = nr.Destination.id;
                            }
                            else
                            {
                                return ("Call Flow Does not Exist", false, nr);
                            }
                            break;
                        case DestinationTypes.User:
                            if (toedit.DialPlanId != null)
                            {
                                toedit.DialPlanId = default;
                            }
                            var user = await _context.PhoneUsers
                                .Where(x => x.UserId == nr.Destination.id)
                                .FirstOrDefaultAsync();

                            if (user != null)
                            {
                                toedit.UserId = nr.Destination.id;
                            }
                            else
                            {
                                return ("User Does not Exist", false, nr);
                            }
                            break;
                        default:
                            //ADDLOG
                            break;
                    }
                    _context.Entry(toedit).State = EntityState.Modified;
                }
            }
            else if (nr.UserFirst != null && nr.UserFirst.id != 0 && nr.Destination != null)
            {
                if (toedit.UserId != nr.UserFirst.id)
                {
                    var user = await _context.PhoneUsers.FindAsync(nr.UserFirst.id);
                    if (user != null && user.ClientId == clientid)
                    {
                        toedit.UserId = user.UserId;
                    }
                    else
                    {
                        return ("User First User Does Not Exist", false, nr);
                    }
                }

                var dialplan = await _context.DialPlans
                    .Where(x => x.DialPlanId == nr.Destination.id && x.Type == nr.Destination.Type.id)
                    .FirstOrDefaultAsync();

                if (dialplan != null && dialplan.ClientId == clientid)
                {
                    toedit.DialPlanId = nr.Destination.id;
                }
                else
                {
                    return ("User First DialPlan Does Not Exist", false, nr);
                }

                var uservartoadd = await _context.UserVariables
                    .Where(x => x.UserId == nr.UserFirst.id && x.VariableName == "userfirstdestination")
                    .FirstOrDefaultAsync();

                if (uservartoadd == null)
                {
                    uservartoadd = new UserVariable();
                    uservartoadd.UserId = nr.UserFirst.id;
                    uservartoadd.VariableName = "userfirstdestination"; //MAYBEDO : Move to a settings file ? 
                    uservartoadd.VariableValue = dialplan.DialPlanKey.ToString();
                }
                else
                {
                    uservartoadd.VariableValue = dialplan.DialPlanKey.ToString();
                }
                var userfirstdialplan = await _context.DialPlans
                    .AsNoTracking()
                    .Where(x => x.DialPlanKey == Guid.Parse("D859D98D-7CD3-4516-ABF7-EFD02433442D"))
                    .FirstOrDefaultAsync();

                if (userfirstdialplan == null)
                {
                    return ("System DialPlan Error", false, nr);
                }
                else if (userfirstdialplan.Type != (int)DialplanType.System)
                {
                    return ("System DialPlan Error", false, nr);
                }
                toedit.DialPlanId = userfirstdialplan.DialPlanId;
                _context.Entry(toedit).State = EntityState.Modified;
            }
            else
            {
                _context.Entry(toedit).State = EntityState.Modified;
            }
            await _context.SaveChangesAsync();
            return ("none", true, await GetNumberRoute(toedit.NumberPoolId));
        }

        public async Task<List<NumberRoute>> GetNumberRoutesByClientId(int clientId, int pageNumber, int pageSize)
        {
            var ret = new List<NumberRoute>();
            var nps = await _context.NumberPools
                .AsNoTracking()
                .Where(x => x.ClientId == clientId)
                .ToListAsync();

            if (pageSize > 0)
            {
                nps = nps
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageNumber)
                    .ToList();
            }

            foreach (var x in nps)
            {
                ret.Add(await ToNumberRoute(x));
            }
            return ret;
        }

        public async Task<int> GetNumberRoutesCount(int clientId)
        {
            return await _context.NumberPools
                .AsNoTracking()
                .Where(x => x.ClientId == clientId)
                .CountAsync();
        }

        public async Task<NumberRoute> GetNumberRoute(int Routeid)
        {
            var np = await _context.NumberPools
                .AsNoTracking()
                .Where(x => x.NumberPoolId == Routeid)
                .FirstOrDefaultAsync();

            return await ToNumberRoute(np);
        }

        public async Task<bool> DeleteNumberPool(int id)
        {
            var numberPool = await _context.NumberPools.FindAsync(id);
            if (numberPool == null)
            {
                return false;
            }

            _context.NumberPools.Remove(numberPool);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<NumberRoute> ToNumberRoute(NumberPool np)
        {
            return await Task.Run(async () =>
            {
                var x = new NumberRoute();
                x.NumberRouteId = np.NumberPoolId;
                x.PhoneNumber = np.PhoneNumber;
                x.CallerId = np.CallerId;
                x.Description = np.Description != default ? np.Description : "Notes";
                if (np.NumberPoolNameId != default)
                {
                    x.CallerIdPool = await GetCallerIdPool((int)np.NumberPoolNameId);
                }

                if (np.DialPlanId != default && np.UserId != default)
                {
                    var user = _context.PhoneUsers
                        .Where(x => x.UserId == np.UserId)
                        .FirstOrDefault();

                    if (user != default)
                    {
                        x.UserFirst.id = user.UserId;
                        x.UserFirst.FirstName = user.FirstName;
                        x.UserFirst.LastName = user.LastName;
                    }

                    var dialplan = await _context.DialPlans.FindAsync(np.DialPlanId);
                    if (dialplan?.Type == (int)DialplanType.System && dialplan.DialPlanKey == Guid.Parse("D859D98D-7CD3-4516-ABF7-EFD02433442D"))
                    {
                        x.Destination = await GetUserFirstDestination(user.UserId);
                    }
                }
                else if (np.DialPlanId != default)
                {
                    var dialplan = await _context.DialPlans.FindAsync(np.DialPlanId);
                    if (dialplan?.Type != default)
                    {
                        x.Destination = await GetDestination((int)np.DialPlanId);
                    }
                }
                else if (np.UserId != default)
                {
                    x.Destination = await GetUserOnlyDestination(np.UserId);
                }
                else
                {
                    x.Destination = new Destination();
                    x.Destination.Type = new DestinationType(DestinationTypes.Unnasigned);
                    x.Destination.Name = DestinationTypes.Unnasigned.ToString();
                }
                x.ClientId = np.ClientId;
                return x;
            });
        }

        public async Task<List<PhoneNumber>> GetClientPhoneNumbers(int clientid)
        {
            var ret = await _context.PhoneNumbers
                .AsNoTracking()
                .Where(x => x.ClientId == clientid)
                .ToListAsync();

            if (ret.Count < 1)
            {
                ret = await _context.PhoneNumbers
                    .AsNoTracking()
                    .Where(x => x.ClientId == 1)
                    .ToListAsync();

                foreach (var x in ret)
                {
                    x.ClientId = clientid;
                }
            }

            return ret;
        }

        private async Task<Destination> GetUserOnlyDestination(int? userId)
        {
            var d = new Destination();
            var pu = await _context.PhoneUsers.FindAsync(userId);
            if (pu != null)
            {
                d.id = pu.UserId;
                d.Name = $"{pu.FirstName} {pu.LastName}";
                d.Type = new DestinationType(DestinationTypes.User);
            }
            return d;
        }

        private async Task<Destination> GetUserFirstDestination(int userId)
        {
            var d = new Destination();
            var uservar = await _context.UserVariables
                .AsNoTracking()
                .Where(x => x.UserId == userId && x.VariableName == "userfirstdestination")
                .Select(x => x.VariableValue)
                .FirstOrDefaultAsync();

            if (Guid.TryParse(uservar, out Guid result))
            {
                var dp = await _context.DialPlans
                    .AsNoTracking()
                    .Where(x => x.DialPlanKey == result)
                    .FirstOrDefaultAsync();

                d.id = dp.DialPlanId;
                d.Name = dp.PlanName;
                d.Type = new DestinationType((DestinationTypes)dp.Type);
            }
            return d;
        }

        private async Task<Destination> GetDestination(int id)
        {
            var d = new Destination();
            var dp = await _context.DialPlans
                .AsNoTracking()
                .Where(x => x.DialPlanId == id)
                .FirstOrDefaultAsync();

            d.id = dp.DialPlanId;
            d.Name = dp.PlanName;
            d.Type = new DestinationType((DestinationTypes)dp.Type);

            return d;
        }

        public async Task<bool> NumberPoolExists(int id)
        {
            return await _context.NumberPools
                .AnyAsync(x => x.NumberPoolId == id);
        }

        #endregion

        #region CallerIdPools
        public async Task<CallerIdPool> GetCallerIdPool(int id)
        {
            var cp = new CallerIdPool();
            var np = await _context.NumberPoolNames
                .AsNoTracking()
                .Where(x => x.NumberPoolNameId == id)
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

        public async Task<List<CallerIdPool>> GetCallerIdPoolsByClientId(int clientid, int pageNumber, int pageSize)
        {
            var ret = new List<CallerIdPool>();
            var npl = await _context.NumberPoolNames
                .AsNoTracking()
                .Where(x => x.ClientId == clientid && x.DialPlanId != default)
                .ToListAsync();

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
            return ret;
        }

        public async Task<int> GetCallerIdPoolsCount(int clientId)
        {
            return await _context.NumberPoolNames
                .AsNoTracking()
                .Where(x => x.ClientId == clientId && x.DialPlanId != default)
                .CountAsync();
        }

        public async Task<CallerIdPool> PostCallerIdPool(CallerIdPool pool)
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
            var (error1, specialargs1) = await UtilityService.SpecialArgsBuilder(Applications.NumberPool.ToString(), toadd);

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

            return await GetCallerIdPool(toadd.NumberPoolNameId);
        }

        public async Task<CallerIdPool> PutCallerIdPool(CallerIdPool pool)
        {
            //we can really only change the name and type so the dial plan doesnt need an edit.
            var toedit = await _context.NumberPoolNames.FindAsync(pool.PoolId);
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

            return await GetCallerIdPool(toedit.NumberPoolNameId);
        }

        public async Task<bool> DeleteCallerIdPool(int poolid)
        {
            var toremove = await _context.NumberPoolNames.FindAsync(poolid);

            //clean up NumberPools that used it
            var nrlist = await _context.NumberPools
                .Where(x => x.NumberPoolNameId == poolid)
                .ToListAsync();

            foreach (var x in nrlist)
            {
                x.NumberPoolNameId = default;
                _context.Entry(x).State = EntityState.Modified;
            }
            await _context.SaveChangesAsync();

            //clean up OutboundDialPlans that used it
            var odplist = await _context.OutboundDialPlans
                .Where(x => x.CallerIdnumberPoolId == poolid)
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

        public async Task<bool> NumberPoolNameExists(int id)
        {
            return await _context.NumberPoolNames
                .AnyAsync(x => x.NumberPoolNameId == id && x.DialPlanId != default);
        }
        #endregion
    }
}
