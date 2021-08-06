using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using PbxHubApi.Services;
using PbxHubApi.Wrappers;
using PbxHubApi.Common.DtoModels;

namespace PbxHubApi.Controllers
{
    /// <summary>
    /// Queue member has its own controller because there a few configurable options for each memeber per queue
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class QueueMembersController : ControllerBase
    {
        private readonly IQueueMemberService _qms;

        /// <summary>
        /// Queue member has its own controller because there a few configurable options for each memeber per queue
        /// </summary>
        public QueueMembersController(IQueueMemberService qms)
        {
            _qms = qms;
        }

        /// <summary>
        /// Adds a new queue memeber to a queue
        /// </summary>
        /// <param name="queueMemberdto"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult<QueueMemberDto>> Create(QueueMemberDto queueMemberdto)
        {
            var queueMember = await _qms.CreateQueueMember(queueMemberdto);

            if (queueMember != null)
            {
                return BadRequest();
            }

            return Ok(new Response<QueueMemberDto>(queueMember, "New QueueMember was Created Successfully."));
        }

        /// <summary>
        /// Returns a specific queue members information
        /// </summary>
        /// <param name="memberId"></param>
        /// <returns></returns>
        [HttpGet("{memberId}")]
        public async Task<ActionResult<QueueMemberDto>> Get(int memberId)
        {
            if (!await _qms.IsExistQueueMember(memberId))
            {
                return NotFound();
            }

            var pbxQueueMember = await _qms.GetById(memberId);
            
            if (pbxQueueMember == null)
            {
                return NotFound();
            }

            return Ok(new Response<QueueMemberDto>(pbxQueueMember));
        }

        /// <summary>
        /// Edits a specific queue members information
        /// </summary>
        /// <param name="memberId"></param>
        /// <param name="pbxqueueMemberdto"></param>
        /// <returns></returns>
        [HttpPut("{memberId}")]
        public async Task<ActionResult<QueueMemberDto>> Update(int memberId, QueueMemberDto pbxqueueMemberdto)
        {
            if (memberId != pbxqueueMemberdto.QueueMemberId)
            {
                return BadRequest();
            }

            if (!await _qms.IsExistQueueMember(memberId))
            {
                return NotFound();
            }

            var pbxQueueMember = await _qms.UpdateQueueMember(memberId, pbxqueueMemberdto);

            return Ok(new Response<QueueMemberDto>(pbxQueueMember, "QueueMember was Updated Successfully."));
        }

        /// <summary>
        /// Removes a member from a queue
        /// </summary>
        /// <param name="memberId"></param>
        /// <returns></returns>
        [HttpDelete("{memberId}")]
        public async Task<IActionResult> Delete(int memberId)
        {
            if (!await _qms.IsExistQueueMember(memberId))
            {
                return NotFound();
            }

            return await _qms.DeleteQueueMember(memberId) ? NoContent() : BadRequest();
        }
    }
}
