using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PbxHubApi.Common.Databases.Microsoft.Pbx.Data;
using PbxHubApi.Common.Dto;
using System.Threading.Tasks;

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

        // GET: api/QueueMember
        //[HttpGet]
        //public async Task<ActionResult<IEnumerable<PbxqueueMember>>> GetPbxqueueMembers()
        //{
        //    return await _context.PbxqueueMembers.ToListAsync();
        //}

        /// <summary>
        /// Returns a specific queue members information
        /// </summary>
        /// <param name="memberid"></param>
        /// <returns></returns>
        [HttpGet("{memberid}")]
        public async Task<ActionResult<QueueMemberDto>> GetMember(int memberid)
        {

            var pbxqueuemember = await _context.PbxqueueMembers.FindAsync(memberid);

            if (pbxqueuemember == null)
            {
                return NotFound();
            }

            return QueueMemberDto.ToDto(pbxqueuemember);
        }

        /// <summary>
        /// Edits a specific queue members information
        /// </summary>
        /// <param name="memberid"></param>
        /// <param name="pbxqueueMemberdto"></param>
        /// <returns></returns>
        [HttpPut("{memberid}")]
        public async Task<IActionResult> PutPbxqueueMember(int memberid, QueueMemberDto pbxqueueMemberdto)
        {
            if (memberid != pbxqueueMemberdto.QueueMemberId)
            {
                return BadRequest();
            }

            var actualmemeber = await _context.PbxqueueMembers.FindAsync(memberid);
            QueueMemberDto.Update(pbxqueueMemberdto, ref actualmemeber);
            _context.Entry(actualmemeber).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                //if (!PbxqueueMemberExists(memberid))
                //{
                //    return NotFound();
                //}
                //else
                //{
                //    throw;
                //}
            }

            return NoContent();
        }

        /// <summary>
        /// Adds a new queue memeber to a queue
        /// </summary>
        /// <param name="queueMemberdto"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult<QueueMemberDto>> PostPbxqueueMember(QueueMemberDto queueMemberdto)
        {
            var pbxqueueMember = QueueMemberDto.FromDto(queueMemberdto);


            _context.PbxqueueMembers.Add(pbxqueueMember);
            await _context.SaveChangesAsync();

            return CreatedAtAction(Url.Action("GetPbxqueueMember", "QueueMemberController"), new { id = pbxqueueMember.PbxqueueMemberId }, QueueMemberDto.ToDto(pbxqueueMember));
        }


        /// <summary>
        /// Removes a member from a queue
        /// </summary>
        /// <param name="memberid"></param>
        /// <returns></returns>
        [HttpDelete("{memberid}")]
        public async Task<IActionResult> DeletePbxqueueMember(int memberid)
        {
            var pbxqueueMember = await _context.PbxqueueMembers.FindAsync(memberid);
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
