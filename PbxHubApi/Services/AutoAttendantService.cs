using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PbxHubApi.Common.AutoAttendantModels;
using PbxHubApi.Models.Contexts;
using PbxHubApi.Models.PbxModels;
using PbxHubApi.Common.DtoModels;
using PbxHubApi.Common.Constants;
using PbxHubApi.Common.SharedModels;


/// <summary>
/// Changes made to this Service Could have many repercussions. The Template should never be changed in the database unless you update these methods And All AutoAttendants in the database
/// In the event there does need to be a change made, The Private Enums in this service Need to be changed to match the new Dialplan structure
/// </summary>
namespace PbxHubApi.Services
{
    public interface IAutoAttendantService
    {
        Task<List<AutoAttendant>> GetAllByClientId(int clientid, int pageNumber, int pageSize);
        Task<AutoAttendant> GetTemplate(int ClientID);
        Task<AutoAttendant> GetAAById(int dialplanid);
        Task<bool> DeleteAutoAttendant(int id);
        Task<DigitRoute> DialPlanMemberToDigitRoute(DialPlanMember x, string currentdigit, string transfermessage, int clientid);
        Task<AutoAttendant> CreateAutoAttendant(AutoAttendant aa);
        Task<AutoAttendant> EditAutoAttendant(int id, AutoAttendant naa);
        bool DialPlanMemberDigitRouteMerge(DigitRoute dr, ref DialPlanMember dpm);
        Task<List<DialPlanMember>> DigitRoutePlanMemberBuilder(DigitRoute dr, int dialplanid);
        DialPlanMember DigitRouteToDialPlanMember(DigitRoute d);
        Task<List<PbxTimeZone>> GetAllTimeZones();
        bool AutoAttendantExistsById(int id);
        bool AutoAttendantExistsByClientId(int clientid);
        bool TemplateExists(int clientid);
        Task<int> GetAutoAttendantsCount(int clientId);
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

        private readonly CdynePBXContext _context;

        public AutoAttendantService(CdynePBXContext context)
        {
            _context = context;
        }

        public async Task<List<AutoAttendant>> GetAllByClientId(int clientid, int pageNumber, int pageSize)
        {
            var ret = new List<AutoAttendant>();
            var dialplanidlist = await _context.DialPlans
                .AsNoTracking()
                .Where(x => x.ClientId == clientid && x.Type == (int)DialplanType.AutoAttendant)
                .Select(x => x.DialPlanId)
                .ToListAsync();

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
                    var aa = await GetAAById(x);
                    ret.Add(aa);
                }
            }
            return ret;
        }

        public async Task<AutoAttendant> GetTemplate(int ClientID)
        {
            var templateDialPlanId = _context.DialPlanTemplates
                .AsNoTracking()
                .Where(x => x.DialPlanTemplateId == 1)
                .Select(x => x.DialPlanId)
                .FirstOrDefault();

            var AA = await GetAAById(templateDialPlanId);
            AA.id = default;
            AA.PlanName = "New AutoAttendant";
            AA.Type = (int)DialplanType.AutoAttendant;
            AA.ClientId = ClientID;
            return AA;
        }

        public async Task<AutoAttendant> GetAAById(int dialplanid)
        {
            var AA = new AutoAttendant();
            AA.id = dialplanid;
            var dp = await _context.DialPlans
                .AsNoTracking()
                .Where(x => x.DialPlanId == dialplanid)
                .FirstOrDefaultAsync();

            AA.DidList = _context.NumberPools
                .Where(x => x.DialPlanId == dialplanid)
                .Select(x => DidDto.DidToDto(x))
                .ToListAsync().Result;

            AA.PlanName = dp.PlanName;
            AA.Type = (int)DialplanType.AutoAttendant;
            AA.ClientId = dp.ClientId;

            var memberlist = await _context.DialPlanMembers
                .AsNoTracking()
                .Where(x => x.DialPlanId == dialplanid)
                .ToListAsync();

            AA.TimeZone = await _context.PbxTimeZones
                .AsNoTracking()
                .Where(x => x.PbxTimeZoneId == dp.TimeZoneId)
                .FirstOrDefaultAsync();

            AA.Routing = new List<DigitRoute>();
            var currentdigit = "";
            var transfermessage = "";
            foreach (var x in memberlist)
            {
                var args = UtilityService.ParseSpecialArgs(x.SpecialArgs);
                if (x.DialPlanExtension != default)
                {

                    if (x.DialPlanExtension == "open")
                    {
                        if (x.ExtensionLineNum == (int)OpenLineNumbers.OpenGreeting)
                        {
                            args = UtilityService.ParseSpecialArgs(x.SpecialArgs);
                            if (args.TryGetValue("text", out string Greeting))
                            {
                                AA.TtsForOpenGreeting = true;
                                AA.OpenGreetingText = Greeting;
                            }
                            else if (args.TryGetValue("soundid", out string soundid))
                            {
                                AA.TtsForOpenGreeting = false;
                                if (Guid.TryParse(soundid, out Guid soundkey))
                                {
                                    AA.OpenGreetingSoundFileName = soundkey.ToString(); //TODO: Get sound by key
                                }
                            }
                        }
                        else
                        {
                            continue;
                        }
                    }
                    else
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
                    }
                }
                else if (x.ExtensionLineNum == (int)DefaultLineNumbers.ClosedGreeting)
                {
                    if (args.TryGetValue("text", out string Greeting))
                    {
                        AA.TtsForClosedGreeting = true;
                        AA.ClosedGreetingText = Greeting;
                    }
                    else if (args.TryGetValue("soundid", out string soundid))
                    {
                        AA.TtsForClosedGreeting = false;

                        if (Guid.TryParse(soundid, out Guid soundkey))
                        {
                            AA.ClosedGreetingSoundFileName = soundkey.ToString(); //TODO: Get sound by key
                        }
                    }
                }
                else if (x.ExtensionLineNum == (int)DefaultLineNumbers.OpenHours1 && x.ApplicationId == (int)Applications.TimeCheck) //Time Parse special args open
                {
                    AA.OpenHours1 = UtilityService.ParseDateTimeArgs(x.SpecialArgs);
                }
                else if (x.ExtensionLineNum == (int)DefaultLineNumbers.OpenHours2 && x.ApplicationId == (int)Applications.TimeCheck) //Time Parse special args open
                {
                    AA.OpenHours2 = UtilityService.ParseDateTimeArgs(x.SpecialArgs);
                }
                else if (x.ExtensionLineNum == (int)DefaultLineNumbers.OpenHours3 && x.ApplicationId == (int)Applications.TimeCheck) //Time Parse special args open
                {
                    AA.OpenHours3 = UtilityService.ParseDateTimeArgs(x.SpecialArgs);
                }
            }
            return AA;
        }

        public async Task<bool> DeleteAutoAttendant(int id)
        {
            var dialplantoremove = _context.DialPlans
                .Where(x=>x.DialPlanId == id && x.Type == (int)DialplanType.AutoAttendant)
                .FirstOrDefault();

            if (dialplantoremove == default)
            {
                return false;
            }

            //Lets get rid of its traces as well //FIXTHIS Need to add a check to make sure its not in a CallFlow shouldnt allow it to be deleted if so. Instead lets return the Call Flow info so they can go check it or whatever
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

        //FIXTHIS: Finish Soundfile version of auto attendant greeting
        //public async Task<string> ParseGreetingOptions(CdynePBXContext _context, DialPlanMember x)
        //{
        //    args = UtilityService.ParseSpecialArgs(x.SpecialArgs);
        //    if (args.TryGetValue("text", out string Greeting))
        //    {
        //        AA.TtsForOpenGreeting = true;
        //        AA.OpenGreetingText = Greeting;
        //    }
        //    else if (args.TryGetValue("soundid", out string soundid))
        //    {
        //        AA.TtsForClosedGreeting = false;

        //        if (Guid.TryParse(soundid, out Guid soundkey))
        //        {
        //            AA.ClosedGreetingSoundFileName = soundkey.ToString(); 
        //        }

        //    }
        //}

        public async Task<DigitRoute> DialPlanMemberToDigitRoute(DialPlanMember x, string currentdigit, string transfermessage, int clientid)
        {
            var dr = DigitRoute.GetDigitTemplate(x);
            if (x.ExtensionLineNum == (int)DigitLineNumbers.TransferMessage)
            {
                if (x.ApplicationId == (int)Applications.Sound_PlayTTS)
                {
                    var args = UtilityService.ParseSpecialArgs(x.SpecialArgs);
                    currentdigit = x.DialPlanExtension;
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
                if (x.DialPlanExtension == currentdigit)
                {
                    if (!string.IsNullOrEmpty(transfermessage))
                    {
                        dr.TransferMessage = transfermessage;
                    }
                }
                var test = UtilityService.ParseSpecialArgs(x.SpecialArgs);
                if (test.TryGetValue("todial", out string extension)) //lets see if its an extension 
                {
                    if (int.TryParse(extension, out int result))
                    {
                        var user = await _context.PhoneUsers
                            .Where(x => x.Extension == result && x.ClientId == clientid)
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

        public async Task<AutoAttendant> CreateAutoAttendant(AutoAttendant aa)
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
                        var (error, specialargs) = await UtilityService.SpecialArgsBuilder(Applications.TimeCheck.ToString(), aa.OpenHours1, aa.TimeZone, "open");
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
                        var (error, specialargs) = await UtilityService.SpecialArgsBuilder(Applications.TimeCheck.ToString(), aa.OpenHours2, aa.TimeZone, "open");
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
                        var (error, specialargs) = await UtilityService.SpecialArgsBuilder(Applications.TimeCheck.ToString(), aa.OpenHours3, aa.TimeZone, "open");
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
                        var (error, specialargs) = await UtilityService.SpecialArgsBuilder(Applications.Sound_PlayTTS.ToString(), aa.ClosedGreetingText);
                        if (!error)
                        {
                            x.SpecialArgs = specialargs;
                            x.ApplicationId = (int)Applications.Sound_PlayTTS;
                        }
                        else
                        {
                            //ADDLOG: Add Logging Debug.WriteLine(specialargs)
                        }
                    }
                    else if (x.ExtensionLineNum == (int)DefaultLineNumbers.ClosedGreeting && aa.ClosedGreetingSoundFileName != default)
                    {
                        //TODO Finish Sound File methods
                        var (error, specialargs) = await UtilityService.SpecialArgsBuilder(Applications.Sound_PlaySound.ToString(), aa.ClosedGreetingSoundFileName);
                        if (!error)
                        {
                            x.SpecialArgs = specialargs;
                            x.ApplicationId = (int)Applications.Sound_PlaySound;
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
                        var (error, specialargs) = await UtilityService.SpecialArgsBuilder(Applications.Sound_PlayTTS.ToString(), aa.OpenGreetingText);
                        if (!error)
                        {
                            x.SpecialArgs = specialargs;
                            x.ApplicationId = (int)Applications.Sound_PlayTTS;
                        }
                        else
                        {
                            //ADDLOG: Add Logging Debug.WriteLine(specialargs)
                        }
                    }
                    else if (x.ExtensionLineNum == (int)OpenLineNumbers.OpenGreeting && aa.OpenGreetingSoundFileName != default)
                    {
                        //TODO Finish Sound File methods
                        var (error, specialargs) = await UtilityService.SpecialArgsBuilder(Applications.Sound_PlaySound.ToString(), aa.OpenGreetingSoundFileName);
                        if (!error)
                        {
                            x.SpecialArgs = specialargs;
                            x.ApplicationId = (int)Applications.Sound_PlaySound;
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

            foreach (var x in aa.Routing)
            {
                var dpml = await DigitRoutePlanMemberBuilder(x, id);
                foreach (var z in dpml)
                {
                    z.DialPlanId = id;
                    memberlist.Add(z);
                    dpml = null;
                }
            }
            await _context.DialPlanMembers.AddRangeAsync(memberlist);
            await _context.SaveChangesAsync();

            return await GetAAById(id);
        }

        public async Task<AutoAttendant> EditAutoAttendant(int id, AutoAttendant naa)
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
                        var (error, specialargs) = await UtilityService.SpecialArgsBuilder(Applications.TimeCheck.ToString(), naa.OpenHours1, naa.TimeZone, "open");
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
                        var (error, specialargs) = await UtilityService.SpecialArgsBuilder(Applications.TimeCheck.ToString(), naa.OpenHours2, naa.TimeZone, "open");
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
                        var (error, specialargs) = await UtilityService.SpecialArgsBuilder(Applications.TimeCheck.ToString(), naa.OpenHours3, naa.TimeZone, "open");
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
                        var (error, specialargs) = await UtilityService.SpecialArgsBuilder(Applications.Sound_PlayTTS.ToString(), naa.ClosedGreetingText);
                        if (!error)
                        {
                            x.SpecialArgs = specialargs;
                            x.ApplicationId = (int)Applications.Sound_PlayTTS;
                            _context.Entry(x).State = EntityState.Modified;
                        }
                        else
                        {
                            //ADDLOG: Add Logging Debug.WriteLine(specialargs)
                        }
                    }
                    else if (x.ExtensionLineNum == (int)DefaultLineNumbers.ClosedGreeting && naa.ClosedGreetingSoundFileName != default)
                    {
                        var (error, specialargs) = await UtilityService.SpecialArgsBuilder(Applications.Sound_PlaySound.ToString(), naa.ClosedGreetingText);
                        if (!error)
                        {
                            x.SpecialArgs = specialargs;
                            x.ApplicationId = (int)Applications.Sound_PlaySound;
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
                        var (error, specialargs) = await UtilityService.SpecialArgsBuilder(Applications.Sound_PlayTTS.ToString(), naa.OpenGreetingText);
                        if (!error)
                        {
                            x.SpecialArgs = specialargs;
                            x.ApplicationId = (int)Applications.Sound_PlayTTS;
                            _context.Entry(x).State = EntityState.Modified;
                        }
                        else
                        {
                            //ADDLOG: Add Logging Debug.WriteLine(specialargs)
                        }
                    }
                    else if (x.ExtensionLineNum == (int)DefaultLineNumbers.ClosedGreeting && naa.OpenGreetingSoundFileName != default)
                    {
                        // var scontext = new CdynePBXSoundContext();
                        //var soundfile = await _context.sound
                        //FIXTHIS: Change to Sound File
                        var (error, specialargs) = await UtilityService.SpecialArgsBuilder(Applications.Sound_PlaySound.ToString(), naa.OpenGreetingSoundFileName);
                        if (!error)
                        {
                            x.SpecialArgs = specialargs;
                            x.ApplicationId = (int)Applications.Sound_PlaySound;
                            _context.Entry(x).State = EntityState.Modified;
                        }
                        else
                        {
                            //ADDLOG: Add Logging Debug.WriteLine(specialargs)
                        }
                    }
                }
                await _context.SaveChangesAsync();
                //var dr = new DigitRoute();
                //switch (x.DialPlanExtension)
                //{
                //    case "#":
                //        dr = naa.Routing.Where(x => x.Digit == "#").FirstOrDefault();
                //        if (dr.)
                //        //if ( == )
                //        break;
                //    case "*":
                //        break;
                //    case "0":
                //        break;
                //    case "1":
                //        break;
                //    case "2":
                //        break;
                //    case "3":
                //        break;
                //    case "4":
                //        break;
                //    case "5":
                //        break;
                //    case "6":
                //        break;
                //    case "7":
                //        break;
                //    case "8":
                //        break;
                //    case "9":
                //        break;
                //    default:
                //        break;
                //}
            }
            //await _context.SaveChangesAsync();

            if (naa.Routing.Count > 0)
            {
                var oldaa = await GetAAById(naa.id);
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
            }

            return await GetAAById(id);
        }

        //private async Task<DialPlan> ExtractDialPlanInfo(AutoAttendant aa)
        //{
        //    var dp = new DialPlan();
        //    dp.DialPlanId = aa.id;
        //    dp.ClientId = aa.ClientId;
        //    dp.
        //}

        //private async Task<List<DialPlanMember>> ExtractDialMemberInfo(List<DigitRoute> drl)
        //{

        //}

        public bool DialPlanMemberDigitRouteMerge(DigitRoute dr, ref DialPlanMember dpm)
        {
            return false;
        }


        public async Task<List<DialPlanMember>> DigitRoutePlanMemberBuilder(DigitRoute dr, int dialplanid)
        {
            var dpml = new List<DialPlanMember>();
            var dpm1 = new DialPlanMember();
            var dpm2 = new DialPlanMember();
            await Task.Run(() =>
            {
                switch (dr.DestinationType.ToLower().Trim())
                {
                    case "user":
                        dpm1.DialPlanId = dialplanid;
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

                        dpm2.DialPlanId = dialplanid;
                        dpm2.DialPlanExtension = dr.Digit;
                        dpm2.ExtensionLineNum = 2;
                        dpm2.ApplicationId = 1;
                        dpm2.Note = $"WSdial {user.FirstName} {user.LastName}";
                        dpm2.SpecialArgs = $"todial={user.Extension}";
                        dpml.Add(dpm2);
                        break;
                    case "autoattendant":
                        dpm1.DialPlanId = dialplanid;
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
                        dpm2.DialPlanId = dialplanid;
                        dpm2.DialPlanExtension = dr.Digit;
                        dpm2.ExtensionLineNum = 2;
                        dpm2.ApplicationId = 10;
                        dpm2.Note = $"WSGoto {aadialplan.PlanName}";
                        dpm2.SpecialArgs = $"dialplan={aadialplan.DialPlanKey}";
                        dpml.Add(dpm2);
                        break;
                    case "callflow":
                        dpm1.DialPlanId = dialplanid;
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

                        dpm2.DialPlanId = dialplanid;
                        dpm2.DialPlanExtension = dr.Digit;
                        dpm2.ExtensionLineNum = 2;
                        dpm2.ApplicationId = 10;
                        dpm2.Note = $"WSGoto {cfdialplan.PlanName}";
                        dpm2.SpecialArgs = $"dialplan={cfdialplan.DialPlanKey}";
                        dpml.Add(dpm2);
                        break;
                    default: //  dr.DestinationType = "unassigned"
                        dpm1.DialPlanId = dialplanid;
                        dpm1.DialPlanExtension = dr.Digit;
                        dpm1.ExtensionLineNum = 1;
                        dpm1.ApplicationId = 19;
                        dpm1.Note = "TTS";
                        dpm1.SpecialArgs = string.IsNullOrEmpty(dr.TransferMessage) ? "voice=Amy;text=Invalid option, please try again" : "voice=Amy;text=" + dr.TransferMessage;
                        dpml.Add(dpm1);
                        dpm2.DialPlanId = dialplanid;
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

        public DialPlanMember DigitRouteToDialPlanMember(DigitRoute d)
        {
            return new DialPlanMember
            {
                DialPlanExtension = d.Digit,
                ExtensionLineNum = d.ExtensionLineNum,
                ApplicationId = (int)d.ApplicationId,
                SpecialArgs = d.DestinationType == "User" ? "User" : d.DestinationType == "AutoAttendant" ? "AutoAttendant" : d.DestinationType == "CallFlow" ? "CallFlow" : "n/a",
                Note = d.DestinationId.ToString()
            };
        }

        public async Task<List<PbxTimeZone>> GetAllTimeZones()
        {
            return await _context.PbxTimeZones
                .AsNoTracking()
                .ToListAsync();
        }

        public bool AutoAttendantExistsById(int id)
        {
            return _context.DialPlans
                .Any(x => x.DialPlanId == id && x.Type == (int)DialplanType.AutoAttendant);
        }

        public bool AutoAttendantExistsByClientId(int clientid)
        {
            return _context.DialPlans
                .Any(x => x.ClientId == clientid && x.Type == (int)DialplanType.AutoAttendant);
        }

        public bool TemplateExists(int clientid)
        {
            return _context.DialPlans
                .Any(x => x.ClientId == clientid && x.Type == (int)DialplanType.AutoAttendant);
        }

        public async Task<int> GetAutoAttendantsCount(int clientId)
        {
            return await _context.DialPlans
                .AsNoTracking()
                .Where(x => x.ClientId == clientId && x.Type == (int)DialplanType.AutoAttendant)
                .Select(x => x.DialPlanId)
                .CountAsync();
        }
    }
}
