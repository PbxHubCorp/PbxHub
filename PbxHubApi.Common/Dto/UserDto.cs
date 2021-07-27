using PbxHubApi.Common.Databases.Microsoft.Pbx.Models;
using PbxHubApi.Common.NumberRouteModels;
using PbxHubApi.Common.Services;
using System;
using System.Collections.Generic;

namespace PbxHubApi.Common.Dto
{
    public class UserDto
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string VoiceMailEmail { get; set; }
        //public string Email { get; set; }
        public int AuthLevel { get; set; }
        public int? Extension { get; set; }
        public List<DidDto> DidList { get; set; }
        public List<FollowMeDto> FollowMes { get; set; } //FIXTHIS: Add Checks to ensure that its an extension or "clean able" number otherwise dont apply
        public byte RingTime { get; set; }
        public Guid? SipUserName { get; set; }
        public string SipPassword { get; set; }
        public LicenseType LicenseType { get; set; }
        public bool VoiceMail { get; set; }
        public bool FollowMe { get; set; }
        public bool? DndAllowed { get; set; }
        public bool? Enabled { get; set; }
        public bool? RecordCalls { get; set; }
        public int? UserId { get; set; }
        public string PortalEmail { get; set; }
        public bool PortalLocked { get; set; }
        public long CallerId { get; set; }
        public CallerIdPool CallerIdPool { get; set; }
        // public int? ClientId { get; set; }

        public static UserDto ToDto(PhoneUser p) =>
           new UserDto
           {
               FirstName = p.FirstName,
               LastName = p.LastName,
               VoiceMailEmail = p.Email,
               //Email = p.Email,
               AuthLevel = p.AuthLevel,
               Extension = p.Extension,
               RingTime = p.RingTime,
               SipUserName = p.UserKey,
               SipPassword = p.SipPassword,
               LicenseType = UserService.Get(p.LicenseType),
               VoiceMail = p.VoicemailEnabled,
               FollowMe = p.FollowMeEnabled,
               DndAllowed = p.DndAllowed,
               Enabled = p.Enabled,
               RecordCalls = p.MonitorCalls,
               UserId = p.UserId,
               // ClientId = p.ClientId
           };


        public static bool Merge(UserDto p, ref PhoneUser u)
        {
            if (p.UserId != u.UserId)
            {
                return false;
            }

            u.FirstName = p.FirstName;
            u.LastName = p.LastName;
            u.Email = p.VoiceMailEmail;
            //u.Email = p.Email;
            u.AuthLevel = p.AuthLevel;
            u.Extension = (int)p.Extension;
            u.RingTime = p.RingTime;
            u.UserKey = (Guid)p.SipUserName;
            u.SipPassword = p.SipPassword;
            u.LicenseType = p.LicenseType.id;
            u.VoicemailEnabled = p.VoiceMail;
            u.FollowMeEnabled = p.FollowMe;
            u.DndAllowed = p.DndAllowed;
            u.Enabled = p.LicenseType.id == 0 ? false : p.Enabled;
            u.MonitorCalls = p.RecordCalls;
            u.CallerId = p.CallerId.ToString() == u.CallerId ? u.CallerId : p.CallerId.ToString();
            // u.ClientId = p.ClientId;

            return true;
        }

        public static PhoneUser FromDto(UserDto p) =>
            new PhoneUser
            {
                FirstName = p.FirstName,
                LastName = p.LastName,
                Email = p.VoiceMailEmail,
                //Email = p.Email,
                AuthLevel = p.AuthLevel,
                Extension = (int)p.Extension,
                RingTime = p.RingTime,
                UserKey = (Guid)p.SipUserName,
                SipPassword = p.SipPassword,
                LicenseType = p.LicenseType.id,
                VoicemailEnabled = p.VoiceMail,
                FollowMeEnabled = p.FollowMe,
                DndAllowed = p.DndAllowed,
                Enabled = p.Enabled,
                MonitorCalls = p.RecordCalls,
                UserId = (int)p.UserId,
                //  ClientId = p.ClientId
            };

        public static PhoneUser newuser(UserDto p) =>
             new PhoneUser
             {
                 FirstName = p.FirstName,
                 LastName = p.LastName,
                 Email = p.VoiceMailEmail,
                 //Email = p.Email,
                 AuthLevel = p.AuthLevel,
                 Extension = p.Extension ?? 0,
                 RingTime = p.RingTime,
                 UserKey = Guid.NewGuid(),
                 SipPassword = default,
                 LicenseType = p.LicenseType.id,
                 VoicemailEnabled = p.VoiceMail,
                 FollowMeEnabled = p.FollowMe,
                 DndAllowed = p.DndAllowed,
                 Enabled = p.LicenseType.id == 0 ? false : p.Enabled,
                 MonitorCalls = p.RecordCalls
                 //  ClientId = p.ClientId
             };
    }
}
