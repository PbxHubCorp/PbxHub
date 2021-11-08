using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using PbxHubApi.Helpers;
using PbxHubApi.Common.CallFlowModels;
using PbxHubApi.Common.Constants;
using PbxHubApi.Common.SharedModels;
using PbxHubApi.Database.Contexts.SqlServer;
using PbxHubApi.Database.PbxModels;

namespace PbxHubApi.Services
{
    public interface ICallFlowService
    {
        Task<(List<CallFlow>, int)> GetCallFlowsByClientId(int clientId, int pageNumber, int pageSize, string searchText);
        Task<int> GetCallFlowsCount(int clientId, string searchText);
        Task<CallFlow> CreateCallFlow(CallFlow ncf);
        Task<CallFlow> GetCallFlowById(int cfId);
        Task<CallFlow> UpdateCallFlow(int cfId, CallFlow cf);
        Task<bool> DeleteCallFlow(int cfId);
        Task<bool> CallFlowExistsById(int cfId);
        Task<CallFlow> AddExtension(int cfId, Extension ext);
        Task<CallFlow> UpdateExtension(int cfId, List<Extension> extList);
        Task<CallFlow> DeleteExtension(int cfId, string extensionName);
        Task<bool> ExtensionExistsByName(int cfId, string extensionName);
        Task<CallFlow> AddStep(int cfId, Step s);
        Task<CallFlow> UpdateStep(int cfId, Step s);
        Task<CallFlow> DeleteStep(int cfId, int stepId);
        Task<bool> StepExistsById(int stepId);
        Task<CallFlow> GetCallFlowTemplate(int clientId);
        Task<List<DestinationType>> GetDetinationTypes();
    }

    public class CallFlowService : ICallFlowService
    {
        private readonly SCdynePBXContext _context;
        public CallFlowService(SCdynePBXContext context)
        {
            _context = context;
        }

        public async Task<(List<CallFlow>, int)> GetCallFlowsByClientId(int clientId, int pageNumber, int pageSize, string searchText)
        {
            var ret = new List<CallFlow>();
            var dialplanidlist = await _context.DialPlans
                .AsNoTracking()
                .Where(
                    x => x.ClientId == clientId && 
                    x.Type == (int)DialplanType.CallFlow && 
                    (string.IsNullOrEmpty(searchText) || x.PlanName.ToLower().Contains(searchText.ToLower())))
                .Select(x => x.DialPlanId)
                .ToListAsync();

            int totalCount = dialplanidlist.Count;

            if (pageSize > 0)
            {
                dialplanidlist = dialplanidlist
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();
            }

            if (dialplanidlist.Count > 0)
            {
                foreach (var x in dialplanidlist)
                {
                    var aa = await GetCallFlowById(x);
                    ret.Add(aa);
                }
            }
            return (ret, totalCount);
        }

        public async Task<int> GetCallFlowsCount(int clientId, string searchText)
        {
            return await _context.DialPlans
                .AsNoTracking()
                .Where(
                    x => x.ClientId == clientId &&
                    x.Type == (int)DialplanType.CallFlow &&
                    (string.IsNullOrEmpty(searchText) || x.PlanName.ToLower().Contains(searchText.ToLower())))
                .CountAsync();
        }

        public async Task<CallFlow> CreateCallFlow(CallFlow ncf)
        {
            try
            {
                var ret = new CallFlow();

                DialPlan dp = new DialPlan(); // this dialplan becomes the tracked entity and has the updated info after changes are saved
                dp.DialPlanId = default;
                dp.ClientId = ncf.ClientId;
                dp.PlanName = ncf.Name;
                dp.Type = (int)DialplanType.CallFlow;
                dp.TimeZoneId = ncf.TimeZone.PbxTimeZoneId;
                _context.DialPlans.Add(dp);
                await _context.SaveChangesAsync();

                //need to create the defaults that the client doesn't see first
                var templateDialPlanId = _context.DialPlanTemplates
                    .AsNoTracking()
                    .Where(x => x.DialPlanTemplateId == 2 && x.DialPlanTypeId == (int)DialplanType.CallFlow)
                    .Select(x => x.DialPlanId)
                    .FirstOrDefault();

                var memberlist = await _context.DialPlanMembers
                    .AsNoTracking()
                    .Where(x => x.DialPlanId == templateDialPlanId && x.DialPlanExtension == default)
                    .ToListAsync();

                foreach (var x in memberlist)
                {
                    if (x.DialPlanExtension != default)
                    {
                        continue;
                    }
                    x.PlanMemberId = default;
                    x.DialPlanId = dp.DialPlanId;
                    x.EntryDate = default;
                }

                //now for their actual steps
                foreach (var s in ncf.Steps)
                {
                    var dpm = await DialPlanMemberFromStep(dp.DialPlanId, s);
                    memberlist.Add(dpm);
                }
                _context.DialPlanMembers.AddRange(memberlist);
                await _context.SaveChangesAsync();

                return await GetCallFlowById(dp.DialPlanId);
            }
            catch (DbUpdateConcurrencyException)
            {
                return null;
            }
        }

        public async Task<CallFlow> GetCallFlowById(int cfId)
        {
            var ret = new CallFlow();

            var dp = await _context.DialPlans
                .AsNoTracking()
                .Where(x => x.DialPlanId == cfId)
                .FirstOrDefaultAsync();

            if (dp == null)
            {
                //ADDLOG DialPlan error
                return ret;
            }

            ret.ClientId = (int)dp.ClientId;

            var timeZone = await _context.PbxTimeZones
                .AsNoTracking().Where(x => x.PbxTimeZoneId == dp.TimeZoneId)
                .FirstOrDefaultAsync();

            ret.TimeZone = PbxTimeZoneDto.ToDto(timeZone);

            var dpm = await _context.DialPlanMembers
                .AsNoTracking()
                .Where(x => x.DialPlanId == dp.DialPlanId)
                .ToListAsync();

            if (dpm == null)
            {
                //ADDLOG DialPlanMember error
                return ret;
            }

            ret.id = dp.DialPlanId;
            ret.Name = dp.PlanName;
            ret.Extensions = await GetExtensions(dp.DialPlanId);

            foreach (var x in dpm)
            {
                if (x.DialPlanExtension == default)
                {
                    continue;
                }
                ret.Steps.Add(await DialPlanMemberToStep(x, (int)dp.ClientId));
            }

            return ret;
        }

        public async Task<CallFlow> UpdateCallFlow(int cfId, CallFlow cf)
        {
            try
            {
                var dptoedit = await _context.DialPlans.FindAsync(cfId);
                dptoedit.PlanName = dptoedit.PlanName == cf.Name ? dptoedit.PlanName : cf.Name;
                dptoedit.TimeZoneId = dptoedit.TimeZoneId == cf.TimeZone.PbxTimeZoneId ? dptoedit.TimeZoneId : cf.TimeZone.PbxTimeZoneId;
                _context.Entry(dptoedit).State = EntityState.Modified;
                await _context.SaveChangesAsync();
                return await GetCallFlowById(cfId);
            }
            catch (DbUpdateConcurrencyException)
            {
                return null;
            }
        }

        public async Task<bool> DeleteCallFlow(int cfId)
        {
            try
            {
                var list = await _context.NumberPools
                    .Where(x => x.DialPlanId == cfId)
                    .ToListAsync();

                if (list.Count > 0)
                {
                    foreach (var x in list)
                    {
                        x.DialPlanId = default;
                        x.UserId = default;
                    }
                }

                var dptoremove = await _context.DialPlans.FindAsync(cfId);

                if (dptoremove == null)
                {
                    return false;
                }

                var dpmstoremove = await _context.DialPlanMembers
                    .Where(x => x.DialPlanId == cfId)
                    .ToListAsync();

                if (dptoremove != null)
                {
                    _context.DialPlanMembers.RemoveRange(dpmstoremove);
                }

                _context.DialPlans.Remove(dptoremove);
                await _context.SaveChangesAsync();
                
                return true;
            }
            catch (DbUpdateConcurrencyException)
            {
                return false;
            }
        }

        public async Task<bool> CallFlowExistsById(int cfId)
        {
            return await _context.DialPlans
                .AnyAsync(x => x.DialPlanId == cfId);
        }

        public async Task<CallFlow> AddExtension(int cfId, Extension ext)
        {
            //already checked if its a duplicate in the controller so just add it with a no-op
            var dpm = new DialPlanMember
            {
                ApplicationId = (int)Applications.NoOp,
                DialPlanExtension = ext.Name.Trim().ToLower(),
                DialPlanId = cfId,
                ExtensionLineNum = 1,
                Note = Applications.NoOp.ToString()
            };

            _context.DialPlanMembers.Add(dpm);
            await _context.SaveChangesAsync();

            return await GetCallFlowById(cfId);
        }

        public async Task<CallFlow> UpdateExtension(int cfId, List<Extension> extList)
        {
            try
            {
                //already checked if its a duplicate in the controller so just change them
                var oldext = extList[0];
                var newext = extList[1];

                var memberlist = await _context.DialPlanMembers
                    .Where(x => x.DialPlanId == cfId && x.DialPlanExtension == oldext.Name)
                    .ToListAsync();

                foreach (var x in memberlist)
                {
                    x.DialPlanExtension = newext.Name.Trim().ToLower();
                    _context.Entry(x).State = EntityState.Modified;
                }

                await _context.SaveChangesAsync();

                if (oldext.Name == "start")
                {
                    await AddExtension(cfId, new Extension { Name = "start" });
                }

                return await GetCallFlowById(cfId);
            }
            catch (DbUpdateConcurrencyException)
            {
                return null;
            }
        }

        public async Task<CallFlow> DeleteExtension(int cfId, string extensionName)
        {
            try
            {
                //already checked if its a duplicate in the controller so just remove them
                var memberlist = await _context.DialPlanMembers
                    .Where(x => x.DialPlanId == cfId && x.DialPlanExtension == extensionName)
                    .ToListAsync();

                _context.DialPlanMembers.RemoveRange(memberlist);
                await _context.SaveChangesAsync();

                if (extensionName == "start")
                {
                    await AddExtension(cfId, new Extension { Name = "start" });
                }

                return await GetCallFlowById(cfId);
            }
            catch (DbUpdateConcurrencyException)
            {
                return null;
            }
        }

        public async Task<bool> ExtensionExistsByName(int cfId, string extensionName)
        {
            return await _context.DialPlanMembers
                .AnyAsync(x => x.DialPlanId == cfId && x.DialPlanExtension == extensionName);
        }

        public async Task<CallFlow> AddStep(int cfId, Step s)
        {
            try
            {
                //check extension and step number to see if others need to be adjusted
                var match = _context.DialPlanMembers
                    .Any(x => x.DialPlanId == cfId && x.DialPlanExtension == s.StepExtension.Name && x.ExtensionLineNum == s.StepNumber);

                if (match)
                {
                    var memberlist = await _context.DialPlanMembers
                        .Where(x => x.DialPlanId == cfId && x.DialPlanExtension == s.StepExtension.Name)
                        .ToListAsync();

                    foreach (var item in memberlist)
                    {
                        if (item.ExtensionLineNum < s.StepNumber)
                        {
                            continue;
                        }

                        item.ExtensionLineNum++;
                        _context.Entry(item).State = EntityState.Modified;
                    }
                    await _context.SaveChangesAsync();
                }

                var dpm = await DialPlanMemberFromStep(cfId, s);
                _context.DialPlanMembers.Add(dpm);
                await _context.SaveChangesAsync();
                return await GetCallFlowById(cfId);
            }
            catch (DbUpdateConcurrencyException)
            {
                return null;
            }
        }

        public async Task<CallFlow> UpdateStep(int cfId, Step s)
        {
            try
            {
                var dpmtoedit = await _context.DialPlanMembers
                    .Where(x => x.PlanMemberId == s.Id)
                    .FirstOrDefaultAsync();

                var newdpm = await DialPlanMemberFromStep(cfId, s);

                dpmtoedit.ApplicationId = newdpm.ApplicationId;
                dpmtoedit.Note = newdpm.Note;
                dpmtoedit.SpecialArgs = newdpm.SpecialArgs;

                _context.Entry(dpmtoedit).State = EntityState.Modified;
                await _context.SaveChangesAsync();
                return await GetCallFlowById(cfId);
            }
            catch (DbUpdateConcurrencyException)
            {
                return null;
            }
        }

        public async Task<CallFlow> DeleteStep(int cfId, int stepId)
        {
            try
            {
                var dptoremove = await _context.DialPlanMembers
                    .Where(x => x.PlanMemberId == stepId)
                    .FirstOrDefaultAsync();

                if (dptoremove == null)
                {
                    return await GetCallFlowById(cfId);
                }

                if (dptoremove.DialPlanExtension == "start" && dptoremove.ExtensionLineNum == 1)
                {
                    return await GetCallFlowById(cfId); // can not delete the only step in the start extension 
                }

                var list = await _context.DialPlanMembers
                    .AsNoTracking()
                    .Where(x => x.DialPlanId == cfId && x.DialPlanExtension == dptoremove.DialPlanExtension)
                    .Select(x => x.ExtensionLineNum)
                    .OrderByDescending(x => x)
                    .ToListAsync();

                if (list != null)
                {
                    short max = list.Max();
                    if (dptoremove.ExtensionLineNum == max) // then just remove it we already checked if it was the only non removeable one
                    {
                        _context.DialPlanMembers.Remove(dptoremove);
                        await _context.SaveChangesAsync();
                    }
                    else //remove it first, then we have some things to adjust
                    {
                        _context.DialPlanMembers.Remove(dptoremove);
                        await _context.SaveChangesAsync();

                        var memberlist = await _context.DialPlanMembers
                            .Where(x => x.DialPlanId == cfId && x.DialPlanExtension == dptoremove.DialPlanExtension)
                            .ToListAsync();

                        foreach (var item in memberlist)
                        {
                            if (item.ExtensionLineNum < dptoremove.ExtensionLineNum)
                            {
                                continue;
                            }

                            item.ExtensionLineNum--;
                            _context.Entry(item).State = EntityState.Modified;
                        }
                        await _context.SaveChangesAsync();
                    }
                }
                else
                {
                    //ADDLOG dialplan does not exist ? shouldn't ever happen unless someone is meddling in the database or breaks something in the API
                    throw new NotImplementedException();
                }
                return await GetCallFlowById(cfId);
            }
            catch (DbUpdateConcurrencyException)
            {
                return null;
            }
        }

        public async Task<bool> StepExistsById(int stepId)
        {
            return await _context.DialPlanMembers
                .AnyAsync(x => x.PlanMemberId == stepId);
        }

        public async Task<CallFlow> GetCallFlowTemplate(int clientId)
        {
            var templateDialPlanId = _context.DialPlanTemplates
                .AsNoTracking()
                .Where(x => x.DialPlanTemplateId == 2)
                .Select(x => x.DialPlanId)
                .FirstOrDefault();

            var ret = await GetCallFlowById(templateDialPlanId);
            ret.id = default;
            ret.Name = "New Call Flow";
            ret.ClientId = clientId;
            return ret;
        }

        public async Task<List<DestinationType>> GetDetinationTypes()
        {
            return await Task.Run(() =>
            {
                var ret = new List<DestinationType>
                {
                    new DestinationType(DestinationTypes.User),
                    new DestinationType(DestinationTypes.AutoAttendant),
                    new DestinationType(DestinationTypes.CallFlow),
                    new DestinationType(DestinationTypes.Queue),
                    new DestinationType(DestinationTypes.Voicemail)
                };
                return ret;
            });
        }

        private async Task<List<Extension>> GetExtensions(int cfId)
        {
            List<Extension> ret = new List<Extension>();

            var Extensions = await _context.DialPlanMembers
                .AsNoTracking()
                .Where(x => x.DialPlanId == cfId && x.DialPlanExtension != default)
                .Select(x => x.DialPlanExtension.Trim())
                .ToListAsync();

            var distinctlist = Extensions.Distinct();

            foreach (var x in distinctlist)
            {
                ret.Add(new Extension() { Name = x });
            }

            return ret;
        }

        private async Task<DialPlanMember> DialPlanMemberFromStep(int cfId, Step s)
        {
            var dpm = new DialPlanMember();
            dpm.PlanMemberId = default;
            dpm.DialPlanExtension = s.StepExtension.Name.Trim().ToLower();
            dpm.DialPlanId = cfId;
            dpm.ExtensionLineNum = (short)s.StepNumber;
           
            bool error;
            string specialargs;

            switch (s.Application)
            {
                case CallFlowApplication.NoOp:
                    dpm.ApplicationId = (int)Applications.NoOp;
                    dpm.SpecialArgs = default;
                    dpm.Note = string.IsNullOrEmpty(s.Description) ? "NoOp" : s.Description;
                    break;
                case CallFlowApplication.TimeCheck:
                    if (s.TimeCheckExtension == default)
                    {
                        throw new NotImplementedException(); //addlog no loops
                    }
                    if (s.StepExtension == s.TimeCheckExtension)
                    {
                        throw new NotImplementedException(); //addlog no loops
                    }

                    var dialPlan = await _context.DialPlans
                        .AsNoTracking()
                        .Where(x => x.DialPlanId == cfId)
                        .FirstOrDefaultAsync();

                    var timeZone = await _context.PbxTimeZones
                        .AsNoTracking()
                        .Where(x => x.PbxTimeZoneId == dialPlan.TimeZoneId)
                        .FirstOrDefaultAsync();

                    dpm.ApplicationId = (int)Applications.TimeCheck;
                    dpm.Note = string.IsNullOrEmpty(s.Description) ? "TimeCheck " : s.Description;
                    (error, specialargs) = UtilityHelper.SpecialArgsBuilder(Applications.TimeCheck.ToString(), s.TimeCheckHours, timeZone, s.TimeCheckExtension.Name);
                    if (!error)
                    {
                        dpm.SpecialArgs = specialargs;
                        dpm.ApplicationId = (int)Applications.TimeCheck;
                    }
                    break;
                case CallFlowApplication.Destination:
                    if (s.Destination.Type.id == (int)DestinationTypes.Queue)
                    {
                        var queue = await _context.Pbxqueues
                            .AsNoTracking()
                            .Where(x => x.QueueId == s.Destination.id)
                            .FirstOrDefaultAsync();

                        (error, specialargs) = UtilityHelper.SpecialArgsBuilder(Applications.Queue_QueueWait.ToString(), queue);
                        if (!error)
                        {
                            dpm.SpecialArgs = specialargs;
                            dpm.ApplicationId = (int)Applications.Queue_QueueWait;
                            dpm.Note = string.IsNullOrEmpty(s.Description) ? "Queue" : s.Description;
                        }
                    }
                    if (s.Destination.Type.id == (int)DestinationTypes.AutoAttendant)
                    {
                        var dialplan = await _context.DialPlans
                            .AsNoTracking()
                            .Where(x => x.DialPlanId == s.Destination.id)
                            .FirstOrDefaultAsync();

                        dpm.SpecialArgs = $"dialplan={dialplan.DialPlanKey}";
                        dpm.ApplicationId = (int)Applications.Goto;
                        dpm.Note = string.IsNullOrEmpty(s.Description) ? "AutoAttendant" : s.Description;
                    }
                    if (s.Destination.Type.id == (int)DestinationTypes.CallFlow)
                    {
                        var dialplan = await _context.DialPlans
                            .AsNoTracking()
                            .Where(x => x.DialPlanId == s.Destination.id)
                            .FirstOrDefaultAsync();

                        dpm.SpecialArgs = $"dialplan={dialplan.DialPlanKey}";
                        dpm.ApplicationId = (int)Applications.Goto;
                        dpm.Note = string.IsNullOrEmpty(s.Description) ? "CallFlow" : s.Description;
                    }
                    if (s.Destination.Type.id == (int)DestinationTypes.User)
                    {
                        var user = await _context.PhoneUsers
                            .AsNoTracking()
                            .Where(x => x.UserId == s.Destination.id)
                            .FirstOrDefaultAsync();

                        dpm.ApplicationId = (int)Applications.Dial;
                        dpm.SpecialArgs = $"todial={user.Extension};allowvoicemail=false;ringtime=9";
                        dpm.Note = string.IsNullOrEmpty(s.Description) ? "User" : s.Description;
                    }
                    if (s.Destination.Type.id == (int)DestinationTypes.Voicemail)
                    {
                        var user = await _context.PhoneUsers
                            .AsNoTracking()
                            .Where(x => x.UserId == s.Destination.id && x.VoicemailEnabled)
                            .FirstOrDefaultAsync();

                        dpm.ApplicationId = (int)Applications.Dial;
                        dpm.SpecialArgs = $"todial={user.Extension};allowvoicemail=true;ringtime=1;voicemailonly=true";
                        dpm.Note = string.IsNullOrEmpty(s.Description) ? "Voicemail" : s.Description;
                    }
                    break;
                default:
                    break;
            }
            return dpm;
        }

        private async Task<Step> DialPlanMemberToStep(DialPlanMember dpm, int clientId)
        {
            var toadd = new Step();
            toadd.Id = dpm.PlanMemberId;
            toadd.Description = dpm.Note;
            toadd.StepExtension = new Extension() { Name = dpm.DialPlanExtension };
            toadd.StepNumber = dpm.ExtensionLineNum;

            switch ((Applications)dpm.ApplicationId)
            {
                case Applications.NoOp:
                    toadd.Application = CallFlowApplication.NoOp;
                    toadd.ApplicationName = CallFlowApplication.NoOp.ToString();
                    break;
                case Applications.Dial:
                    toadd.Application = CallFlowApplication.Destination;
                    toadd.ApplicationName = CallFlowApplication.Destination.ToString();
                    var dialargs = UtilityHelper.ParseSpecialArgs(dpm.SpecialArgs);
                    if (dialargs.TryGetValue("todial", out string extension)) //lets see if its an extension 
                    {
                        if (dialargs.TryGetValue("allowvoicemail", out string allowvoicemail)) //dialargs.ContainsKey("allowvoicemail"))
                        {
                            if (bool.TryParse(allowvoicemail, out bool vmallowed))
                            {
                                if (int.TryParse(extension, out int result))
                                {
                                    var user = await _context.PhoneUsers
                                        .Where(x => x.Extension == result && x.ClientId == clientId)
                                        .FirstOrDefaultAsync();
                                    if (user != null)
                                    {
                                        var _destinationtype = vmallowed ? DestinationTypes.Voicemail : DestinationTypes.User;
                                        toadd.Destination = new Destination(user.UserId, user.FirstName + user.LastName, _destinationtype);
                                    }
                                }
                            }
                        }
                    }
                    break;
                case Applications.Goto:
                    toadd.Application = CallFlowApplication.Destination;
                    toadd.ApplicationName = CallFlowApplication.Destination.ToString();
                    var gotoargs = UtilityHelper.ParseSpecialArgs(dpm.SpecialArgs);
                    if (gotoargs.TryGetValue("dialplan", out string dialplankey))
                    {
                        if (Guid.TryParse(dialplankey, out Guid dpk))
                        {
                            var dp = _context.DialPlans
                                .Where(x => x.DialPlanKey == dpk)
                                .FirstOrDefault();
                            if (dp != null)
                            {
                                toadd.Destination = new Destination(dp.DialPlanId, dp.PlanName, (DestinationTypes)dp.Type);
                            }
                        }
                    }
                    break;
                case Applications.Queue_QueueWait:
                    toadd.Application = CallFlowApplication.Destination;
                    toadd.ApplicationName = CallFlowApplication.Destination.ToString();
                    var queueargs = UtilityHelper.ParseSpecialArgs(dpm.SpecialArgs);
                    if (queueargs.TryGetValue("queueid", out string queuekey))
                    {
                        if (Guid.TryParse(queuekey, out Guid qk))
                        {
                            var pbxqueue = _context.Pbxqueues
                                .Where(x => x.QueueKey == qk)
                                .FirstOrDefault();
                            if (pbxqueue != null)
                            {
                                toadd.Destination = new Destination(pbxqueue.QueueId, pbxqueue.QueueName, DestinationTypes.Queue);
                            }
                        }
                    }
                    break;
                case Applications.TimeCheck:
                    toadd.Application = CallFlowApplication.TimeCheck;
                    toadd.ApplicationName = CallFlowApplication.TimeCheck.ToString();
                    toadd.TimeCheckHours = UtilityHelper.ParseDateTimeArgs(dpm.SpecialArgs);
                    var timeargs = UtilityHelper.ParseSpecialArgs(dpm.SpecialArgs);
                    if (timeargs.TryGetValue("extension", out string timeextension))
                    {
                        toadd.TimeCheckExtension = new Extension { Name = timeextension };
                        toadd.TimeCheckExtension.Name = timeextension;
                    }
                    break;
                default:
                    break;
            }
            return toadd;
        }
    }
}
