using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using PbxHubApi.Wrapped;
using PbxHubApi.Common.DtoModels;
using PbxHubApi.Models.Contexts;

namespace PbxHubApi.Controllers
{
    /// <summary>
    /// Queue member has its own controller because there a few configurable options for each memeber per queue
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class QueueMembersController : ControllerBase
    {
        private readonly CdynePBXContext _context;

        /// <summary>
        /// Queue member has its own controller because there a few configurable options for each memeber per queue
        /// </summary>
        public QueueMembersController(CdynePBXContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Adds a new queue memeber to a queue
        /// </summary>
        /// <param name="queueMemberdto"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult<QueueMemberDto>> Create(QueueMemberDto queueMemberdto)
        {
            var pbxqueueMember = QueueMemberDto.FromDto(queueMemberdto);

            _context.PbxqueueMembers.Add(pbxqueueMember);
            await _context.SaveChangesAsync();

            var newMember = await _context.PbxqueueMembers.FindAsync(pbxqueueMember.PbxqueueMemberId);

            return Ok(new Response<QueueMemberDto>(QueueMemberDto.ToDto(newMember), "New QueueMember was Created Successfully."));
        }

        /// <summary>
        /// Returns a specific queue members information
        /// </summary>
        /// <param name="memberId"></param>
        /// <returns></returns>
        [HttpGet("{memberId}")]
        public async Task<ActionResult<QueueMemberDto>> Get(int memberId)
        {
            var pbxqueuemember = await _context.PbxqueueMembers.FindAsync(memberId);

            if (pbxqueuemember == null)
            {
                return NotFound();
            }

            return Ok(new Response<QueueMemberDto>(QueueMemberDto.ToDto(pbxqueuemember)));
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

            var actualmemeber = await _context.PbxqueueMembers.FindAsync(memberId);
            QueueMemberDto.Update(pbxqueueMemberdto, ref actualmemeber);
            _context.Entry(actualmemeber).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
            }

            var pbxqueuemember = await _context.PbxqueueMembers.FindAsync(memberId);

            return Ok(new Response<QueueMemberDto>(QueueMemberDto.ToDto(pbxqueuemember), "QueueMember was Updated Successfully."));
        }

        /// <summary>
        /// Removes a member from a queue
        /// </summary>
        /// <param name="memberId"></param>
        /// <returns></returns>
        [HttpDelete("{memberId}")]
        public async Task<IActionResult> Delete(int memberId)
        {
            var pbxqueueMember = await _context.PbxqueueMembers.FindAsync(memberId);
            if (pbxqueueMember == null)
            {
                return NotFound();
            }

            _context.PbxqueueMembers.Remove(pbxqueueMember);

            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
