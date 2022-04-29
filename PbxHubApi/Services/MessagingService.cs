using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using PbxHub.Shared.Wrappers;
using PbxHubApi.Common.CallFlowModels;
using PbxHubApi.Common.MessagingModels;
using PbxHubApi.Common.UserModels;
using PbxHubApi.Database.Contexts.SqlServer;
using PbxHubApi.Database.PbxModels;

namespace PbxHubApi.Services
{
    public interface IMessagingService
    {
        Task<Response<List<ConversationDto>>> GetActiveConversations(Guid userKey);
        Task<Response<List<ConversationDto>>> ShowOrHideConversation(ConversationDto conversation);
    }

    public class MessagingService : IMessagingService
    {
        private readonly SCdynePBXContext _context;

        public MessagingService(SCdynePBXContext context)
        {
            _context = context;
        }

        public async Task<Response<List<ConversationDto>>> GetActiveConversations(Guid userKey)
        {
            var ret = new Response<List<ConversationDto>>();

            var user = await _context.PhoneUsers
                .Where(x => x.UserKey == userKey)
                .FirstOrDefaultAsync();
            
            if (user == null)
            {
                ret.Succeeded = false;
                ret.Error = "User not Found";
                return ret;
            }

            var directoryUsers = await (from a in _context.Set<PhoneUser>()
                        .Where(x => x.UserKey != userKey
                                    && x.ClientId == user.ClientId
                                    && x.Archive == false)
                                        join b in _context.Set<UserState>()
                                            on a.UserId equals b.UserId
                                        join c in _context.Set<Conversation>()
                                                .Where(x => x.Active == true)
                                        on a.UserId equals c.FromUserId
                                        select new {
                                            a.UserId,
                                            a.FirstName,
                                            a.LastName,
                                            a.Extension,
                                            State = (State)b.UserState1,
                                            Id = c.ConversationId
                                        }).ToListAsync();

            var otherConversations =
                await _context.Conversations
                    .Where(x => x.FromUserId == x.FromUserId
                                && x.Active == true
                                && x.ToUserId == null)
                    .ToListAsync();

            if (directoryUsers.Count == 0 && otherConversations.Count == 0)
            {
                ret.Succeeded = true;
                ret.Message = $"No Active Conversations found for {user.FirstName} {user.LastName}";
                return ret;
            }

            if (directoryUsers.Count > 0)
            {
                ret.Data.AddRange(from x in directoryUsers
                                  let convo = new ConversationDto
                                  {
                                      Id = x.Id,
                                      OwnerUserKey = user.UserKey,
                                      ToUser = new DirectoryUser
                                      {
                                          UserId = x.UserId,
                                          FirstName = x.FirstName,
                                          LastName = x.LastName,
                                          Extension = x.Extension,
                                          State = x.State
                                      },
                                      Active = true,
                                  }
                                  select convo);
            }

            if (otherConversations.Count > 0)
            {
                ret.Data.AddRange(from x in otherConversations
                                  let convo = new ConversationDto
                                  {
                                      Id = x.ConversationId,
                                      OwnerUserKey = user.UserKey,
                                      ToPhoneNumber = x.ToNumber,
                                      Active = true,
                                  }
                                  select convo);
            }

            ret.Succeeded = true;
            ret.Message = $"{directoryUsers.Count + otherConversations.Count} active conversations found for {user.FirstName} {user.LastName}";

            return ret;
        }

        public async Task<Response<List<ConversationDto>>> ShowOrHideConversation(ConversationDto convo)
        {
            var ret = new Response<List<ConversationDto>>();

            var fromUser = await _context.PhoneUsers
                .AsNoTracking()
                .Where(x => x.UserKey == convo.OwnerUserKey)
                .FirstOrDefaultAsync();


            if (fromUser == null)
            {
                ret.Succeeded = false;
                ret.Error = "User not Found";
                return ret;
            }

            PhoneUser toUser;

            if (convo.ToUser != null)
            {
                toUser = await _context.PhoneUsers
                    .AsNoTracking()
                    .Where(x => x.UserId == convo.ToUser.UserId)
                    .FirstOrDefaultAsync();
            }
            else
            {
                toUser = null;
            }
            
            
            Conversation conversation;

            if (toUser == null)
            {
                conversation = await _context.Conversations
                    .Where(x => x.FromUserId == fromUser.UserId && x.ToNumber == convo.ToPhoneNumber)
                    .FirstOrDefaultAsync();
            }
            else
            {
                conversation = await _context.Conversations
                    .Where(x => x.FromUserId == fromUser.UserId && x.ToUserId == toUser.UserId)
                    .FirstOrDefaultAsync();
            }

            if (conversation == null)
            {
                ret = await GetActiveConversations(convo.OwnerUserKey);
                ret.Succeeded = false;
                ret.Error = "Conversation not found";
            }
            else
            {
                conversation.Active = convo.Active;
                _context.Entry(conversation).State = EntityState.Modified;
                await _context.SaveChangesAsync();
            }

            return await GetActiveConversations(convo.OwnerUserKey);
        }

        public async Task<Response<List<SipMessage>>> GetMessages(ConversationDto convo)
        {
            var ret = new Response<List<SipMessage>>();
            
            return ret;
        }
    }
}
