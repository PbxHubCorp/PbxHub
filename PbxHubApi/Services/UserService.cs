using Microsoft.EntityFrameworkCore;
using pbxc;
using PbxHub.Shared.Wrappers;
using PbxHubApi.Common.NumberRouteModels;
using PbxHubApi.Common.QueueModels;
using PbxHubApi.Common.SharedModels;
using PbxHubApi.Common.UserModels;
using PbxHubApi.Database.Contexts.SqlServer;
using PbxHubApi.Database.PbxModels;
using PbxHubApi.Helpers;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.ServiceModel;
using System.Threading.Tasks;
using UserState = PbxHubApi.Database.PbxModels.UserState;

namespace PbxHubApi.Services
{
    public interface IUserService
    {
        Task<(List<UserLite>, int)> GetUsers(int pageNumber, int pageSize, string searchText);
        Task<(List<UserDto>, int)> GetPhoneUsersByClientId(int clientId, int pageNumber, int pageSize, string searchText);
        Task<UserDto> CreatePhoneUser(int clientId, UserDto phoneUserdto);
        Task<UserDto> GetPhoneUserById(int userId);
        Task<UserDto> UpdatePhoneUser(int userId, UserDto phoneUserDto);
        Task<bool> ArchivePhoneUser(int userId);
        Task<bool> PhoneUserExistsById(int userId);
        Task<bool> PhoneUserExistsByKey(Guid userKey);
        Task<List<LicenseType>> GetLicenseTypes();
        Task<List<UserDto>> GetVoicemailUsers(int clientId);
        Task<WebPhoneInfo> GetWebPhoneInfoById(int userId);
        Task<WebPhoneInfo> GetWebPhoneInfoByKey(Guid userKey);
        Task<bool> CreateWebServiceLogins(int clientId);
        Task<(List<QueueDto>, int)> GetQueues(int userId, int pageNumber, int pageSize, string searchText);
        Task<List<DestinationType>> GetCallForwardDestinationTypes();
        Task<Response<Guid>> ApiDialPhone(IPAddress pbxIp, AutoAnswerDial autoAnswerDial);
        Task<Response<bool>> ApiEndCall(IPAddress pbxIp, Guid channelKey);
        Task<Response<bool>> PauseChannelMonitor(IPAddress pbxIp, Guid channelKey);
        Task<Response<bool>> ResumeChannelMonitor(IPAddress pbxIp, Guid channelKey);
        Task<Response<bool>> ManualEndWrap(IPAddress pbxIp, Guid userKey, string reason = "Default");
        Task<Response<bool>> FollowMeToggle(Guid UserKey);
        Task<Response<List<DirectoryUser>>> GetDirectory(Guid UserKey);
        Task<Response<DirectoryUser>> GetUserState(Guid UserKey, int Extension);
        Task<Response> ToggleDnd(IPAddress pbxIp, Guid UserKey);
        Task<Response> ResetVoiceMailPin(int userId, int value);
    }

    public class UserService : IUserService
    {
        private readonly IVoiceMailService voiceMailService;
        private readonly SCdynePBXContext _context;
        private readonly ILogger _logger;

        public UserService(SCdynePBXContext context, ILogger logger, IVoiceMailService vmService)
        {
            _context = context;
            voiceMailService = vmService;
            _logger = logger.ForContext<UserService>();
        }

        public async Task<(List<UserLite>, int)> GetUsers(int pageNumber, int pageSize, string searchText)
        {
            List<UserLite> users = new List<UserLite>();

            var pUsers = await _context.PhoneUsers
                .AsNoTracking()
                .Where(x => x.Archive == false)
                .ToListAsync();

            foreach (var pUser in pUsers)
            {
                var luser = await _context.LoginUsers
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.UserId == pUser.UserId);

                var client = await _context.Clients
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.ClientId == pUser.ClientId);

                var user = UserLite.ToDto(pUser);
                user.PortalEmail = luser != null ? luser.Email : string.Empty;
                user.ClientName = client != null ? client.ClientName : string.Empty;

                users.Add(user);
            }

            users = users
                .Where(x => string.IsNullOrEmpty(searchText) ||
                    x.FirstName.ToLower().Contains(searchText.ToLower()) ||
                    x.LastName.ToLower().Contains(searchText.ToLower()) ||
                    x.PortalEmail.ToLower().Contains(searchText.ToLower()))
                .ToList();

            int totalCount = users.Count;

            if (pageSize > 0)
            {
                users = users
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();
            }

            return (users, totalCount);
        }

        public async Task<(List<UserDto>, int)> GetPhoneUsersByClientId(int clientId, int pageNumber, int pageSize, string searchText)
        {
            var ret = new List<UserDto>();

            var phoneUsers = await _context.PhoneUsers
                .AsNoTracking()
                .Where(
                    x => x.ClientId == clientId &&
                    !x.Archive &&
                    (string.IsNullOrEmpty(searchText) ||
                        x.FirstName.ToLower().Contains(searchText.ToLower()) ||
                        x.LastName.ToLower().Contains(searchText.ToLower()) ||
                        x.Email.ToLower().Contains(searchText.ToLower()) ||
                        x.Extension.ToString().Contains(searchText.ToLower())
                    ))
                .Select(x => x.UserId)
                .ToListAsync();

            int totalCount = phoneUsers.Count;

            if (pageSize > 0)
            {
                phoneUsers = phoneUsers
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();
            }

            foreach (var id in phoneUsers)
            {
                var retuser = await GetPhoneUserById(id);
                ret.Add(retuser);
            }
            return (ret, totalCount);
        }

        public async Task<UserDto> CreatePhoneUser(int clientId, UserDto phoneUserDto)
        {
            try
            {
                if (await CheckLevelCounts(clientId, phoneUserDto.LicenseType) == false)
                {
                    return null;
                }

                if (phoneUserDto.AuthLevel < 1 || phoneUserDto.AuthLevel > 4)
                {
                    phoneUserDto.AuthLevel = 4;
                }

                bool startlocked = false;
                if (!string.IsNullOrEmpty(phoneUserDto.PortalEmail))
                {
                    var lu = await _context.LoginUsers
                        .Where(x => x.Email == phoneUserDto.PortalEmail)
                        .FirstOrDefaultAsync();

                    if (lu != null)
                    {
                        if (lu.Archive)
                        {
                            lu.Email += Guid.NewGuid();
                        }
                        else
                        {
                            phoneUserDto.PortalEmail = Guid.NewGuid().ToString().Replace("-", "") + "@randomemail.tech";
                            startlocked = true;
                            //ADDLOG //loginEmail already exists
                        }
                    }
                }
                else if (string.IsNullOrEmpty(phoneUserDto.PortalEmail))
                {
                    phoneUserDto.PortalEmail = Guid.NewGuid().ToString().Replace("-", "") + "@randomemail.tech";
                }

                if (!AuthHelper.IsValidEmail(phoneUserDto.PortalEmail))
                {
                    startlocked = true;
                    phoneUserDto.PortalEmail = Guid.NewGuid().ToString().Replace("-", "") + "@randomemail.tech";
                }

                if (phoneUserDto.Extension == 0)
                {
                    var list = await _context.PhoneUsers
                        .AsNoTracking()
                        .Where(x => x.ClientId == clientId && !x.Archive)
                        .Select(x => x.Extension)
                        .OrderByDescending(x => x)
                        .ToListAsync();

                    if (list != null)
                    {
                        int min = list.Min(), max = list.Max();
                        var result = Enumerable.Range(min, max - min + 1).Except(list).FirstOrDefault();
                        phoneUserDto.Extension = result == 0 ? ++max : result; // TODO : Set Client default ext range so we can start from the beginning again
                    }
                    else
                    {
                        throw new NotImplementedException(); //ADDLOG
                    }
                }

                if (phoneUserDto.LicenseType != null && phoneUserDto.LicenseType.id == 0)
                {
                    phoneUserDto.LicenseType.id = 3;
                }
                else if (phoneUserDto.LicenseType == null)
                {
                    phoneUserDto.LicenseType = new LicenseType
                    {
                        id = 3
                    };
                }

                if (phoneUserDto.RingTime is 0)
                {
                    phoneUserDto.RingTime = 35;
                }

                var phoneUser = UserDto.NewUser(phoneUserDto);
                phoneUser.ClientId = clientId;
                phoneUser.CallForwardEnabled = await ProcessCallForwarding(phoneUserDto, phoneUser);
                phoneUser.SipPassword = phoneUserDto.SipPassword;

                phoneUser.CallerId = await GetUserCallerId(phoneUserDto, phoneUser);

                phoneUser.CallerIdname = await _context.Clients
                    .Where(x => x.ClientId == clientId)
                    .Select(x => x.CallerIdname)
                    .FirstOrDefaultAsync();

                if (phoneUserDto.CallerIdPool != null)
                {
                    var cidpool = await _context.NumberPoolNames.FindAsync(phoneUserDto.CallerIdPool.PoolId);
                    if (cidpool != null)
                    {
                        var dp = await _context.DialPlans.FindAsync(cidpool.DialPlanId);
                        phoneUser.DefaultDialPlan = dp.DialPlanKey;
                    }
                }

                await _context.PhoneUsers.AddAsync(phoneUser);
                await _context.SaveChangesAsync();

                if (phoneUserDto.FollowMes != null)
                {
                    await ProcessFollowMe(clientId, phoneUser.UserId, phoneUserDto);
                }

                if (!await _context.FollowMes.AnyAsync(x => x.UserId == phoneUser.UserId) && phoneUser.FollowMeEnabled)
                {
                    phoneUser.FollowMeEnabled = false;
                    _context.Entry(phoneUser).State = EntityState.Modified;
                    await _context.SaveChangesAsync();
                }


                //Set the default voice mail pin 
                await ResetVoiceMailPin(phoneUser.UserId, phoneUser.Extension);

                //AUTH: Check if auth user has permission to update the auth level this high
                var loginuser = new LoginUser();
                loginuser.AuthLevel = phoneUserDto.AuthLevel;
                loginuser.ChangePasswordPrompt = true;
                loginuser.ClientId = clientId;
                loginuser.Email = phoneUserDto.PortalEmail.ToLower();
                loginuser.Locked = startlocked;
                var passhash = AuthHelper.GeneratePasswordHash("password", out byte[] passsalt);
                loginuser.Hash = passhash;
                loginuser.Salt = passsalt;
                loginuser.UserId = phoneUser.UserId;
                loginuser.BadAttempts = 0;
                _context.LoginUsers.Add(loginuser);
                await _context.SaveChangesAsync();

                return await GetPhoneUserById(phoneUser.UserId);
            }
            catch (DbUpdateConcurrencyException)
            {
                return null;
            }
        }

        private async Task<bool> CheckLevelCounts(int clientId, LicenseType licenseType)
        {
            var _client = await _context.Clients
                .Where(x => x.ClientId == clientId)
                .FirstOrDefaultAsync();

            int lowLevelCount = _client.BasicLevelUsers;
            int midLevelCount = _client.MidLevelUsers;
            int topLevelCount = _client.AdvancedUsers;

            var pUsers = await _context.PhoneUsers
                .AsNoTracking()
                .Where(x => x.Archive == false && x.ClientId == clientId)
                .ToListAsync();

            int curLowLevelCount = pUsers.FindAll(x => x.LicenseType == (int)LicenseLevel.LowLevel).Count();
            int curMidLevelCount = pUsers.FindAll(x => x.LicenseType == (int)LicenseLevel.MidLevel).Count();
            int curTopLevelCount = pUsers.FindAll(x => x.LicenseType == (int)LicenseLevel.TopLevel).Count();

            if (licenseType != null && licenseType.id == 0)
            {
                licenseType.id = (int)LicenseLevel.LowLevel;
            }
            else if (licenseType == null)
            {
                licenseType = new LicenseType
                {
                    id = (int)LicenseLevel.LowLevel
                };
            }

            if (licenseType.id == (int)LicenseLevel.TopLevel && curTopLevelCount < topLevelCount)
            {
                return true;
            }

            if (licenseType.id == (int)LicenseLevel.MidLevel && curMidLevelCount < midLevelCount)
            {
                return true;
            }

            if (licenseType.id == (int)LicenseLevel.LowLevel && curLowLevelCount < lowLevelCount)
            {
                return true;
            }

            return false;
        }

        private async Task<bool> ProcessCallForwarding(UserDto phoneUserDto, PhoneUser phoneUser)
        {
            var uservar = await _context.UserVariables
                .Where(x => x.VariableName == "callforwarddestination" && x.UserId == phoneUserDto.UserId)
                .FirstOrDefaultAsync();
            phoneUser.CallForwardEnabled = phoneUserDto.CallForwarding.Enabled;
            switch ((DestinationTypes)phoneUserDto.CallForwarding.Destination.Type.id)
            {
                case DestinationTypes.CallFlow:
                    var callFlowKey = await _context.DialPlans
                        .Where(x => x.DialPlanId == phoneUserDto.CallForwarding.Destination.id && x.Type == (int)DestinationTypes.CallFlow)
                        .Select(x => x.DialPlanKey)
                        .FirstOrDefaultAsync();
                    if (callFlowKey == default)
                    {
                        phoneUser.CallForwardEnabled = false;
                        break;
                    }

                    if (uservar == null)
                    {
                        uservar = new UserVariable
                        {
                            UserId = phoneUserDto.UserId,
                            VariableName = "callforwarddestination",
                            VariableValue = $"dialplan;{callFlowKey}"
                        };
                        _context.UserVariables.Add(uservar);
                    }
                    else
                    {
                        uservar.VariableValue = $"dialplan;{callFlowKey}";
                        _context.Entry(uservar).State = EntityState.Modified;
                    }

                    break;
                case DestinationTypes.AutoAttendant:
                    var AutoAttendantKey = await _context.DialPlans
                        .Where(x => x.DialPlanId == phoneUserDto.CallForwarding.Destination.id && x.Type == (int)DestinationTypes.AutoAttendant)
                        .Select(x => x.DialPlanKey)
                        .FirstOrDefaultAsync();
                    if (AutoAttendantKey == default)
                    {
                        phoneUser.CallForwardEnabled = false;
                        break;
                    }

                    if (uservar is null)
                    {
                        uservar = new UserVariable
                        {
                            UserId = phoneUserDto.UserId,
                            VariableName = "callforwarddestination",
                            VariableValue = $"dialplan;{AutoAttendantKey}"
                        };
                        _context.UserVariables.Add(uservar);
                    }
                    else
                    {
                        uservar.VariableValue = $"dialplan;{AutoAttendantKey}";
                        _context.Entry(uservar).State = EntityState.Modified;
                    }
                    break;
                case DestinationTypes.User:
                    var UserKey = await _context.PhoneUsers
                        .Where(x => x.UserId == phoneUserDto.CallForwarding.Destination.id)
                        .Select(x => x.UserKey)
                        .FirstOrDefaultAsync();
                    if (UserKey == default)
                    {
                        phoneUser.CallForwardEnabled = false;
                        break;
                    }
                    
                    if (uservar is null)
                    {
                        uservar = new UserVariable
                        {
                            UserId = phoneUserDto.UserId,
                            VariableName = "callforwarddestination",
                            VariableValue = $"user;{UserKey}"
                        };
                        _context.UserVariables.Add(uservar);
                    }
                    else
                    {
                        uservar.VariableValue = $"user;{UserKey}";
                        _context.Entry(uservar).State = EntityState.Modified;
                    }
                    break;
                default:
                    phoneUser.CallForwardEnabled = false;
                    break;
            }
            await _context.SaveChangesAsync();
            return phoneUser.CallForwardEnabled;
        }

        public async Task<List<DestinationType>> GetCallForwardDestinationTypes()
        {
            await Task.CompletedTask;
            return new List<DestinationType>
            {
                new (DestinationTypes.User),
                new (DestinationTypes.AutoAttendant),
                new (DestinationTypes.CallFlow)
            };
        }

        public async Task<UserDto> GetPhoneUserById(int userId)
        {
            var phoneUser = await _context.PhoneUsers.FindAsync(userId);

            if (phoneUser == null)
            {
                return null;
            }

            var ret = UserDto.ToDto(phoneUser);
            var pi = await _context.LoginUsers
                .AsNoTracking()
                .Where(x => x.UserId == userId)
                .Select(x => new { x.Email, x.Locked, x.AuthLevel })
                .FirstOrDefaultAsync();

            var uservars = await _context.UserVariables
                .Where(x => x.UserId == phoneUser.UserId)
                .ToListAsync();

            var callforwardinfo = uservars
                .FirstOrDefault(x => x.VariableName == "callforwarddestination");
            ret.CallForwarding = new CallForwarding();
            ret.CallForwarding.Enabled = phoneUser.CallForwardEnabled;
            if (callforwardinfo != null)
            {
                if (callforwardinfo.VariableValue.Contains("dialplan"))
                {
                    var val = callforwardinfo.VariableValue
                        .Remove(0, callforwardinfo.VariableValue.IndexOf(";") + 1);
                    if (Guid.TryParse(val, out var valguid))
                    {
                        var dest = await _context.DialPlans
                            .Where(x => x.DialPlanKey == valguid)
                            .FirstOrDefaultAsync();
                        ret.CallForwarding.Destination = dest == null ?
                            new Destination(0, "none", DestinationTypes.Unassigned) :
                            new Destination(dest.DialPlanId, dest.PlanName, (DestinationTypes)dest.Type);
                    }
                }

                if (callforwardinfo.VariableValue.Contains("user"))
                {
                    var val = callforwardinfo.VariableValue
                        .Remove(0, callforwardinfo.VariableValue.IndexOf(";") + 1);
                    if (Guid.TryParse(val, out var valguid))
                    {
                        var dest = await _context.PhoneUsers
                            .Where(x => x.UserKey == valguid)
                            .FirstOrDefaultAsync();
                        ret.CallForwarding.Destination = dest == null ?
                            new Destination(0, "none", DestinationTypes.Unassigned) :
                            new Destination(dest.UserId, $"{dest.FirstName} {dest.LastName}", DestinationTypes.User);
                    }
                }
            }
            else
            {
                ret.CallForwarding = new CallForwarding();
            }

            ret.CallerId = long.TryParse(phoneUser.CallerId, out long pn) ? pn : default; //todo make sure its a clean number may not be needed because they will only be able to select from the phone numbers list we give them

            if (phoneUser.DefaultDialPlan != Guid.Parse("8dfebfb1-322c-46aa-a952-687551c99cdc"))
            {
                var dp = await _context.DialPlans
                    .AsNoTracking()
                    .Where(x => x.DialPlanKey == phoneUser.DefaultDialPlan)
                    .FirstOrDefaultAsync();

                if (dp != null)
                {
                    var calleridpool = await _context.NumberPoolNames
                        .AsNoTracking()
                        .Where(x => x.DialPlanId == dp.DialPlanId)
                        .FirstOrDefaultAsync();

                    if (calleridpool != null)
                    {
                        ret.CallerIdPool = new CallerIdPool();
                        ret.CallerIdPool.ClientId = calleridpool.ClientId;
                        ret.CallerIdPool.PoolName = calleridpool.NumberPoolName1;
                        ret.CallerIdPool.PoolId = calleridpool.NumberPoolNameId;
                    }
                }
            }
            ret.PortalEmail = pi.Email;
            ret.PortalLocked = pi.Locked;
            ret.AuthLevel = pi.AuthLevel;
            ret.LicenseType = GetLicenseType(phoneUser.LicenseType);

            ret.DidList = await _context.NumberPools
                .AsNoTracking()
                .Where(x => x.UserId == phoneUser.UserId)
                .Select(x => DidDto.ToDto(x))
                .ToListAsync();

            ret.FollowMes = await _context.FollowMes
                .AsNoTracking()
                .Where(x => x.UserId == phoneUser.UserId)
                .Select(x => FollowMeDto.ToDto(x))
                .ToListAsync();

            return ret;
        }

        public async Task<UserDto> UpdatePhoneUser(int userId, UserDto phoneUserDto)
        {
            try
            {
                var uToUpdate = await _context.PhoneUsers.FindAsync(userId);

                if (phoneUserDto.LicenseType != null && uToUpdate.LicenseType != phoneUserDto.LicenseType.id)
                {
                    if (await CheckLevelCounts(uToUpdate.ClientId.Value, phoneUserDto.LicenseType) == false)
                    {
                        return null;
                    }
                }

                bool updateluser = false;
                var lusertoupdate = await _context.LoginUsers
                    .Where(x => x.UserId == userId)
                    .FirstOrDefaultAsync();
                // by reference because the entity obj is tracked
                if (!UserDto.Merge(phoneUserDto, ref uToUpdate)) return null;

                uToUpdate.CallForwardEnabled = await ProcessCallForwarding(phoneUserDto, uToUpdate);
                if (phoneUserDto.Enabled == true && phoneUserDto.LicenseType.id == 0)
                {
                    phoneUserDto.Enabled = false;
                }

                uToUpdate.CallerId = await GetUserCallerId(phoneUserDto, uToUpdate);

                if (lusertoupdate.Email != phoneUserDto.PortalEmail.ToLower())
                {
                    var lu = await _context.LoginUsers
                        .Where(x => x.Email == phoneUserDto.PortalEmail)
                        .FirstOrDefaultAsync();

                    if (lu != null)
                    {
                        if (lu.Archive)
                        {
                            //Archived user with duplicate email we can safely randomize email here to avoid conflicts.
                            lu.Email += Guid.NewGuid();
                            _context.Entry(lu).State = EntityState.Modified;
                            await _context.SaveChangesAsync();
                        }
                    }
                    else
                    {
                        lusertoupdate.Email = phoneUserDto.PortalEmail;
                        updateluser = true;
                    }

                }
                if (lusertoupdate.AuthLevel != phoneUserDto.AuthLevel) //AUTH need to make sure the user submitting the changes has the authority to do this
                {
                    lusertoupdate.AuthLevel = phoneUserDto.AuthLevel;
                    updateluser = true;
                }
                if (lusertoupdate.Locked != phoneUserDto.PortalLocked)
                {
                    if (!phoneUserDto.PortalLocked)
                    {
                        lusertoupdate.BadAttempts = 0;
                    }
                    lusertoupdate.Locked = phoneUserDto.PortalLocked;
                    updateluser = true;
                }

                if (updateluser)
                {
                    _context.Entry(lusertoupdate).State = EntityState.Modified;
                }

                if (phoneUserDto.CallerIdPool != null)
                {
                    var cidpool = await _context.NumberPoolNames.FindAsync(phoneUserDto.CallerIdPool.PoolId);
                    if (cidpool != null)
                    {
                        var dp = await _context.DialPlans.FindAsync(cidpool.DialPlanId);
                        if (dp != null)
                        {
                            uToUpdate.DefaultDialPlan = dp.DialPlanKey;
                        }
                    }
                }
                else
                {
                    uToUpdate.DefaultDialPlan = Guid.Parse("8dfebfb1-322c-46aa-a952-687551c99cdc");
                }

                if (phoneUserDto.FollowMes != null)
                {
                    await ProcessFollowMe(uToUpdate.ClientId, userId, phoneUserDto);
                }

                if (!await _context.FollowMes.AnyAsync(x => x.UserId == userId) && uToUpdate.FollowMeEnabled)
                {
                    uToUpdate.FollowMeEnabled = false;
                }

                _context.Entry(uToUpdate).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                return await GetPhoneUserById(userId);
            }
            catch (DbUpdateConcurrencyException)
            {
                return null;
            }
        }

        private async Task ProcessFollowMe(int? clientId, int userId, UserDto phoneUserDto)
        {
            var followMes = await _context.FollowMes
                .AsNoTracking()
                .Where(x => x.UserId == userId)
                .ToListAsync();

            foreach (var followMeDto in phoneUserDto.FollowMes)
            {
                string dialString;
                //verify its numeric only
                if (!long.TryParse(followMeDto.DialString, out long number)) continue;

                //check to see if we can dial it
                dialString = UtilityHelper.CleanPhone(followMeDto.DialString);


                if (dialString == "Unknown" && followMeDto.DialString.Length < 10)
                {
                    //check to see if its an extension
                    var ext = await _context.PhoneUsers
                        .AnyAsync(x => x.Extension == number
                        && x.ClientId == clientId
                        && x.UserId != userId);

                    if (!ext) continue;

                    dialString = followMeDto.DialString;
                }
                else if (followMeDto.DialString.Length > 11) continue; // only use U.S numbers for now

                followMeDto.DialString = dialString;
                //if its not an extension or number we can dial we should have skipped it by now
                var followMe = FollowMeDto.FromDto(followMeDto);

                //Verify its new
                if (!followMes.Any(x => x.DialString == followMe.DialString))
                {
                    followMe.UserId = userId;
                    _context.FollowMes.Add(followMe);
                }
            }

            foreach (var fm in followMes)
            {
                if (!phoneUserDto.FollowMes
                    .Any(x => x.DialString == fm.DialString))
                {
                    _context.FollowMes.Remove(fm);
                }
            }

            await _context.SaveChangesAsync();
        }

        private async Task<string> GetUserCallerId(UserDto phoneUserDto, PhoneUser uToUpdate)
        {
            string ret;
            if (phoneUserDto.CallerId != 0 && await _context.PhoneNumbers
                    .AnyAsync(x => x.PhoneNumber1 == phoneUserDto.CallerId))
            {
                ret = phoneUserDto.CallerId.ToString();
            }
            else
            {
                ret = await _context.Clients
                          .Where(x => x.ClientId == uToUpdate.ClientId)
                          .Select(x => x.CallerId)
                          .FirstOrDefaultAsync();
            }
           
            if (string.IsNullOrEmpty(ret) || ret.Length < 11 || !long.TryParse(ret, out long x))
            {
                ret = default;
            }

            return ret;
        }

        public async Task<bool> ArchivePhoneUser(int userId)
        {
            try
            {
                var followmes = await _context.FollowMes
                    .Where(x => x.UserId == userId)
                    .ToListAsync();

                if (followmes?.Count > 0)
                {
                    _context.FollowMes.RemoveRange(followmes);
                    await _context.SaveChangesAsync();
                }

                var numberPools = await _context.NumberPools
                    .Where(x => x.UserId == userId)
                    .ToListAsync();

                if (numberPools?.Count > 0)
                {
                    _context.NumberPools.RemoveRange(numberPools);
                    await _context.SaveChangesAsync();
                }

                var queuemembers = await _context.PbxqueueMembers
                    .Where(x => x.UserId == userId)
                    .ToListAsync();

                if (queuemembers?.Count > 0)
                {
                    _context.PbxqueueMembers.RemoveRange(queuemembers);
                    await _context.SaveChangesAsync();
                }

                var uservariables = await _context.UserVariables
                    .Where(x => x.UserId == userId)
                    .ToListAsync();

                if (uservariables?.Count > 0)
                {
                    _context.UserVariables.RemoveRange(uservariables);
                    await _context.SaveChangesAsync();
                }

                var supervisors = await _context.PbxqueueSupervisors
                    .Where(x => x.UserId == userId)
                    .ToListAsync();

                if (supervisors?.Count > 0)
                {
                    _context.PbxqueueSupervisors.RemoveRange(supervisors);
                    await _context.SaveChangesAsync();
                }

                var phoneUser = await _context.PhoneUsers.FindAsync(userId);

                await voiceMailService.ArchiveUserVoicemails(phoneUser.UserKey);

                var luser = await _context.LoginUsers
                    .Where(x => x.UserId == userId)
                    .FirstOrDefaultAsync();

                luser.Archive = true;
                luser.Locked = true;
                luser.Hash = AuthHelper.GeneratePasswordHash(Guid.NewGuid().ToString(), out var passSalt);
                luser.Salt = passSalt;
                //we have to make these unique in case they ever try to re-add someone with the same email. Mine as well use the timestamp for reference.
                luser.Email += ";" + DateTime.UtcNow.ToString().Replace(" ", null);
                phoneUser.Archive = true;
                phoneUser.Enabled = false;
                phoneUser.SipPassword = "U&3rD!&@bL3D";
                _context.Entry(phoneUser).State = EntityState.Modified;
                _context.Entry(luser).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                return true;
            }
            catch (Exception e)
            {
                //TODO: Maybe add some kind of alert since this could break other things if it only half works
                string error = $"Failed to Archive User {userId}";
                _logger.Error(e, error);
                return false;
            }
        }

        public async Task<bool> PhoneUserExistsById(int userId)
        {
            return await _context.PhoneUsers
                .AnyAsync(e => e.UserId == userId && !e.Archive);
        }

        public async Task<bool> PhoneUserExistsByKey(Guid userKey)
        => await _context.PhoneUsers
                .AnyAsync(e => e.UserKey == userKey && !e.Archive);


        public async Task<List<LicenseType>> GetLicenseTypes()
        {
            return await _context.UserLicenseTypes
                .AsNoTracking()
                .Select(x => LicenseType.ToLicenseType(x))
                .ToListAsync();
        }

        public async Task<List<UserDto>> GetVoicemailUsers(int clientId)
        {
            var ret = new List<UserDto>();

            var phoneUsers = await _context.PhoneUsers
                .AsNoTracking()
                .Where(x => x.ClientId == clientId && !x.Archive && x.VoicemailEnabled)
                .Select(x => x.UserId)
                .ToListAsync();

            foreach (var id in phoneUsers)
            {
                var retuser = await GetPhoneUserById(id);
                ret.Add(retuser);
            }
            return ret;
        }

        public async Task<WebPhoneInfo> GetWebPhoneInfoByKey(Guid userKey)
        {
            var userid = await _context.PhoneUsers
                .AsNoTracking()
                .Where(x => x.UserKey == userKey)
                .Select(x => x.UserId)
                .FirstOrDefaultAsync();

            return await GetWebPhoneInfoById(userid);
        }

        public async Task<WebPhoneInfo> GetWebPhoneInfoById(int userId)
        {
            var phoneUser = await _context.PhoneUsers
                .FindAsync(userId);

            var client = await _context.Clients
                .AsNoTracking()
                .Where(x => x.ClientId == phoneUser.ClientId)
                .FirstOrDefaultAsync();

            var pbx = client.DedicatedPbx;
            if (pbx == default)
            {
                pbx = await _context.Clients
               .AsNoTracking()
               .Where(x => x.ClientId == 1)
               .Select(x => x.DedicatedPbx)
               .FirstOrDefaultAsync();
            }

            var pbxcontrol = client.PbxControlUrl;
            if (pbxcontrol == default)
            {
                pbxcontrol = await _context.Clients
                .AsNoTracking()
                .Where(x => x.ClientId == 1)
                .Select(x => x.PbxControlUrl)
                .FirstOrDefaultAsync();
            }

            var ret = new WebPhoneInfo()
            {
                SipUserName = phoneUser.UserKey,
                SipPassword = phoneUser.SipPassword,
                SipServer = pbx,
                SipPort = "1443",
                UserAgent = "Cdyne/WebRTC",
                PhoneApi = pbxcontrol,
                AllowRegistration = phoneUser.Online ? false : true,
                RegisteredIp = phoneUser.PhoneIp == default ? "255.255.255.255" : UtilityHelper.IntToIPString(phoneUser.PhoneIp),
                FirstName = phoneUser.FirstName,
                LastName = phoneUser.LastName,
                Extension = phoneUser.Extension,
                UserId = phoneUser.UserId,
                ClientId = client.LicenseKey
            };

            return ret;
        }

        public async Task<bool> CreateWebServiceLogins(int clientId)
        {
            try
            {
                var userlist = await _context.PhoneUsers
                    .Where(x => x.ClientId == clientId && !x.Archive)
                    .ToListAsync();

                if (userlist?.Count > 0)
                {
                    foreach (var user in userlist)
                    {
                        var phoneUserdto = new UserDto();
                        phoneUserdto.PortalEmail = user.Email;
                        bool startlocked = false;
                        if (!string.IsNullOrEmpty(phoneUserdto.PortalEmail))
                        {
                            var lu = await _context.LoginUsers
                                .Where(x => x.Email == phoneUserdto.PortalEmail && !x.Archive)
                                .FirstOrDefaultAsync();

                            if (lu != null)
                            {
                                phoneUserdto.PortalEmail = Guid.NewGuid().ToString().Replace("-", "") + "@randomemail.tech";
                                startlocked = true;
                                //ADDLOG //loginEmail already exists
                            }
                        }
                        else if (string.IsNullOrEmpty(phoneUserdto.PortalEmail))
                        {
                            phoneUserdto.PortalEmail = Guid.NewGuid().ToString().Replace("-", "") + "@randomemail.tech";
                        }

                        if (!AuthHelper.IsValidEmail(phoneUserdto.PortalEmail))
                        {
                            startlocked = true;
                            phoneUserdto.PortalEmail = Guid.NewGuid().ToString().Replace("-", "") + "@randomemail.tech";
                        }

                        //AUTH: Check if auth user has permission to update the auth level this high
                        var loginuser = new LoginUser();
                        loginuser.AuthLevel = 4;
                        loginuser.ChangePasswordPrompt = true;
                        loginuser.ClientId = clientId;
                        loginuser.Email = phoneUserdto.PortalEmail.ToLower();
                        loginuser.Locked = startlocked;
                        var passhash = AuthHelper.GeneratePasswordHash("password", out byte[] passsalt);
                        loginuser.Hash = passhash;
                        loginuser.Salt = passsalt;
                        loginuser.UserId = user.UserId;
                        loginuser.BadAttempts = 0;
                        _context.LoginUsers.Add(loginuser);
                        await _context.SaveChangesAsync();
                    }
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<(List<QueueDto>, int)> GetQueues(int userId, int pageNumber, int pageSize, string searchText)
        {
            var queues = new List<QueueDto>();

            var queueIds = await _context.PbxqueueMembers
                .AsNoTracking()
                .Where(x => x.UserId == userId)
                .Select(x => x.QueueId)
                .ToListAsync();

            foreach (var id in queueIds)
            {
                var queue = await _context.Pbxqueues.FindAsync(id);

                if (queue != null)
                {
                    var ret = QueueDto.ToDto(queue);
                    var queueType = await _context.QueueTypes.FindAsync(queue.QueueTypeId);
                    ret.QueueType = QueueTypeDto.ToDto(queueType);
                    queues.Add(ret);
                }
            }

            queues = queues
                .Where(x => string.IsNullOrEmpty(searchText) || x.QueueName.ToLower().Contains(searchText.ToLower()))
                .ToList();

            int totalCount = queues.Count;

            if (pageSize > 0)
            {
                queues = queues
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();
            }

            return (queues, totalCount);
        }

        private LicenseType GetLicenseType(int id)
        {
            var ret = new LicenseType();
            var lt = _context.UserLicenseTypes.AsNoTracking().Where(x => x.LicenseTypeId == id).Select(x => LicenseType.ToLicenseType(x)).FirstOrDefault();

            if (lt == null)
            {
                ret.id = 0;
                ret.Name = "None";
            }
            else
            {
                ret = lt;
            }

            return ret;
        }

        public async Task<Response<bool>> FollowMeToggle(Guid UserKey)
        {
            try
            {
                var user = await _context.PhoneUsers
                       .Where(x => x.UserKey == UserKey)
                       .FirstOrDefaultAsync();

                if (user == null) return Response<bool>.Failed("User Not Found");

                var followMes = await _context.FollowMes
                    .Where(x => x.UserId == user.UserId)
                    .ToListAsync();

                if (followMes.Count <= 0)
                {
                    return Response<bool>.Failed($"User {user.FirstName} {user.LastName} Does not have any Follow Me Destinations. Follow Me Disabled");
                }

                user.FollowMeEnabled = !user.FollowMeEnabled;
                _context.Entry(user).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                return Response<bool>.Success(user.FollowMeEnabled, $"Follow Me Toggled for User {user.FirstName} {user.LastName}");
            }
            catch (Exception e)
            {
                const string error = "Failed to Toggle Follow Me!";
                _logger.Error(e, error);
                return Response<bool>.Failed(error);
            }
        }

        public async Task<Response> ToggleDnd(IPAddress pbxIp, Guid UserKey)
        {
            try
            {
                using var pc = new PBXControlWCFClient(PBXControlWCFClient.EndpointConfiguration.NetTcpBinding_IPBXControlWCF,
                    new EndpointAddress(new Uri($"net.tcp://{pbxIp}:8523/PBXControl")));
                var ret = await pc.ToggleDndAsync(UserKey);
                return Response.Success(ret);
            }
            catch (Exception e)
            {
                const string error = "Failed to Toggle Dnd!";
                _logger.Error(e, error);
                return Response<bool>.Failed(error);
            }
        }

        public async Task<Response<Guid>> ApiDialPhone(IPAddress pbxIp, AutoAnswerDial autoAnswerDial)
        {
            try
            {
                using var pc = new PBXControlWCFClient(PBXControlWCFClient.EndpointConfiguration.NetTcpBinding_IPBXControlWCF,
                    new EndpointAddress(new Uri($"net.tcp://{pbxIp}:8523/PBXControl")));
                var ret = await pc.ApiDialPhoneAsync(autoAnswerDial.UserKey, autoAnswerDial.DialString, autoAnswerDial.SessionVariables);
                return ret == Guid.Empty
                    ? Response<Guid>.Failed("Dial Not Initiated User May be Offline")
                    : Response<Guid>.Success(ret, "Dial Initiated Successfully");
            }
            catch (Exception e)
            {
                const string error = "Failed to Initiate Dial!";
                _logger.Error(e, error);
                return Response<Guid>.Failed(error);
            }
        }

        public async Task<Response<bool>> ApiEndCall(IPAddress pbxIp, Guid channelKey)
        {
            try
            {
                return await new PBXControlWCFClient(PBXControlWCFClient.EndpointConfiguration.NetTcpBinding_IPBXControlWCF,
                       new EndpointAddress(new Uri($"net.tcp://{pbxIp}:8523/PBXControl")))
                    .ApiEndCallAsync(channelKey)
                    ? Response<bool>.Success(true, "Channel Close Called")
                    : Response<bool>.Failed("Channel Close Not Called");
            }
            catch (Exception e)
            {
                const string error = "Failed to Close Channel!";
                _logger.Error(e, error);
                return Response<bool>.Failed(error);
            }
        }

        public async Task<Response<bool>> PauseChannelMonitor(IPAddress pbxIp, Guid channelKey)
        {
            try
            {
                return await new PBXControlWCFClient(PBXControlWCFClient.EndpointConfiguration.NetTcpBinding_IPBXControlWCF,
                       new EndpointAddress(new Uri($"net.tcp://{pbxIp}:8523/PBXControl")))
                    .PauseChannelMonitorAsync(channelKey)
                    ? Response<bool>.Success(true, "Channel Monitor Paused")
                    : Response<bool>.Failed("Channel Monitor Not Paused");
            }
            catch (Exception e)
            {
                const string error = "Failed to Pause Channel Monitor!";
                _logger.Error(e, error);
                return Response<bool>.Failed(error);
            }
        }

        public async Task<Response<bool>> ResumeChannelMonitor(IPAddress pbxip, Guid channelKey)
        {
            try
            {
                return await new PBXControlWCFClient(PBXControlWCFClient.EndpointConfiguration.NetTcpBinding_IPBXControlWCF,
                     new EndpointAddress(new Uri($"net.tcp://{pbxip}:8523/PBXControl")))
                    .ResumeChannelMonitorAsync(channelKey)
                    ? Response<bool>.Success(true, "Channel Monitor Resumed")
                    : Response<bool>.Failed("Channel Monitor Not Resumed");
            }
            catch (Exception e)
            {
                const string error = "Failed to Resume Channel Monitor!";
                _logger.Error(e, error);
                return Response<bool>.Failed(error);
            }
        }

        public async Task<Response<bool>> ManualEndWrap(IPAddress pbxIp, Guid userKey, string reason = "Default")
        {
            try
            {
                return await new PBXControlWCFClient(PBXControlWCFClient.EndpointConfiguration.NetTcpBinding_IPBXControlWCF,
                    new EndpointAddress(new Uri($"net.tcp://{pbxIp}:8523/PBXControl")))
                    .ManualEndWrapAsync(userKey, reason)
                    ? Response<bool>.Success(true, "Wrap Ended")
                    : Response<bool>.Failed("Wrap Not Ended");
            }
            catch (Exception e)
            {
                const string error = "Failed to End Wrap!";
                _logger.Error(e, error);
                return Response<bool>.Failed(error);
            }

        }

        public async Task<Response<List<DirectoryUser>>> GetDirectory(Guid UserKey)
        {
            try
            {
                var user = await _context.PhoneUsers
                       .Where(x => x.UserKey == UserKey)
                       .FirstOrDefaultAsync();

                if (user == null) return Response<List<DirectoryUser>>.Failed("User Not Found");

                var directoryUsers = await (from a in _context.Set<PhoneUser>()
                                            .Where(x => x.UserKey != UserKey
                                            && x.ClientId == user.ClientId
                                            && x.Archive == false)
                                            join b in _context.Set<UserState>()
                                                on a.UserId equals b.UserId
                                            select new DirectoryUser
                                            {
                                                FirstName = a.FirstName,
                                                LastName = a.LastName,
                                                Extension = a.Extension,
                                                State = (State)b.UserState1
                                            })
                                            .ToListAsync();

                return directoryUsers.Count == 0
                    ? Response<List<DirectoryUser>>.Success(directoryUsers, "No Users Found")
                    : Response<List<DirectoryUser>>.Success(directoryUsers, $"{directoryUsers.Count} Users Found");
            }
            catch (Exception e)
            {
                const string error = "Failed to Get Directory!";
                _logger.Error(e, error);
                return Response<List<DirectoryUser>>.Failed(error);
            }
        }

        public async Task<Response<DirectoryUser>> GetUserState(Guid UserKey, int Extension)
        {
            try
            {

                var pu = await _context.PhoneUsers
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.UserKey == UserKey && x.Archive == false);

                if (pu == null)
                {
                    return Response<DirectoryUser>.Failed($"User with UserKey {UserKey} Not Found");
                }

                if (pu.Extension != Extension)
                {
                    var tui = await (from a in _context.Set<PhoneUser>()
                                .Where(x => x.Extension == pu.Extension
                                            && x.ClientId == Extension
                                            && x.Archive == false)
                                     join b in _context.Set<UserState>()
                                         on a.UserId equals b.UserId
                                     select new DirectoryUser
                                     {
                                         FirstName = a.FirstName,
                                         LastName = a.LastName,
                                         Extension = a.Extension,
                                         State = (State)b.UserState1
                                     })
                        .FirstOrDefaultAsync();

                    return tui == null
                        ? Response<DirectoryUser>.Failed($"User with Extension {Extension} Not Found")
                        : Response<DirectoryUser>.Success(tui, $"User {tui.FirstName} {tui.LastName} state retrieved successfully");
                }

                var user = new DirectoryUser
                {
                    FirstName = pu.FirstName,
                    LastName = pu.LastName,
                    Extension = pu.Extension,
                    State = (State)await _context.UserStates
                        .AsNoTracking()
                        .Where(x => x.UserId == pu.UserId)
                        .Select(x => x.UserState1)
                        .FirstOrDefaultAsync()
                };

                return Response<DirectoryUser>.Success(user, $"User {pu.FirstName} {pu.LastName} state retrieved successfully");
            }
            catch (Exception e)
            {
                const string error = "Failed to Get User State!";
                _logger.Error(e, error);
                return Response<DirectoryUser>.Failed(error);
            }
        }

        public async Task<Response> ResetVoiceMailPin(int userId, int value)
        {
            try
            {
                var user = await _context.PhoneUsers
                        .AsNoTracking()
                        .FirstOrDefaultAsync(x => x.UserId == userId);
                if (user == null) return Response<bool>.Failed("User Not Found");

                var newPin = value.ToString().Length is >= 4 and <= 6 ? value.ToString() : user.Extension.ToString();

                var clientKey = await _context.Clients
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.ClientId == user.ClientId);

                if (clientKey == null) return Response.Failed("Client Info Not Found");

                var vmVar = await _context.UserVariables
                    .FirstOrDefaultAsync(x => x.UserId == userId && x.VariableName == "voicemailpin");
                if (vmVar == null)
                {
                    var userPin = new UserVariable
                    {
                        UserId = user.UserId,
                        VariableName = "voicemailpin",
                        VariableValue = UtilityHelper.EncryptData(newPin, clientKey.LicenseKey.ToString())
                    };
                    _context.UserVariables.Add(userPin);
                }
                else
                {
                    vmVar.VariableValue = UtilityHelper.EncryptData(newPin, clientKey.LicenseKey.ToString());
                    vmVar.EntryDate = DateTime.UtcNow;
                    _context.Entry(user).State = EntityState.Modified;
                }

                await _context.SaveChangesAsync();
                return Response.Success("VoiceMail Pin Reset");
            }
            catch (Exception e)
            {
                const string error = "Failed to Reset VoiceMail Pin!";
                _logger.Error(e, error);
                return Response.Failed(error);
            }
        }
    }
}
