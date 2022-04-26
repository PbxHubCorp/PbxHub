using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using PbxHub.Shared.Wrappers;
using PbxHubApi.Helpers;
using PbxHubApi.Common.AutoAttendantModels;
using PbxHubApi.Common.Constants;
using PbxHubApi.Common.SharedModels;
using PbxHubApi.Common.SoundModels;
using PbxHubApi.Database.Contexts.SqlServer;
using PbxHubApi.Database.PbxModels;

namespace PbxHubApi.Services
{
    public interface IAutoAttendantService
    {
        Task<(List<AutoAttendant>, int)> GetAutoAttendantsByClientId(int clientId, int pageNumber, int pageSize, string searchText);
        Task<AutoAttendant> CreateAutoAttendant(AutoAttendant aa);
        Task<AutoAttendant> GetAutoAttendantById(int dialplanId);
        Task<AutoAttendant> UpdateAutoAttendant(int id, AutoAttendant naa);
        Task<bool> DeleteAutoAttendant(int id);
        Task<bool> AutoAttendantExistsById(int id);
        Task<AutoAttendant> GetTemplate(int clientId);
        Task<GreetingSound> SetGreetingSound(int dialplanId, GreetingType type, SoundFileDto soundFile);
        Task<(List<DigitRoute>, int)> GetDigitRoutesById(int dialplanId, int pageNumber, int pageSize);
        Task<(List<DigitRoute>, int)> GetTemplateDigitRoutes(int pageNumber, int pageSize);
        Task<bool> UpdateDigitRoutes(int dialplanId, List<DigitRoute> routes);
        Task<Response<AutoAttendantDefaults>> GetDefaultsAsync(int clientId);
        Task<Response<DigitRouteDefaults>> GetDigitRoutesDefaultsAsync(int clientId);
    }

    public class AutoAttendantService : IAutoAttendantService
    {
        private enum DefaultLineNumbers
        {
            Connect = 1,
            reserved = 2,
            OpenHours1 = 3,
            OpenHours2 = 4,
            OpenHours3 = 5,
            DtmfMode = 6,
            ClosedGreeting = 7,
            Wait = 8
        }

        private enum OpenLineNumbers
        {
            DtmfMode = 1,
            OpenGreeting = 2,
            Wait = 3
        }

        private enum DigitLineNumbers
        {
            TransferMessage = 1,
            Destination = 2
        }

        private readonly SCdynePBXContext _context;
        private AutoAttendantDefaults _autoAttendantDefaults;
        private DigitRouteDefaults _digitRouteDefaults;

        public AutoAttendantService(SCdynePBXContext context, IOptionsMonitor<AutoAttendantDefaults> autoAttendantDefaults, IOptionsMonitor<DigitRouteDefaults> digitRouteDefaults)
        {
            _context = context;
            _autoAttendantDefaults = autoAttendantDefaults.CurrentValue;
            autoAttendantDefaults.OnChange(newValue => _autoAttendantDefaults = newValue);
            _digitRouteDefaults = digitRouteDefaults.CurrentValue;
            digitRouteDefaults.OnChange(newValue => _digitRouteDefaults = newValue);
        }

        public async Task<(List<AutoAttendant>, int)> GetAutoAttendantsByClientId(int clientId, int pageNumber, int pageSize, string searchText)
        {
            var ret = new List<AutoAttendant>();
            var dialplanidlist = await _context.DialPlans
                .AsNoTracking()
                .Where(
                    x => x.ClientId == clientId &&
                    x.Type == (int)DialplanType.AutoAttendant &&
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
                    var aa = await GetAutoAttendantById(x);
                    ret.Add(aa);
                }
            }
            return (ret, totalCount);
        }

        public async Task<AutoAttendant> CreateAutoAttendant(AutoAttendant aa)
        {
            try
            {
                DialPlan dp = new DialPlan();
                dp.DialPlanId = default;
                dp.ClientId = aa.ClientId;
                dp.PlanName = aa.PlanName;
                dp.Type = aa.Type;
                dp.TimeZoneId = aa.TimeZone.PbxTimeZoneId;
                _context.DialPlans.Add(dp);
                await _context.SaveChangesAsync();

                await SetPlanMembers(dp.DialPlanId, aa, true);

                return await GetAutoAttendantById(dp.DialPlanId);
            }
            catch (DbUpdateConcurrencyException)
            {
                return null;
            }
        }

        public async Task<AutoAttendant> GetAutoAttendantById(int dialplanId)
        {
            var AA = new AutoAttendant();
            AA.id = dialplanId;
            var dp = await _context.DialPlans
                .AsNoTracking()
                .Where(x => x.DialPlanId == dialplanId)
                .FirstOrDefaultAsync();

            AA.DidList = _context.NumberPools
                .Where(x => x.DialPlanId == dialplanId)
                .Select(x => DidDto.ToDto(x))
                .ToListAsync().Result;

            AA.PlanName = dp.PlanName;
            AA.Type = (int)DialplanType.AutoAttendant;
            AA.ClientId = dp.ClientId;

            var memberlist = await _context.DialPlanMembers
                .AsNoTracking()
                .Where(x => x.DialPlanId == dialplanId)
                .ToListAsync();

            var timeZone = await _context.PbxTimeZones
                .AsNoTracking()
                .Where(x => x.PbxTimeZoneId == dp.TimeZoneId)
                .FirstOrDefaultAsync();

            AA.TimeZone = PbxTimeZoneDto.ToDto(timeZone);

            foreach (var x in memberlist)
            {
                var args = UtilityHelper.ParseSpecialArgs(x.SpecialArgs);
                if (x.DialPlanExtension != default)
                {
                    if (x.DialPlanExtension == "open")
                    {
                        if (x.ExtensionLineNum == (int)OpenLineNumbers.OpenGreeting)
                        {
                            args = UtilityHelper.ParseSpecialArgs(x.SpecialArgs);
                            if (args.TryGetValue("text", out string Greeting))
                            {
                                AA.TtsForOpenGreeting = true;
                                AA.OpenGreetingText = Greeting;
                            }
                            else if (args.TryGetValue("soundid", out string soundkey) && args.TryGetValue("soundfile", out string soundfile))
                            {
                                AA.TtsForOpenGreeting = false;
                                Guid.TryParse(soundkey, out Guid soundid);
                                AA.OpenGreetingSoundFile = new GreetingSound
                                {
                                    SoundId = soundid,
                                    SoundFile = soundfile
                                };
                            }
                        }
                        else
                        {
                            continue;
                        }
                    }
                }
                else if (x.ExtensionLineNum == (int)DefaultLineNumbers.ClosedGreeting)
                {
                    if (args.TryGetValue("text", out string Greeting))
                    {
                        AA.TtsForClosedGreeting = true;
                        AA.ClosedGreetingText = Greeting;
                    }
                    else if (args.TryGetValue("soundid", out string soundkey) && args.TryGetValue("soundfile", out string soundfile))
                    {
                        AA.TtsForClosedGreeting = false;
                        Guid.TryParse(soundkey, out Guid soundid);
                        AA.ClosedGreetingSoundFile = new GreetingSound
                        {
                            SoundId = soundid,
                            SoundFile = soundfile
                        };
                    }
                }
                else if (x.ExtensionLineNum == (int)DefaultLineNumbers.OpenHours1 && x.ApplicationId == (int)Applications.TimeCheck) //Time Parse special args open
                {
                    AA.OpenHours1 = UtilityHelper.ParseDateTimeArgs(x.SpecialArgs);
                }
                else if (x.ExtensionLineNum == (int)DefaultLineNumbers.OpenHours2 && x.ApplicationId == (int)Applications.TimeCheck) //Time Parse special args open
                {
                    AA.OpenHours2 = UtilityHelper.ParseDateTimeArgs(x.SpecialArgs);
                }
                else if (x.ExtensionLineNum == (int)DefaultLineNumbers.OpenHours3 && x.ApplicationId == (int)Applications.TimeCheck) //Time Parse special args open
                {
                    AA.OpenHours3 = UtilityHelper.ParseDateTimeArgs(x.SpecialArgs);
                }
            }
            return AA;
        }

        public async Task<AutoAttendant> UpdateAutoAttendant(int id, AutoAttendant naa)
        {
            try
            {
                var dptoedit = await _context.DialPlans.FindAsync(id);
                dptoedit.PlanName = dptoedit.PlanName == naa.PlanName ? dptoedit.PlanName : naa.PlanName;
                dptoedit.TimeZoneId = dptoedit.TimeZoneId == naa.TimeZone.PbxTimeZoneId ? dptoedit.TimeZoneId : naa.TimeZone.PbxTimeZoneId;
                _context.Entry(dptoedit).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                await SetPlanMembers(id, naa, false);

                return await GetAutoAttendantById(id);
            }
            catch (DbUpdateConcurrencyException)
            {
                return null;
            }
        }

        public async Task<bool> DeleteAutoAttendant(int id)
        {
            try
            {
                var dialplantoremove = _context.DialPlans
                    .Where(x => x.DialPlanId == id && x.Type == (int)DialplanType.AutoAttendant)
                    .FirstOrDefault();

                if (dialplantoremove == default)
                {
                    return false;
                }

                //Lets get rid of its traces as well 
                //FIXTHIS Need to add a check to make sure its not in a CallFlow shouldnt allow it to be deleted if so. Instead lets return the Call Flow info so they can go check it or whatever
                if (_context.NumberPools.Any(x => x.DialPlanId == id))
                {
                    var npl = await _context.NumberPools
                        .Where(x => x.DialPlanId == id)
                        .ToListAsync();

                    foreach (var x in npl)
                    {
                        x.DialPlanId = default;
                    }
                    await _context.SaveChangesAsync();
                }

                var memberlist = await _context.DialPlanMembers
                    .Where(x => x.DialPlanId == id)
                    .ToListAsync();

                if (memberlist.Count > 0)
                {
                    _context.DialPlanMembers.RemoveRange(memberlist);
                }
                else
                {
                    //ADDLOG: member list should not be empty if dialplan was found
                }
                _context.DialPlans.Remove(dialplantoremove);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateConcurrencyException)
            {
                return false;
            }
        }

        public async Task<bool> AutoAttendantExistsById(int id)
        {
            return await _context.DialPlans
                .AnyAsync(x => x.DialPlanId == id && x.Type == (int)DialplanType.AutoAttendant);
        }

        public async Task<AutoAttendant> GetTemplate(int clientId)
        {
            var templateDialPlanId = _context.DialPlanTemplates
                .AsNoTracking()
                .Where(x => x.DialPlanTemplateId == 1)
                .Select(x => x.DialPlanId)
                .FirstOrDefault();

            var AA = await GetAutoAttendantById(templateDialPlanId);
            AA.id = default;
            AA.PlanName = "New AutoAttendant";
            AA.Type = (int)DialplanType.AutoAttendant;
            AA.ClientId = clientId;
            return AA;
        }

        public async Task<GreetingSound> SetGreetingSound(int dialplanId, GreetingType type, SoundFileDto soundFile)
        {
            try
            {
                var greetingSound = new GreetingSound
                {
                    SoundId = soundFile.SoundId,
                    SoundFile = soundFile.SoundFile
                };

                var dptoedit = await _context.DialPlans.FindAsync(dialplanId);
                var dpmstoedit = await _context.DialPlanMembers
                    .Where(x => x.DialPlanId == dialplanId && (x.DialPlanExtension == default || x.DialPlanExtension == "open"))
                    .ToListAsync();

                foreach (var x in dpmstoedit)
                {
                    if (x.DialPlanExtension == default)
                    {
                        if (x.ExtensionLineNum == (int)DefaultLineNumbers.ClosedGreeting && type == GreetingType.ClosedGreeting)
                        {

                            var (error, specialargs) = UtilityHelper.SpecialArgsBuilder(Applications.Sound_PlaySound.ToString(), greetingSound);
                            if (!error)
                            {
                                x.SpecialArgs = specialargs;
                                x.ApplicationId = (int)Applications.Sound_PlaySound;
                                x.Note = "PlaySound Closed";
                                _context.Entry(x).State = EntityState.Modified;
                            }
                        }
                    }
                    else if (x.DialPlanExtension.ToLower().Trim() == "open")
                    {
                        if (x.ExtensionLineNum == (int)OpenLineNumbers.OpenGreeting && type == GreetingType.OpenGreeting)
                        {
                            var (error, specialargs) = UtilityHelper.SpecialArgsBuilder(Applications.Sound_PlaySound.ToString(), greetingSound);
                            if (!error)
                            {
                                x.SpecialArgs = specialargs;
                                x.ApplicationId = (int)Applications.Sound_PlaySound;
                                x.Note = "PlaySound Open";
                                _context.Entry(x).State = EntityState.Modified;
                            }
                        }
                    }
                    await _context.SaveChangesAsync();
                }

                return greetingSound;
            }
            catch (DbUpdateConcurrencyException)
            {
                return null;
            }
        }

        public async Task<(List<DigitRoute>, int)> GetDigitRoutesById(int dialplanId, int pageNumber, int pageSize)
        {
            var Routing = new List<DigitRoute>();
            var currentdigit = "";
            var transfermessage = "";
            var transferSound = new GreetingSound();
           
            var clientId = await _context.DialPlans
                .AsNoTracking()
                .Where(x => x.DialPlanId == dialplanId)
                .Select(x => x.ClientId)
                .FirstOrDefaultAsync();

            var memberlist = await _context.DialPlanMembers
                .AsNoTracking()
                .Where(x => x.DialPlanId == dialplanId)
                .ToListAsync();

            foreach (var x in memberlist)
            {
                if (x.DialPlanExtension != default && x.DialPlanExtension != "open")
                {
                    var dr = await DialPlanMemberToDigitRoute(x, currentdigit, transfermessage, (int)clientId, transferSound);
                    if (dr == null)
                    {
                        throw new Exception();
                    }
                    if (dr.ExtensionLineNum == (int)DigitLineNumbers.TransferMessage && dr.ApplicationId == Applications.Sound_PlayTTS)
                    {
                        currentdigit = dr.Digit;
                        transfermessage = dr.TransferMessage;
                        transferSound = new GreetingSound();
                        continue;
                    }
                    else if (dr.ExtensionLineNum == (int)DigitLineNumbers.TransferMessage && dr.ApplicationId == Applications.NoOp)
                    {
                        currentdigit = dr.Digit;
                        transfermessage = null;
                        transferSound = new GreetingSound();
                        continue;
                    }
                    else if (dr.ExtensionLineNum == (int)DigitLineNumbers.TransferMessage && dr.ApplicationId == Applications.Sound_PlaySound)
                    {
                        currentdigit = dr.Digit;
                        transfermessage = null;
                        transferSound = dr.TransferSound;
                        continue;
                    }
                    Routing.Add(dr);
                }
            }

            int totalCount = Routing.Count;

            if (pageSize > 0)
            {
                Routing = Routing
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();
            }

            return (Routing, totalCount);
        }

        public async Task<(List<DigitRoute>, int)> GetTemplateDigitRoutes(int pageNumber, int pageSize)
        {
            var templateDialPlanId = _context.DialPlanTemplates
                .AsNoTracking()
                .Where(x => x.DialPlanTemplateId == 1)
                .Select(x => x.DialPlanId)
                .FirstOrDefault();

            return await GetDigitRoutesById(templateDialPlanId, pageNumber, pageSize);
        }

        public async Task<bool> UpdateDigitRoutes(int dialplanId, List<DigitRoute> routes)
        {
            try
            {
                var (oldRoutes, count) = await GetDigitRoutesById(dialplanId, 0, 0);
                if (count > 0)
                {
                    foreach (var dr in routes)
                    {
                        var oldroute = oldRoutes[routes.IndexOf(dr)];
                        if (dr.ApplicationId == oldroute.ApplicationId && dr.DestinationId == oldroute.DestinationId && dr.TransferMessage == oldroute.TransferMessage && dr.TransferSound?.SoundId == oldroute.TransferSound?.SoundId)
                        {
                            continue;
                        }
                        else
                        {
                            var old = await _context.DialPlanMembers
                                .Where(x => x.DialPlanId == dialplanId && x.DialPlanExtension == dr.Digit)
                                .ToListAsync();

                            _context.RemoveRange(old);
                            await _context.SaveChangesAsync();

                            var dpml = await DigitRoutePlanMemberBuilder(dr, dialplanId);
                            await _context.DialPlanMembers.AddRangeAsync(dpml);
                            dpml = null;
                        }
                    }
                }
                else
                {
                    foreach (var x in routes)
                    {
                        var dpml = await DigitRoutePlanMemberBuilder(x, dialplanId);
                        foreach (var z in dpml)
                        {
                            z.DialPlanId = dialplanId;
                        }
                        await _context.DialPlanMembers.AddRangeAsync(dpml);
                        dpml = null;
                    }
                }
                await _context.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateConcurrencyException)
            {
                return false;
            }
        }

        public async Task<Response<AutoAttendantDefaults>> GetDefaultsAsync(int clientId)
        {
            await Task.CompletedTask;

            return Response<AutoAttendantDefaults>.Success(_autoAttendantDefaults);
        }

        public async Task<Response<DigitRouteDefaults>> GetDigitRoutesDefaultsAsync(int clientId)
        {
            await Task.CompletedTask;
            return Response<DigitRouteDefaults>.Success(_digitRouteDefaults);
        }

        private async Task SetPlanMembers(int dialPlanId, AutoAttendant aa, bool isCreate)
        {
            List<DialPlanMember> memberlist;
            var timeZone = PbxTimeZoneDto.FromDto(aa.TimeZone);

            if (isCreate == true)
            {
                var templateDialPlanId = _context.DialPlanTemplates
                    .AsNoTracking()
                    .Where(x => x.DialPlanTemplateId == 1 && x.DialPlanTypeId == (int)DialplanType.AutoAttendant)
                    .Select(x => x.DialPlanId)
                    .FirstOrDefault();

                memberlist = await _context.DialPlanMembers
                    .AsNoTracking()
                    .Where(x => x.DialPlanId == templateDialPlanId && (x.DialPlanExtension == default || x.DialPlanExtension == "open"))
                    .ToListAsync();
            }
            else
            {
                memberlist = await _context.DialPlanMembers
                    .Where(x => x.DialPlanId == dialPlanId && (x.DialPlanExtension == default || x.DialPlanExtension == "open"))
                    .ToListAsync();
            }

            foreach (var x in memberlist)
            {
                if (x.DialPlanExtension == default)
                {
                    if (x.ExtensionLineNum == (int)DefaultLineNumbers.OpenHours1 && aa.OpenHours1 != null)
                    {
                        var (error, specialargs) = UtilityHelper.SpecialArgsBuilder(Applications.TimeCheck.ToString(), aa.OpenHours1, timeZone, "open");
                        if (!error)
                        {
                            x.SpecialArgs = specialargs;
                            x.ApplicationId = (int)Applications.TimeCheck;
                        }
                        else
                        {
                            //ADDLOG: Add Logging Debug.WriteLine(specialargs)
                        }
                    }
                    else if (x.ExtensionLineNum == (int)DefaultLineNumbers.OpenHours1)
                    {
                        x.ApplicationId = (int)Applications.Goto;
                        x.SpecialArgs = "extension=open";
                    }

                    if (x.ExtensionLineNum == (int)DefaultLineNumbers.OpenHours2 && aa.OpenHours2 != null)
                    {
                        var (error, specialargs) = UtilityHelper.SpecialArgsBuilder(Applications.TimeCheck.ToString(), aa.OpenHours2, timeZone, "open");
                        if (!error)
                        {
                            x.SpecialArgs = specialargs;
                            x.ApplicationId = (int)Applications.TimeCheck;
                        }
                        else
                        {
                            //ADDLOG: Add Logging Debug.WriteLine(specialargs)
                        }
                    }
                    else if (x.ExtensionLineNum == (int)DefaultLineNumbers.OpenHours2)
                    {
                        x.ApplicationId = (int)Applications.NoOp;
                        x.SpecialArgs = default;
                    }

                    if (x.ExtensionLineNum == (int)DefaultLineNumbers.OpenHours3 && aa.OpenHours3 != null)
                    {
                        var (error, specialargs) = UtilityHelper.SpecialArgsBuilder(Applications.TimeCheck.ToString(), aa.OpenHours3, timeZone, "open");
                        if (!error)
                        {
                            x.SpecialArgs = specialargs;
                            x.ApplicationId = (int)Applications.TimeCheck;
                        }
                        else
                        {
                            //ADDLOG: Add Logging Debug.WriteLine(specialargs)
                        }
                    }
                    else if (x.ExtensionLineNum == (int)DefaultLineNumbers.OpenHours3)
                    {
                        x.ApplicationId = (int)Applications.NoOp;
                        x.SpecialArgs = default;
                    }

                    if (x.ExtensionLineNum == (int)DefaultLineNumbers.ClosedGreeting && aa.TtsForClosedGreeting)
                    {
                        var (error, specialargs) = UtilityHelper.SpecialArgsBuilder(Applications.Sound_PlayTTS.ToString(), aa.ClosedGreetingText);
                        if (!error)
                        {
                            x.SpecialArgs = specialargs;
                            x.ApplicationId = (int)Applications.Sound_PlayTTS;
                            x.Note = "PlayTTS Closed";
                        }
                        else
                        {
                            //ADDLOG: Add Logging Debug.WriteLine(specialargs)
                        }
                    }
                    else if (x.ExtensionLineNum == (int)DefaultLineNumbers.ClosedGreeting && aa.ClosedGreetingSoundFile != null)
                    {
                        //TODO Finish Sound File methods
                        var (error, specialargs) = UtilityHelper.SpecialArgsBuilder(Applications.Sound_PlaySound.ToString(), aa.ClosedGreetingSoundFile);
                        if (!error)
                        {
                            x.SpecialArgs = specialargs;
                            x.ApplicationId = (int)Applications.Sound_PlaySound;
                            x.Note = "PlaySound Closed";
                        }
                        else
                        {
                            //ADDLOG: Add Logging Debug.WriteLine(specialargs)
                        }
                    }
                }
                else if (x.DialPlanExtension.ToLower().Trim() == "open")
                {
                    if (x.ExtensionLineNum == (int)OpenLineNumbers.OpenGreeting && aa.TtsForOpenGreeting)
                    {
                        var (error, specialargs) = UtilityHelper.SpecialArgsBuilder(Applications.Sound_PlayTTS.ToString(), aa.OpenGreetingText);
                        if (!error)
                        {
                            x.SpecialArgs = specialargs;
                            x.ApplicationId = (int)Applications.Sound_PlayTTS;
                            x.Note = "PlayTTS Open";
                        }
                        else
                        {
                            //ADDLOG: Add Logging Debug.WriteLine(specialargs)
                        }
                    }
                    else if (x.ExtensionLineNum == (int)OpenLineNumbers.OpenGreeting && aa.OpenGreetingSoundFile != null)
                    {
                        //TODO Finish Sound File methods
                        var (error, specialargs) = UtilityHelper.SpecialArgsBuilder(Applications.Sound_PlaySound.ToString(), aa.OpenGreetingSoundFile);
                        if (!error)
                        {
                            x.SpecialArgs = specialargs;
                            x.ApplicationId = (int)Applications.Sound_PlaySound;
                            x.Note = "PlaySound Open";
                        }
                        else
                        {
                            //ADDLOG: Add Logging Debug.WriteLine(specialargs)
                        }
                    }
                }

                if (isCreate == true)
                {
                    x.PlanMemberId = default;
                    x.DialPlanId = dialPlanId;
                    x.EntryDate = default;
                }
                else
                {
                    _context.Entry(x).State = EntityState.Modified;
                    await _context.SaveChangesAsync();
                }
            }

            if (isCreate == true)
            {
                await _context.DialPlanMembers.AddRangeAsync(memberlist);
                await _context.SaveChangesAsync();
            }
        }

        private async Task<DigitRoute> DialPlanMemberToDigitRoute(DialPlanMember x, string currentDigit, string transferMessage, int clientId, GreetingSound greetingSound)
        {
            var dr = DigitRoute.GetDigitTemplate(x);
            if (x.ExtensionLineNum == (int)DigitLineNumbers.TransferMessage)
            {
                if (x.ApplicationId == (int)Applications.Sound_PlayTTS)
                {
                    var args = UtilityHelper.ParseSpecialArgs(x.SpecialArgs);
                    currentDigit = x.DialPlanExtension;
                    if (args.TryGetValue("text", out string mess))
                    {
                        dr.TtsEnabled = true;
                        dr.TransferMessage = mess;
                        return dr;
                    }
                }
                else if (x.ApplicationId == (int)Applications.Sound_PlaySound)
                {
                    dr.TransferMessage = null;
                    var args = UtilityHelper.ParseSpecialArgs(x.SpecialArgs);
                    if (args.TryGetValue("soundid", out string soundstring) && args.TryGetValue("soundfile", out var soundfile))
                    {
                        if (Guid.TryParse(soundstring, out var soundid))
                        {
                            dr.TtsEnabled = false;
                            dr.TransferSound = new GreetingSound()
                            {
                                SoundId = soundid,
                                SoundFile = soundfile
                            };
                        }
                    }

                    return dr;
                }
                else if (x.ApplicationId == (int)Applications.NoOp)
                {
                    dr.TtsEnabled = false;
                    dr.TransferMessage = null;
                    dr.TransferSound = null;
                    return dr;
                }
            }
            if (x.ExtensionLineNum == (int)DigitLineNumbers.Destination)
            {
                if (x.DialPlanExtension == currentDigit)
                {
                    if (!string.IsNullOrEmpty(transferMessage))
                    {
                        dr.TransferMessage = transferMessage;
                        dr.TtsEnabled = true;
                    }
                    else if (greetingSound != default)
                    {
                        dr.TransferSound = greetingSound;
                        dr.TtsEnabled = false;
                    }
                }
                var test = UtilityHelper.ParseSpecialArgs(x.SpecialArgs);
                if (test.TryGetValue("todial", out string extension))
                {
                    if (int.TryParse(extension, out int result))
                    {
                        var user = await _context.PhoneUsers
                            .Where(x => x.Extension == result && x.ClientId == clientId)
                            .FirstOrDefaultAsync();

                        if (user != null)
                        {
                            dr.DestinationType = "User";
                            dr.DestinationName = $"{user.FirstName} {user.LastName}";
                            dr.DestinationId = user.UserId;
                        }
                    }
                }
                else if (test.TryGetValue("dialplan", out string dialplankey))
                {
                    if (Guid.TryParse(dialplankey, out Guid dpk))
                    {
                        var dp = _context.DialPlans
                            .Where(x => x.DialPlanKey == dpk)
                            .FirstOrDefault();

                        if (dp != null)
                        {
                            var type = (DestinationTypes)dp.Type;
                            dr.DestinationType = type.ToString();
                            dr.DestinationName = dp.PlanName;
                            dr.DestinationId = dp.DialPlanId;
                        }
                    }
                }
                else if (test.TryGetValue("extension", out string val))
                {
                    if (val == "default")
                    {
                        if (test.TryGetValue("linenumber", out string sln))
                        {
                            if (int.TryParse(sln, out int ln))
                            {
                                if (ln == 2)
                                {
                                    dr.DestinationType = "unnasigned";
                                    dr.DestinationName = "Replay";
                                }
                            }
                        }
                    }
                }
                return dr;
            }
            return null;
        }

        private async Task<List<DialPlanMember>> DigitRoutePlanMemberBuilder(DigitRoute dr, int dialplanId)
        {
            var dpml = new List<DialPlanMember>();
            var dpm1 = new DialPlanMember();
            var dpm2 = new DialPlanMember();
            await Task.Run(() =>
            {
                if (!string.IsNullOrEmpty(dr.TransferMessage))
                {
                    dpm1.ApplicationId = 19;
                    dpm1.Note = "TTS";
                    var (error, specialargs) = UtilityHelper.SpecialArgsBuilder(Applications.Sound_PlayTTS.ToString(), dr.TransferMessage);
                    dpm1.SpecialArgs = specialargs;
                }
                else if (dr.TransferSound != null && dr.TransferSound.SoundId != Guid.Empty)
                {
                    dpm1.ApplicationId = (int)Applications.Sound_PlaySound;
                    dpm1.Note = "playsound";
                    var (error, specialargs) = UtilityHelper.SpecialArgsBuilder(Applications.Sound_PlaySound.ToString(), dr.TransferSound);
                    dpm1.SpecialArgs = specialargs;
                }
                else
                {
                    dpm1.ApplicationId = 22;
                    dpm1.Note = "NOOP";
                    dpm1.SpecialArgs = default;
                }

                switch (dr.DestinationType.ToLower().Trim())
                {
                    case "user":
                        dpm1.DialPlanId = dialplanId;
                        dpm1.DialPlanExtension = dr.Digit;
                        dpm1.ExtensionLineNum = 1;
                        dpml.Add(dpm1);
                        var user = _context.PhoneUsers
                            .AsNoTracking()
                            .Where(x => x.UserId == dr.DestinationId)
                            .FirstOrDefault();
                        dpm2.DialPlanId = dialplanId;
                        dpm2.DialPlanExtension = dr.Digit;
                        dpm2.ExtensionLineNum = 2;
                        dpm2.ApplicationId = 1;
                        dpm2.Note = $"WSdial {user.FirstName} {user.LastName}";
                        dpm2.SpecialArgs = $"todial={user.Extension}";
                        dpml.Add(dpm2);
                        break;
                    case "autoattendant":
                        dpm1.DialPlanId = dialplanId;
                        dpm1.DialPlanExtension = dr.Digit;
                        dpm1.ExtensionLineNum = 1;
                        dpml.Add(dpm1);
                        var aadialplan = _context.DialPlans
                            .AsNoTracking()
                            .Where(x => x.DialPlanId == dr.DestinationId)
                            .FirstOrDefault();
                        dpm2.DialPlanId = dialplanId;
                        dpm2.DialPlanExtension = dr.Digit;
                        dpm2.ExtensionLineNum = 2;
                        dpm2.ApplicationId = 10;
                        dpm2.Note = $"WSGoto {aadialplan.PlanName}";
                        dpm2.SpecialArgs = $"dialplan={aadialplan.DialPlanKey}";
                        dpml.Add(dpm2);
                        break;
                    case "callflow":
                        dpm1.DialPlanId = dialplanId;
                        dpm1.DialPlanExtension = dr.Digit;
                        dpm1.ExtensionLineNum = 1;
                        dpml.Add(dpm1);
                        var cfdialplan = _context.DialPlans
                            .AsNoTracking()
                            .Where(x => x.DialPlanId == dr.DestinationId)
                            .FirstOrDefault();
                        dpm2.DialPlanId = dialplanId;
                        dpm2.DialPlanExtension = dr.Digit;
                        dpm2.ExtensionLineNum = 2;
                        dpm2.ApplicationId = 10;
                        dpm2.Note = $"WSGoto {cfdialplan.PlanName}";
                        dpm2.SpecialArgs = $"dialplan={cfdialplan.DialPlanKey}";
                        dpml.Add(dpm2);
                        break;
                    default:
                        dpm1.DialPlanId = dialplanId;
                        dpm1.DialPlanExtension = dr.Digit;
                        dpm1.ExtensionLineNum = 1;
                        dpml.Add(dpm1);
                        dpm2.DialPlanId = dialplanId;
                        dpm2.DialPlanExtension = dr.Digit;
                        dpm2.ExtensionLineNum = 2;
                        dpm2.ApplicationId = 10;
                        dpm2.Note = "GOTO";
                        dpm2.SpecialArgs = "extension=default;linenumber=2";
                        dpml.Add(dpm2);
                        break;
                }
            });
            return dpml;
        }
    }
}
