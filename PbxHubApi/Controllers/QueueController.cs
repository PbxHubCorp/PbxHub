using Microsoft.AspNetCore.Mvc;
using PbxHubApi.Common.Databases.Microsoft.Pbx.Data;
using PbxHubApi.Common.Databases.Microsoft.Pbx.Models;
using PbxHubApi.Common.Dto;
using PbxHubApi.Common.QueueModels;
using PbxHubApi.Common.Services;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PbxHubApi.Controllers
{
    /// <summary>
    /// Allows the user to adjust Queue settings as well as add/remove users and supervisors
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class QueueController : ControllerBase
    {
        private readonly CdynePBXContext _context;
        private readonly QueueService _qs;
        private readonly ClientService _cs;

        /// <summary>
        /// Allows the user to adjust Queue settings as well as add/remove users and supervisors
        /// </summary>
        public QueueController(CdynePBXContext context)
        {
            _context = context;
            _qs = new QueueService(_context);
            _cs = new ClientService(_context);
        }

        /// <summary>
        /// Returns the specified queues info
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("{id}")]
        public async Task<ActionResult<QueueDto>> GetPbxqueue(int id)
        {
            if (!_qs.PbxqueueExists(id))
            {
                return NotFound();
            }
            return await _qs.GetQueueDto(id);
        }

        /// <summary>
        /// Returns the eligable queue types
        /// </summary>
        /// <returns></returns>
        [HttpGet("GetQueueTypes")]
        public async Task<ActionResult<IEnumerable<QueueType>>> GetQueueTypes()
        {
            return await _qs.GetQueueTypes();
        }

        /// <summary>
        /// Edits a Queues information
        /// </summary>
        /// <param name="queueid"></param>
        /// <param name="pbxqueuedto"></param>
        /// <returns></returns>
        [HttpPut("{queueid}")]
        public async Task<IActionResult> PutPbxqueue(int queueid, QueueDto pbxqueuedto)
        {
            if (!_qs.PbxqueueExists(queueid))
            {
                return NotFound();
            }

            return await _qs.EditPbxqueue(queueid, pbxqueuedto) ? NoContent() : BadRequest();
        }

        /// <summary>
        /// Creates a new queue
        /// </summary>
        /// <param name="clientid"></param>
        /// <param name="pbxqueuedto"></param>
        /// <returns></returns>
        [HttpPost("AddNewQueue/{clientid}")]
        public async Task<ActionResult<QueueDto>> PostPbxqueue(int clientid, QueueDto pbxqueuedto)
        {
            if (!_cs.ClientExists(clientid)) //AUTH User should have permission for this client
            {
                return NotFound();
            }

            return await _qs.PostPbxqueue(clientid, pbxqueuedto);
        }

        /// <summary>
        /// Removes a queue from the system
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePbxqueue(int id)
        {
            if (!_qs.PbxqueueExists(id))
            {
                return NotFound();
            }

            return await _qs.DeletePbxqueue(id) ? NoContent() : BadRequest();
        }

        /// <summary>
        /// Returns a list of members for the specified queue.
        /// </summary>
        /// <param name="queueid"></param>
        /// <returns></returns>
        [HttpGet("GetMembers/{queueid}")]
        public async Task<ActionResult<IEnumerable<QueueMemberDto>>> GetMembers(int queueid)
        {
            if (!_qs.PbxqueueExists(queueid))
            {
                return NotFound();
            }

            return await _qs.GetMembers(queueid);
        }

        /// <summary>
        /// Returns a list of users that are eligible to be added to the requested queue as members.
        /// </summary>
        /// <param name="queueid"></param>
        [HttpGet("GetEligibleMembers/{queueid}")]
        public async Task<ActionResult<IEnumerable<UserDto>>> GetEligibleMembers(int queueid)
        {
            if (!_qs.PbxqueueExists(queueid))
            {
                return NotFound();
            }

            return await _qs.GetEligibleMembers(queueid);
        }

        /// <summary>
        /// Can be used to add one or many members to the queue.
        /// </summary>
        /// <param name="queueid"></param>
        /// <returns>All members from the specified queue</returns>
        [HttpPost("AddEligibleMembers/{queueid}")]
        public async Task<ActionResult<IEnumerable<QueueMemberDto>>> AddMembers(int queueid, List<UserDto> Users)
        {
            if (!_qs.PbxqueueExists(queueid))
            {
                return NotFound();
            }

            return await _qs.AddMembers(queueid, Users);
        }

        /// <summary>
        /// Removes a member from a queue
        /// </summary>
        /// <param name="memberid"></param>
        /// <returns></returns>
        [HttpDelete("DeleteMember/{memberid}")]
        public async Task<IActionResult> DeleteMember(int memberid)
        {
            if (!_qs.PbxqueueMemberExists(memberid))
            {
                return NotFound();
            }

            return await _qs.DeleteMember(memberid) ? NoContent() : BadRequest();
        }

        /// <summary>
        /// Returns a list of supoervisors for the specified queue
        /// </summary>
        /// <param name="queueid"></param>
        /// <returns></returns>
        [HttpGet("GetSupervisors/{queueid}")]
        public async Task<ActionResult<IEnumerable<QueueSupervisor>>> GetSupervisors(int queueid)
        {
            if (!_qs.PbxqueueExists(queueid))
            {
                return NotFound();
            }

            return await _qs.GetSupervisors(queueid);
        }

        /// <summary>
        /// Returns a list of users that are eligible to be added to the requested queue as Supervisors.
        /// </summary>
        /// <param name="queueid"></param>
        [HttpGet("GetEligibleSupervisors/{queueid}")]
        public async Task<ActionResult<IEnumerable<UserDto>>> GetEligibleSupervisors(int queueid)
        {
            if (!_qs.PbxqueueExists(queueid))
            {
                return NotFound();
            }

            return await _qs.GetEligibleSupervisors(queueid);
        }

        /// <summary>
        /// Can be used to add one or many supervisors to the queue.
        /// </summary>
        /// <param name="queueid"></param>
        /// <param name="Users"></param>
        /// <returns>All members from the specified queue</returns>
        [HttpPost("AddEligibleSupervisors/{queueid}")]
        public async Task<ActionResult<IEnumerable<QueueSupervisor>>> AddSupervisors(int queueid, List<UserDto> Users)
        {
            if (!_qs.PbxqueueExists(queueid))
            {
                return NotFound();
            }

            return await _qs.AddSupervisors(queueid, Users);
        }

        /// <summary>
        /// Removed the specified supervisor from a queue
        /// </summary>
        /// <param name="supervisorid"></param>
        /// <returns></returns>
        [HttpDelete("DeleteSupervisor/{supervisorid}")]
        public async Task<IActionResult> DeleteSupervisor(int supervisorid)
        {
            if (!_qs.PbxqueueSupervisorExists(supervisorid)) //AUTH: Need to add a verification for all Deletes. Even though its by primary key, to avoid bugs on the interfaceing causing damage. 
            {
                return NotFound();
            }

            return await _qs.DeleteSupervisor(supervisorid) ? NoContent() : BadRequest();
        }

    }
}
