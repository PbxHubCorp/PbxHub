using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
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
        Task<int> GetAutoAttendantsCount(int clientId, string searchText);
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

        public AutoAttendantService(SCdynePBXContext context)
        {
            _context = context;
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

        public async Task<int> GetAutoAttendantsCount(int clientId, string searchText)
        {
            return await _context.DialPlans
                .AsNoTracking()
                .Where(
                    x => x.ClientId == clientId &&
                    x.Type == (int)DialplanType.AutoAttendant &&
                    (string.IsNullOrEmpty(searchText) || x.PlanName.ToLower().Contains(searchText.ToLower())))
                .CountAsync();
        }

        public async Task<AutoAttendant> CreateAutoAttendant(AutoAttendant aa)
        {
            try
            {
                DialPlan dp = new DialPlan(); // this dialplan becomes the tracked entity and has the updated info after changes are saved
                dp.DialPlanId = default;
                dp.ClientId = aa.ClientId;
                dp.PlanName = aa.PlanName;
                dp.Type = aa.Type;
                dp.TimeZoneId = aa.TimeZone.PbxTimeZoneId;
                _context.DialPlans.Add(dp);
                await _context.SaveChangesAsync();

                var id = dp.DialPlanId;
                var templateDialPlanId = _context.DialPlanTemplates
                    .AsNoTracking()
                    .Where(x => x.DialPlanTemplateId == 1 && x.DialPlanTypeId == (int)DialplanType.AutoAttendant)
                    .Select(x => x.DialPlanId)
                    .FirstOrDefault();

                //THIS CODE IS A DUPLICATE OF WHATS IN EDIT
                var memberlist = await _context.DialPlanMembers
                    .AsNoTracking()
                    .Where(x => x.DialPlanId == templateDialPlanId && (x.DialPlanExtension == default || x.DialPlanExtension == "open"))
                    .ToListAsync();

                foreach (var x in memberlist)
                {
                    if (x.DialPlanExtension == default)
                    {
                        if (x.ExtensionLineNum == (int)DefaultLineNumbers.OpenHours1 && aa.OpenHours1 != null)
                        {
                            var (error, specialargs) = UtilityHelper.SpecialArgsBuilder(Applications.TimeCheck.ToString(), aa.OpenHours1, aa.TimeZone, "open");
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
                            var (error, specialargs) = UtilityHelper.SpecialArgsBuilder(Applications.TimeCheck.ToString(), aa.OpenHours2, aa.TimeZone, "open");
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
                            var (error, specialargs) = UtilityHelper.SpecialArgsBuilder(Applications.TimeCheck.ToString(), aa.OpenHours3, aa.TimeZone, "open");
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

                    x.PlanMemberId = default;
                    x.DialPlanId = id;
                    x.EntryDate = default;
                }

                /*foreach (var x in aa.Routing)
                {
                    var dpml = await DigitRoutePlanMemberBuilder(x, id);
                    foreach (var z in dpml)
                    {
                        z.DialPlanId = id;
                        memberlist.Add(z);
                        dpml = null;
                    }
                }
                await _context.DialPlanMembers.AddRangeAsync(memberlist);*/
                await _context.SaveChangesAsync();

                return await GetAutoAttendantById(id);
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

            //AA.Routing = new List<DigitRoute>();
            var currentdigit = "";
            var transfermessage = "";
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
                    /*else
                    {
                        var dr = await DialPlanMemberToDigitRoute(x, currentdigit, transfermessage, (int)AA.ClientId);
                        if (dr == null)
                        {
                            throw new Exception(); //ADDLOG: Add Logging
                        }
                        if (dr.ExtensionLineNum == (int)DigitLineNumbers.TransferMessage && dr.ApplicationId == Applications.Sound_PlayTTS)
                        {
                            currentdigit = dr.Digit;
                            transfermessage = dr.TransferMessage;
                            continue;
                        }
                        else if (dr.ExtensionLineNum == (int)DigitLineNumbers.TransferMessage && dr.ApplicationId == Applications.NoOp)
                        {
                            currentdigit = dr.Digit;
                            transfermessage = null;
                            continue;
                        }
                        AA.Routing.Add(dr);
                    }*/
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

                //THIS CODE IS A DUPLICATE OF WHATS IN CREATE
                var dpmstoedit = await _context.DialPlanMembers
                    .Where(x => x.DialPlanId == id && (x.DialPlanExtension == default || x.DialPlanExtension == "open"))
                    .ToListAsync();

                foreach (var x in dpmstoedit)
                {
                    if (x.DialPlanExtension == default)
                    {
                        if (x.ExtensionLineNum == (int)DefaultLineNumbers.OpenHours1 && naa.OpenHours1 != null)
                        {
                            var (error, specialargs) = UtilityHelper.SpecialArgsBuilder(Applications.TimeCheck.ToString(), naa.OpenHours1, naa.TimeZone, "open");
                            if (!error)
                            {
                                x.SpecialArgs = specialargs;
                                x.ApplicationId = (int)Applications.TimeCheck;
                                _context.Entry(x).State = EntityState.Modified;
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
                            _context.Entry(x).State = EntityState.Modified;
                        }

                        if (x.ExtensionLineNum == (int)DefaultLineNumbers.OpenHours2 && naa.OpenHours2 != null)
                        {
                            var (error, specialargs) = UtilityHelper.SpecialArgsBuilder(Applications.TimeCheck.ToString(), naa.OpenHours2, naa.TimeZone, "open");
                            if (!error)
                            {
                                x.SpecialArgs = specialargs;
                                x.ApplicationId = (int)Applications.TimeCheck;
                                _context.Entry(x).State = EntityState.Modified;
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
                            _context.Entry(x).State = EntityState.Modified;
                        }

                        if (x.ExtensionLineNum == (int)DefaultLineNumbers.OpenHours3 && naa.OpenHours3 != null)
                        {
                            var (error, specialargs) = UtilityHelper.SpecialArgsBuilder(Applications.TimeCheck.ToString(), naa.OpenHours3, naa.TimeZone, "open");
                            if (!error)
                            {
                                x.SpecialArgs = specialargs;
                                x.ApplicationId = (int)Applications.TimeCheck;
                                _context.Entry(x).State = EntityState.Modified;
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
                            _context.Entry(x).State = EntityState.Modified;
                        }

                        if (x.ExtensionLineNum == (int)DefaultLineNumbers.ClosedGreeting && naa.TtsForClosedGreeting)
                        {
                            var (error, specialargs) = UtilityHelper.SpecialArgsBuilder(Applications.Sound_PlayTTS.ToString(), naa.ClosedGreetingText);
                            if (!error)
                            {
                                x.SpecialArgs = specialargs;
                                x.ApplicationId = (int)Applications.Sound_PlayTTS;
                                x.Note = "PlayTTS Closed";
                                _context.Entry(x).State = EntityState.Modified;
                            }
                            else
                            {
                                //ADDLOG: Add Logging Debug.WriteLine(specialargs)
                            }
                        }
                        else if (x.ExtensionLineNum == (int)DefaultLineNumbers.ClosedGreeting && naa.ClosedGreetingSoundFile != null)
                        {
                            var (error, specialargs) = UtilityHelper.SpecialArgsBuilder(Applications.Sound_PlaySound.ToString(), naa.ClosedGreetingSoundFile);
                            if (!error)
                            {
                                x.SpecialArgs = specialargs;
                                x.ApplicationId = (int)Applications.Sound_PlaySound;
                                x.Note = "PlaySound Closed";
                                _context.Entry(x).State = EntityState.Modified;
                            }
                            else
                            {
                                //ADDLOG: Add Logging Debug.WriteLine(specialargs)
                            }
                        }
                    }
                    else if (x.DialPlanExtension.ToLower().Trim() == "open")
                    {
                        if (x.ExtensionLineNum == (int)OpenLineNumbers.OpenGreeting && naa.TtsForOpenGreeting)
                        {
                            var (error, specialargs) = UtilityHelper.SpecialArgsBuilder(Applications.Sound_PlayTTS.ToString(), naa.OpenGreetingText);
                            if (!error)
                            {
                                x.SpecialArgs = specialargs;
                                x.ApplicationId = (int)Applications.Sound_PlayTTS;
                                x.Note = "PlayTTS Open";
                                _context.Entry(x).State = EntityState.Modified;
                            }
                            else
                            {
                                //ADDLOG: Add Logging Debug.WriteLine(specialargs)
                            }
                        }
                        else if (x.ExtensionLineNum == (int)OpenLineNumbers.OpenGreeting && naa.OpenGreetingSoundFile != null)
                        {
                            //FIXTHIS: Change to Sound File
                            var (error, specialargs) = UtilityHelper.SpecialArgsBuilder(Applications.Sound_PlaySound.ToString(), naa.OpenGreetingSoundFile);
                            if (!error)
                            {
                                x.SpecialArgs = specialargs;
                                x.ApplicationId = (int)Applications.Sound_PlaySound;
                                x.Note = "PlaySound Open";
                                _context.Entry(x).State = EntityState.Modified;
                            }
                            else
                            {
                                //ADDLOG: Add Logging Debug.WriteLine(specialargs)
                            }
                        }
                    }
                    await _context.SaveChangesAsync();
                }

                /*if (naa.Routing.Count > 0)
                {
                    var oldaa = await GetAutoAttendantById(naa.id);
                    foreach (var dr in naa.Routing)
                    {
                        var index = naa.Routing.IndexOf(dr);
                        var oldroute = oldaa.Routing[naa.Routing.IndexOf(dr)];
                        if (dr.ApplicationId == oldroute.ApplicationId && dr.DestinationId == oldroute.DestinationId && dr.TransferMessage == oldroute.TransferMessage)
                        {
                            continue;
                        }
                        else
                        {
                            var Old = await _context.DialPlanMembers
                                .Where(x => x.DialPlanId == naa.id && x.DialPlanExtension == dr.Digit)
                                .ToListAsync();

                            _context.RemoveRange(Old);
                            await _context.SaveChangesAsync();

                            var dpml = await DigitRoutePlanMemberBuilder(dr, naa.id);
                            await _context.DialPlanMembers.AddRangeAsync(dpml);
                            await _context.SaveChangesAsync();
                            dpml = null;
                        }
                    }
                }*/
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
                            else
                            {
                                //ADDLOG: Add Logging Debug.WriteLine(specialargs)
                            }
                        }
                    }
                    else if (x.DialPlanExtension.ToLower().Trim() == "open")
                    {
                        if (x.ExtensionLineNum == (int)OpenLineNumbers.OpenGreeting && type == GreetingType.OpenGreeting)
                        {
                            //FIXTHIS: Change to Sound File
                            var (error, specialargs) = UtilityHelper.SpecialArgsBuilder(Applications.Sound_PlaySound.ToString(), greetingSound);
                            if (!error)
                            {
                                x.SpecialArgs = specialargs;
                                x.ApplicationId = (int)Applications.Sound_PlaySound;
                                x.Note = "PlaySound Open";
                                _context.Entry(x).State = EntityState.Modified;
                            }
                            else
                            {
                                //ADDLOG: Add Logging Debug.WriteLine(specialargs)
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
                    var dr = await DialPlanMemberToDigitRoute(x, currentdigit, transfermessage, (int)clientId);
                    if (dr == null)
                    {
                        throw new Exception(); //ADDLOG: Add Logging
                    }
                    if (dr.ExtensionLineNum == (int)DigitLineNumbers.TransferMessage && dr.ApplicationId == Applications.Sound_PlayTTS)
                    {
                        currentdigit = dr.Digit;
                        transfermessage = dr.TransferMessage;
                        continue;
                    }
                    else if (dr.ExtensionLineNum == (int)DigitLineNumbers.TransferMessage && dr.ApplicationId == Applications.NoOp)
                    {
                        currentdigit = dr.Digit;
                        transfermessage = null;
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
                if (routes.Count > 0)
                {
                    var (oldRoutes, count) = await GetDigitRoutesById(dialplanId, 0, 0);
                    foreach (var dr in routes)
                    {
                        var index = routes.IndexOf(dr);
                        var oldroute = oldRoutes[routes.IndexOf(dr)];
                        if (dr.ApplicationId == oldroute.ApplicationId && dr.DestinationId == oldroute.DestinationId && dr.TransferMessage == oldroute.TransferMessage)
                        {
                            continue;
                        }
                        else
                        {
                            var Old = await _context.DialPlanMembers
                                .Where(x => x.DialPlanId == dialplanId && x.DialPlanExtension == dr.Digit)
                                .ToListAsync();

                            _context.RemoveRange(Old);
                            await _context.SaveChangesAsync();

                            var dpml = await DigitRoutePlanMemberBuilder(dr, dialplanId);
                            await _context.DialPlanMembers.AddRangeAsync(dpml);
                            await _context.SaveChangesAsync();
                            dpml = null;
                        }
                    }

                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (DbUpdateConcurrencyException)
            {
                return false;
            }
        }

        private async Task<DigitRoute> DialPlanMemberToDigitRoute(DialPlanMember x, string currentDigit, string transferMessage, int clientId)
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
                        dr.TransferMessage = mess;
                        return dr;
                    }
                }
                else if (x.ApplicationId == (int)Applications.NoOp)
                {
                    dr.TransferMessage = null;
                    return dr;
                }
            }
            if (x.ExtensionLineNum == (int)DigitLineNumbers.Destination)
            {
                //MAYBEDO: May want to introduce a switch here
                if (x.DialPlanExtension == currentDigit)
                {
                    if (!string.IsNullOrEmpty(transferMessage))
                    {
                        dr.TransferMessage = transferMessage;
                    }
                }
                var test = UtilityHelper.ParseSpecialArgs(x.SpecialArgs);
                if (test.TryGetValue("todial", out string extension)) //lets see if its an extension 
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
                switch (dr.DestinationType.ToLower().Trim())
                {
                    case "user":
                        dpm1.DialPlanId = dialplanId;
                        dpm1.DialPlanExtension = dr.Digit;
                        dpm1.ExtensionLineNum = 1;
                        if (!string.IsNullOrEmpty(dr.TransferMessage))
                        {
                            dpm1.ApplicationId = 19;
                            dpm1.Note = "TTS";
                            dpm1.SpecialArgs = "voice=Amy;text=" + dr.TransferMessage;
                        }
                        else
                        {
                            dpm1.ApplicationId = 22;
                            dpm1.Note = "NOOP";
                            dpm1.SpecialArgs = default;
                        }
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
                        if (!string.IsNullOrEmpty(dr.TransferMessage))
                        {
                            dpm1.ApplicationId = 19;
                            dpm1.Note = "TTS";
                            dpm1.SpecialArgs = "voice=Amy;text=" + dr.TransferMessage;
                        }
                        else
                        {
                            dpm1.ApplicationId = 22;
                            dpm1.Note = "NOOP";
                            dpm1.SpecialArgs = default;
                        }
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
                        if (!string.IsNullOrEmpty(dr.TransferMessage))
                        {
                            dpm1.ApplicationId = 19;
                            dpm1.Note = "TTS";
                            dpm1.SpecialArgs = "voice=Amy;text=" + dr.TransferMessage;
                        }
                        else
                        {
                            dpm1.ApplicationId = 22;
                            dpm1.Note = "NOOP";
                            dpm1.SpecialArgs = default;
                        }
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
                    default: //  dr.DestinationType = "unassigned"
                        dpm1.DialPlanId = dialplanId;
                        dpm1.DialPlanExtension = dr.Digit;
                        dpm1.ExtensionLineNum = 1;
                        dpm1.ApplicationId = 19;
                        dpm1.Note = "TTS";
                        dpm1.SpecialArgs = string.IsNullOrEmpty(dr.TransferMessage) ? "voice=Amy;text=Invalid option, please try again" : "voice=Amy;text=" + dr.TransferMessage;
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
