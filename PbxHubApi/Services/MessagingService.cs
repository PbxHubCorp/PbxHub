using Microsoft.EntityFrameworkCore;
using PbxHub.Shared.Wrappers;
using PbxHubApi.Common.MessagingModels;
using PbxHubApi.Common.UserModels;
using PbxHubApi.Database.Contexts.SqlServer;
using PbxHubApi.Database.PbxModels;
using PbxHubApi.Filters;
using PbxHubApi.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Serilog;

namespace PbxHubApi.Services
{
    public interface IMessagingService
    {
        Task<Response<List<ConversationDto>>> GetActiveConversations(Guid userKey);
        Task<PagedResponse<List<SipMessage>>> GetMessages(int conversationId, PaginationFilter paginationFilter, string route, IUriService _uris);
        Task<Response<List<ConversationDto>>> ShowOrHideConversation(ConversationDto conversation);
    }

    public class MessagingService : IMessagingService
    {
        private readonly SCdynePBXContext _context;
        private readonly ILogger _logger;

        public MessagingService(SCdynePBXContext context, ILogger logger)
        {
            _context = context;
            _logger = logger.ForContext<MessagingService>();
        }

        public async Task<Response<List<ConversationDto>>> GetActiveConversations(Guid userKey)
        {
            try
            {
                var ret = new Response<List<ConversationDto>>()
                {
                    Data = new List<ConversationDto>()
                };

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
                                            select new
                                            {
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
            catch (Exception e)
            {
                const string error = "Failed to Get Active Conversations";
                _logger.Error(e, error);
                return new Response<List<ConversationDto>>(){Succeeded = false, Error = error};
            }
        }

        public async Task<Response<List<ConversationDto>>> ShowOrHideConversation(ConversationDto convo)
        {
            try
            {
                var ret = new Response<List<ConversationDto>>()
                {
                    Data = new List<ConversationDto>()
                };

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
            catch (Exception e)
            {

                const string error = "Failed To Update Conversation";
                _logger.Error(e, error);
                return new Response<List<ConversationDto>>() { Succeeded = false, Error = error };
            }
        }

        public async Task<PagedResponse<List<SipMessage>>> GetMessages(int conversationId, PaginationFilter pageFilter, string route, IUriService uris)
        {
            try
            {
                var validPageFilter = new PaginationFilter(pageFilter.PageNumber, pageFilter.PageSize);

                var data = new List<SipMessage>();

                var conversation = await _context.Conversations.Where(x => x.ConversationId == conversationId)
                    .FirstOrDefaultAsync();

                if (conversation == null)
                {
                    return new PagedResponse<List<SipMessage>>(data, 0, 0)
                    {
                        Succeeded = false,
                        Error = "Conversation Not Found"
                    };
                }

                var fromUser = await _context.PhoneUsers
                    .AsNoTracking()
                    .Where(x => x.UserId == conversation.FromUserId
                                && !x.Archive)
                    .FirstOrDefaultAsync();

                if (fromUser == null)
                {
                    return new PagedResponse<List<SipMessage>>(data, 0, 0)
                    {
                        Succeeded = false,
                        Error = "From User Not Found. User May be Archived"
                    };
                }

                var key = await _context.Clients
                    .Where(x => x.ClientId == fromUser.ClientId)
                    .Select(x => x.LicenseKey)
                    .FirstOrDefaultAsync();

                if (string.IsNullOrEmpty(conversation.ToNumber))
                {
                    var toUser = await _context.PhoneUsers
                        .AsNoTracking()
                        .Where(x => x.UserId == conversation.ToUserId)
                        .FirstOrDefaultAsync();

                    data = await (from a in _context.Messages1
                            .Where(x => x.FromUserId == fromUser.UserId && x.ToUserId == toUser.UserId
                                        || x.ToUserId == fromUser.UserId && x.FromUserId == toUser.UserId)
                            .Skip((validPageFilter.PageNumber - 1) * validPageFilter.PageSize)
                            .Take(validPageFilter.PageSize)
                                  select new SipMessage
                                  {
                                      MessageId = a.MessageId,
                                      Body = UtilityHelper.DecryptData(a.Body, key.ToString()),
                                      EntryDate = a.EntryDate,
                                      Sent = a.FromUserId == fromUser.UserId

                                  }).ToListAsync();
                }
                else
                {
                    data = await (from a in _context.Messages1
                            .Where(x => x.FromUserId == fromUser.UserId && x.ToNumber == conversation.ToNumber
                                        || x.FromNumber == conversation.ToNumber && x.ToUserId == fromUser.UserId)
                            .Skip((validPageFilter.PageNumber - 1) * validPageFilter.PageSize)
                            .Take(validPageFilter.PageSize)
                                  select new SipMessage
                                  {
                                      MessageId = a.MessageId,
                                      Body = UtilityHelper.DecryptData(a.Body, key.ToString()),
                                      EntryDate = a.EntryDate,
                                      Sent = a.FromUserId == fromUser.UserId

                                  }).ToListAsync();
                }

                var ret = PaginationHelper.CreatePagedReponse<SipMessage>(data, validPageFilter, data.Count, uris, route);
                ret.Succeeded = true;
                ret.Message = $"Sent Messages: {data.Count(x => x.Sent)} Received Messages: {data.Count(x => !x.Sent)}";

                return ret;
            }
            catch (Exception e)
            {
                const string error = "Failed to Get Messages";
                _logger.Error(e, error);
                return new PagedResponse<List<SipMessage>>(new List<SipMessage>(), 0, 0)
                {
                    Succeeded = false,
                    Error = error
                };
            }
        }
    }
}
