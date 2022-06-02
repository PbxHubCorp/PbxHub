using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Threading.Tasks;
using PbxHub.Shared.Wrappers;
using PbxHubApi.Services;
using PbxHubApi.Common.QueueModels;

namespace PbxHubApi.Controllers
{
    /// <summary>
    /// Queue member has its own controller because there a few configurable options for each memeber per queue
    /// </summary>
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class QueueMembersController : ControllerBase
    {
        private readonly IQueueMemberService _qms;

        /// <summary>
        /// Queue member has its own controller because there a few configurable options for each memeber per queue
        /// </summary>
        public QueueMembersController(
            IQueueMemberService qms)
        {
            _qms = qms;
        }

        /// <summary>
        /// Adds a new queue memeber to a queue
        /// </summary>
        /// <param name="queueMemberdto"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult<QueueMemberDto>> Create(
            [FromBody] QueueMemberDto queueMemberdto)
        {
            var queueMember = await _qms.CreateQueueMember(queueMemberdto);
            return queueMember != null 
                ? Ok(new Response<QueueMemberDto>(queueMember, "New QueueMember was Created Successfully.")) 
                : BadRequest(PbxHub.Shared.Wrappers.Response.Failed("An error occurred on the server. Unable to create the QueueMember."));
        }

        /// <summary>
        /// Returns a specific queue members information
        /// </summary>
        /// <param name="memberId"></param>
        /// <returns></returns>
        [HttpGet("{memberId}")]
        public async Task<ActionResult<QueueMemberDto>> Get(
            [FromRoute] int memberId)
        {
            if (!await _qms.QueueMemberExistsById(memberId))
            {
                return NotFound(PbxHub.Shared.Wrappers.Response.Failed("Unable to find the QueueMember."));
            }

            var pbxQueueMember = await _qms.GetQueueMemberById(memberId);            
            return pbxQueueMember != null 
                ? Ok(new Response<QueueMemberDto>(pbxQueueMember)) 
                : BadRequest(PbxHub.Shared.Wrappers.Response.Failed("An error occurred on the server. Unable to get the QueueMember."));
        }

        /// <summary>
        /// Edits a specific queue members information
        /// </summary>
        /// <param name="memberId"></param>
        /// <param name="pbxqueueMemberdto"></param>
        /// <returns></returns>
        [HttpPut("{memberId}")]
        public async Task<ActionResult<QueueMemberDto>> Update(
            [FromRoute] int memberId, [FromBody] QueueMemberDto pbxqueueMemberdto)
        {
            if (memberId != pbxqueueMemberdto.QueueMemberId)
            {
                return BadRequest(PbxHub.Shared.Wrappers.Response.Failed("The Id of the QueueMember is not match."));
            }

            if (!await _qms.QueueMemberExistsById(memberId))
            {
                return NotFound(PbxHub.Shared.Wrappers.Response.Failed("Unable to find the QueueMember."));
            }

            var pbxQueueMember = await _qms.UpdateQueueMember(memberId, pbxqueueMemberdto);
            return pbxQueueMember != null 
                ? Ok(new Response<QueueMemberDto>(pbxQueueMember, "QueueMember was Updated Successfully.")) 
                : BadRequest(PbxHub.Shared.Wrappers.Response.Failed("An error occurred on the server. Unable to update the QueueMember."));
        }

        /// <summary>
        /// Removes a member from a queue
        /// </summary>
        /// <param name="memberId"></param>
        /// <returns></returns>
        [HttpDelete("{memberId}")]
        public async Task<IActionResult> Delete(
            [FromRoute] int memberId)
        {
            if (!await _qms.QueueMemberExistsById(memberId))
            {
                return NotFound(PbxHub.Shared.Wrappers.Response.Failed("Unable to find the QueueMember."));
            }

            return await _qms.DeleteQueueMember(memberId) 
                ? NoContent() 
                : BadRequest(PbxHub.Shared.Wrappers.Response.Failed("An error occurred on the server. Unable to delete the QueueMember."));
        }
    }
}
