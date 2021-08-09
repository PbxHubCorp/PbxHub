using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PbxHubApi.Models.Contexts;
using PbxHubApi.Models.PbxModels;
using PbxHubApi.Common.DtoModels;
using PbxHubApi.Common.UserModels;
using PbxHubApi.Common.NumberRouteModels;

namespace PbxHubApi.Services
{
    public interface IUserService
    {
        Task<UserDto> GetPhoneUser(int userid);
        Task<List<UserDto>> GetPhoneUsersByClientId(int clientid, int pageNumber, int pageSize);
        Task<int> GetPhoneUsersCount(int clientId);
        Task<List<UserDto>> GetVoicemailUsers(int clientid);
        Task<UserDto> PostPhoneUser(int clientid, UserDto phoneUserdto);
        Task<(bool error, string msg)> PutPhoneUser(int userid, UserDto phoneUserdto);
        Task<bool> ArchivePhoneUser(int userid);
        LicenseType Get(int id);
        Task<WebPhoneInfo> GetWebPhoneInfo(int userid);
        Task<List<LicenseType>> GetLicenseType();
        bool PhoneUserExists(int id);
        Task<bool> CreateWebServiceLogins(int clientid);
    }

    public class UserService : IUserService
    {
        private readonly CdynePBXContext _context;
        public UserService(CdynePBXContext context)
        {
            _context = context;
        }

        public async Task<UserDto> GetPhoneUser(int userid)
        {
            var phoneUser = await _context.PhoneUsers.FindAsync(userid);
            var ret = UserDto.ToDto(phoneUser);
            var pi = await _context.LoginUsers
                .AsNoTracking()
                .Where(x => x.UserId == userid)
                .Select(x => new { x.Email, x.Locked })
                .FirstOrDefaultAsync();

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

            ret.DidList = await _context.NumberPools
                .AsNoTracking()
                .Where(x => x.UserId == phoneUser.UserId)
                .Select(x => DidDto.DidToDto(x))
                .ToListAsync();

            ret.FollowMes = await _context.FollowMes
                .AsNoTracking()
                .Where(x => x.UserId == phoneUser.UserId)
                .Select(x => FollowMeDto.ToDto(x))
                .ToListAsync();

            return ret;
        }

        public async Task<List<UserDto>> GetPhoneUsersByClientId(int clientid, int pageNumber, int pageSize)
        {
            var ret = new List<UserDto>();

            var phoneUsers = await _context.PhoneUsers
                .AsNoTracking()
                .Where(x => x.ClientId == clientid && !x.Archive)
                .Select(x => x.UserId)
                .ToListAsync();

            if (pageSize > 0)
            {
                phoneUsers = phoneUsers
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();
            }

            foreach (var id in phoneUsers)
            {
                var retuser = await GetPhoneUser(id);
                ret.Add(retuser);
            }
            return ret;
        }

        public async Task<int> GetPhoneUsersCount(int clientId)
        {
            return await _context.PhoneUsers
                .AsNoTracking()
                .Where(x => x.ClientId == clientId && !x.Archive)
                .CountAsync();
        }

        public async Task<List<UserDto>> GetVoicemailUsers(int clientid)
        {
            var ret = new List<UserDto>();

            var phoneUsers = await _context.PhoneUsers
                .AsNoTracking()
                .Where(x => x.ClientId == clientid && !x.Archive && x.VoicemailEnabled)
                .Select(x => x.UserId)
                .ToListAsync();

            foreach (var id in phoneUsers)
            {
                var retuser = await GetPhoneUser(id);
                ret.Add(retuser);
            }
            return ret;
        }

        public async Task<UserDto> PostPhoneUser(int clientid, UserDto phoneUserdto)
        {
            if (phoneUserdto.AuthLevel < 1 || phoneUserdto.AuthLevel > 4)
            {
                phoneUserdto.AuthLevel = 4;
            }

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

            if (!AuthService.IsValidEmail(phoneUserdto.PortalEmail))
            {
                startlocked = true;
                phoneUserdto.PortalEmail = Guid.NewGuid().ToString().Replace("-", "") + "@randomemail.tech";
            }

            if (phoneUserdto.Extension == 0)
            {
                var list = await _context.PhoneUsers
                    .AsNoTracking()
                    .Where(x => x.ClientId == clientid && !x.Archive)
                    .Select(x => x.Extension)
                    .OrderByDescending(x => x)
                    .ToListAsync();

                if (list != null)
                {
                    int min = list.Min(), max = list.Max();
                    var result = Enumerable.Range(min, max - min + 1).Except(list).FirstOrDefault();
                    phoneUserdto.Extension = result == 0 ? max++ : result; // TODO : Set Client default ext range so we can start from the beginning again
                }
                else
                {
                    throw new NotImplementedException(); //ADDLOG
                }
            }

            var phoneUser = UserDto.newuser(phoneUserdto);
            phoneUser.ClientId = clientid;
            phoneUser.CallerId = phoneUserdto.CallerId == 0 ? default : phoneUserdto.CallerId.ToString();
            if (phoneUserdto.CallerIdPool != null)
            {
                var cidpool = await _context.NumberPoolNames.FindAsync(phoneUserdto.CallerIdPool.PoolId);
                if (cidpool != null)
                {
                    var dp = await _context.DialPlans.FindAsync(cidpool.DialPlanId);
                    phoneUser.DefaultDialPlan = dp.DialPlanKey;
                }
            }
            _context.PhoneUsers.Add(phoneUser);
            await _context.SaveChangesAsync();

            //AUTH: Check if auth user has permission to update the auth level this high
            var loginuser = new LoginUser();
            loginuser.AuthLevel = phoneUserdto.AuthLevel;
            loginuser.ChangePasswordPrompt = true;
            loginuser.ClientId = clientid;
            loginuser.Email = phoneUserdto.PortalEmail.ToLower();
            loginuser.Locked = startlocked;
            var passhash = AuthService.GeneratePasswordHash("password", out byte[] passsalt);
            loginuser.Hash = passhash;
            loginuser.Salt = passsalt;
            loginuser.UserId = phoneUser.UserId;
            loginuser.BadAttempts = 0;
            _context.LoginUsers.Add(loginuser);
            await _context.SaveChangesAsync();

            return await GetPhoneUser(phoneUser.UserId);
        }

        public async Task<(bool error, string msg)> PutPhoneUser(int userid, UserDto phoneUserdto)
        {
            var utoupdate = await _context.PhoneUsers.FindAsync(userid);
            bool updateluser = false;
            var lusertoupdate = await _context.LoginUsers
                .Where(x => x.UserId == userid)
                .FirstOrDefaultAsync();
            // by referance because the entity obj is tracked
            if (UserDto.Merge(phoneUserdto, ref utoupdate))
            {
                if (phoneUserdto.Enabled == true && phoneUserdto.LicenseType.id == 0)
                {
                    phoneUserdto.Enabled = false;
                }
                if (lusertoupdate.Email != phoneUserdto.PortalEmail.ToLower())
                {
                    lusertoupdate.Email = phoneUserdto.PortalEmail;
                    updateluser = true;
                }
                if (lusertoupdate.AuthLevel != phoneUserdto.AuthLevel) //AUTH need to make sure the user submitting the changes has the authority to do this
                {
                    lusertoupdate.AuthLevel = phoneUserdto.AuthLevel;
                    updateluser = true;
                }
                if (lusertoupdate.Locked != phoneUserdto.PortalLocked)
                {
                    if (!phoneUserdto.PortalLocked)
                    {
                        lusertoupdate.BadAttempts = 0;
                    }
                    lusertoupdate.Locked = phoneUserdto.PortalLocked;
                    updateluser = true;
                }

                if (updateluser)
                {
                    _context.Entry(lusertoupdate).State = EntityState.Modified;
                }

                if (phoneUserdto.CallerIdPool != null)
                {
                    var cidpool = await _context.NumberPoolNames.FindAsync(phoneUserdto.CallerIdPool.PoolId);
                    if (cidpool != null)
                    {
                        var dp = await _context.DialPlans.FindAsync(cidpool.DialPlanId);
                        if (dp != null)
                        {
                            utoupdate.DefaultDialPlan = dp.DialPlanKey;
                        }
                    }
                }
                else
                {
                    utoupdate.DefaultDialPlan = Guid.Parse("8dfebfb1-322c-46aa-a952-687551c99cdc");
                }

                _context.Entry(utoupdate).State = EntityState.Modified;
            }
            else
            {
                return (true, "BadMerge");
            }

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                return (true, "Update Error");
                throw;
            }

            return (false, "");
        }

        public async Task<bool> ArchivePhoneUser(int userid)
        {
            try
            {
                var followmes = await _context.FollowMes
                    .Where(x => x.UserId == userid)
                    .ToListAsync();

                if (followmes?.Count > 0)
                {
                    _context.FollowMes.RemoveRange(followmes);
                    await _context.SaveChangesAsync();
                }

                var numberPools = await _context.NumberPools
                    .Where(x => x.UserId == userid)
                    .ToListAsync();

                if (numberPools?.Count > 0)
                {
                    _context.NumberPools.RemoveRange(numberPools);
                    await _context.SaveChangesAsync();
                }

                var queuemembers = await _context.PbxqueueMembers
                    .Where(x => x.UserId == userid)
                    .ToListAsync();

                if (queuemembers?.Count > 0)
                {
                    _context.PbxqueueMembers.RemoveRange(queuemembers);
                    await _context.SaveChangesAsync();
                }

                var uservariables = await _context.UserVariables
                    .Where(x => x.UserId == userid)
                    .ToListAsync();

                if (uservariables?.Count > 0)
                {
                    _context.UserVariables.RemoveRange(uservariables);
                    await _context.SaveChangesAsync();
                }

                var supervisors = await _context.PbxqueueSupervisors
                    .Where(x => x.UserId == userid)
                    .ToListAsync();

                if (supervisors?.Count > 0)
                {
                    _context.PbxqueueSupervisors.RemoveRange(supervisors);
                    await _context.SaveChangesAsync();
                }

                var phoneUser = await _context.PhoneUsers.FindAsync(userid);

                var luser = await _context.LoginUsers
                    .Where(x => x.UserId == userid)
                    .FirstOrDefaultAsync();

                luser.Archive = true;
                phoneUser.Archive = true;
                phoneUser.Enabled = false;
                phoneUser.SipPassword = "U&3rD!&@bL3D";
                phoneUser.AuthExpire = DateTime.Now;
                _context.Entry(phoneUser).State = EntityState.Modified;
                _context.Entry(luser).State = EntityState.Modified;
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                return false; //ADDLOG And maybe an alert this could break other things if only half works
            }

            return true;
        }

        public LicenseType Get(int id)
        {
            var ret = new LicenseType();
            var db = new CdynePBXContext();
            var lt = db.UserLicenseTypes
                .AsNoTracking()
                .Where(x => x.LicenseTypeId == id)
                .Select(x => LicenseType.ToLicenseType(x))
                .FirstOrDefault();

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

        public async Task<WebPhoneInfo> GetWebPhoneInfo(int userid)
        {
            var phoneUser = await _context.PhoneUsers.FindAsync(userid);
            var ret = new WebPhoneInfo()
            {
                SipUserName = phoneUser.UserKey,
                sippassword = phoneUser.SipPassword,
                SipServer = "orfpbx3.cdyne.com",
                PhoneApi = "https://orfpbx3.cdyne.net",
                AllowRegistration = phoneUser.Online ? false : true,
                RegisteredIp = phoneUser.PhoneIp == default ? "255.255.255.255" : UtilityService.InttoIP(phoneUser.PhoneIp).ToString(),
                FirstName = phoneUser.FirstName,
                LastName = phoneUser.LastName,
                Extension = phoneUser.Extension,
                UserId = phoneUser.UserId
            };

            return ret;
        }

        public async Task<List<LicenseType>> GetLicenseType()
        {
            return await _context.UserLicenseTypes
                .AsNoTracking()
                .Select(x => LicenseType.ToLicenseType(x))
                .ToListAsync();
        }

        //public bool LoginUserExists(string email)
        //{
        //    return _context.PhoneUsers.Any(e => e.UserId == id);
        //}

        public bool PhoneUserExists(int id)
        {
            return _context.PhoneUsers
                .Any(e => e.UserId == id && !e.Archive);
        }

        public async Task<bool> CreateWebServiceLogins(int clientid)
        {
            try
            {
                var userlist = await _context.PhoneUsers
                    .Where(x => x.ClientId == clientid && !x.Archive)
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

                        if (!AuthService.IsValidEmail(phoneUserdto.PortalEmail))
                        {
                            startlocked = true;
                            phoneUserdto.PortalEmail = Guid.NewGuid().ToString().Replace("-", "") + "@randomemail.tech";
                        }

                        //AUTH: Check if auth user has permission to update the auth level this high
                        var loginuser = new LoginUser();
                        loginuser.AuthLevel = 4;
                        loginuser.ChangePasswordPrompt = true;
                        loginuser.ClientId = clientid;
                        loginuser.Email = phoneUserdto.PortalEmail.ToLower();
                        loginuser.Locked = startlocked;
                        var passhash = AuthService.GeneratePasswordHash("password", out byte[] passsalt);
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

            return false;
        }
    }
}
