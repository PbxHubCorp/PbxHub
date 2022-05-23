using Microsoft.AspNetCore.Mvc;
using PbxHubApi.Common.MessagingModels;
using PbxHubApi.Filters;
using PbxHubApi.Services;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;

namespace PbxHubApi.Controllers
{
    /// <summary>
    /// Allows the user send/retrieve messages and conversations
    /// </summary>
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class MessagingController : Controller
    {
        private readonly IMessagingService _ms;
        private readonly IClientService _cs;
        private readonly IUriService _uris;

        public MessagingController(
            IMessagingService ms, IClientService cs, IUriService uris)
        {
            _ms = ms;
            _cs = cs;
            _uris = uris;
        }

        /// <summary>
        /// Get Active Conversations for the user key specified
        /// </summary>
        /// <param name="userKey"></param>
        /// <returns></returns>
        [HttpGet("GetActiveConversations/{userKey}")]
        public async Task<ActionResult<List<ConversationDto>>> GetActiveConversations([FromRoute] Guid userKey)
            => Ok(await _ms.GetActiveConversations(userKey));

        /// <summary>
        /// Should be used to mark a Conversation as Active or inactive.
        /// </summary>
        /// <param name="conversation">
        /// OwnerUserKey is the user key of the user to hide the conversation for.
        /// ToUser should be the Directory Entry for the user the conversation with null if using ToPhoneNumber
        /// ToPhoneNumber should only be used if the conversation is not with another user
        /// Active refers to whether or not you want to hide or show the conversation.
        /// Active = false means the conversation will be hidden</param>
        /// <returns> If a user is found for the userKey, and has some active conversations, the
        /// conversation will be marked as hidden and a new list of the current active conversations
        /// will be returned. OtherWise returns an OK Response with error message</returns>
        [HttpPost("ShowOrHideConversation")]
        public async Task<ActionResult<List<ConversationDto>>> ShowOrHideConversation(ConversationDto conversation)
            => Ok(await _ms.ShowOrHideConversation(conversation));

        /// <summary>
        /// Gets All Messages for a conversation
        /// </summary>
        /// <param name="conversationId"></param>
        /// <param name="pageFilter"></param>
        /// <returns></returns>
        [HttpGet("GetMessages/{conversationId}")]
        public async Task<ActionResult<List<SipMessage>>> GetMessages([FromRoute] int conversationId,
            [FromQuery] PaginationFilter pageFilter)
        {
            var route = Request.Path.Value;
            return Ok(await _ms.GetMessages(conversationId, pageFilter, route, _uris));
        }

    }
}
