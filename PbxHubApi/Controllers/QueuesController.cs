using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using PbxHubApi.Common.DtoModels;
using PbxHubApi.Common.QueueModels;
using PbxHubApi.Services;
using PbxHubApi.Wrapped;
using PbxHubApi.Models.Contexts;
using PbxHubApi.Models.PbxModels;

namespace PbxHubApi.Controllers
{
    /// <summary>
    /// Allows the user to adjust Queue settings as well as add/remove users and supervisors
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class QueuesController : ControllerBase
    {
        private readonly CdynePBXContext _context;
        private readonly QueueService _qs;
        private readonly ClientService _cs;

        /// <summary>
        /// Allows the user to adjust Queue settings as well as add/remove users and supervisors
        /// </summary>
        public QueuesController(CdynePBXContext context)
        {
            _context = context;
            _qs = new QueueService(_context);
            _cs = new ClientService(_context);
        }

        /// <summary>
        /// Creates a new queue
        /// </summary>
        /// <param name="clientId"></param>
        /// <param name="pbxqueuedto"></param>
        /// <returns></returns>
        [HttpPost("{clientId}")]
        public async Task<ActionResult<QueueDto>> Create(int clientId, QueueDto pbxqueuedto)
        {
            //AUTH User should have permission for this client
            if (!_cs.ClientExists(clientId))
            {
                return NotFound(new Response<QueueDto>("Client is not Found"));
            }

            var queue = await _qs.PostPbxqueue(clientId, pbxqueuedto);
            return Ok(new Response<QueueDto>(queue, "Create New Queue Successful"));
        }

        /// <summary>
        /// Returns the specified queues info
        /// </summary>
        /// <param name="queueId"></param>
        /// <returns></returns>
        [HttpGet("{queueId}")]
        public async Task<ActionResult<QueueDto>> Get(int queueId)
        {
            if (!_qs.PbxqueueExists(queueId))
            {
                return NotFound(new Response<QueueDto>("Queue is Not Found"));
            }

            var queue = await _qs.GetQueueDto(queueId);

            return Ok(new Response<QueueDto>(queue, "Get Queue Successful"));
        }

        /// <summary>
        /// Edits a Queues information
        /// </summary>
        /// <param name="queueId"></param>
        /// <param name="pbxqueuedto"></param>
        /// <returns></returns>
        [HttpPut("{queueId}")]
        public async Task<ActionResult<QueueDto>> Update(int queueId, QueueDto pbxqueuedto)
        {
            if (!_qs.PbxqueueExists(queueId))
            {
                return NotFound(new Response<QueueDto>("Queue is Not Found"));
            }

            bool result = await _qs.EditPbxqueue(queueId, pbxqueuedto);

            if (!result)
            {
                return BadRequest(new Response<QueueDto>("Update Queue Failed"));
            }

            var queue = await _qs.GetQueueDto(queueId);

            return Ok(new Response<QueueDto>(queue, "Update Queue Successful"));
        }

        /// <summary>
        /// Removes a queue from the system
        /// </summary>
        /// <param name="queueId"></param>
        /// <returns></returns>
        [HttpDelete("{queueId}")]
        public async Task<IActionResult> Delete(int queueId)
        {
            if (!_qs.PbxqueueExists(queueId))
            {
                return NotFound(new Response<QueueDto>("Queue is Not Found"));
            }

            return await _qs.DeletePbxqueue(queueId) ? NoContent() : BadRequest(new Response<QueueDto>("Delete Queue Failed"));
        }

        /// <summary>
        /// Returns the eligable queue types
        /// </summary>
        /// <returns></returns>
        [HttpGet("QueueTypes")]
        public async Task<ActionResult<IEnumerable<QueueType>>> GetQueueTypes()
        {
            var queueTypes = await _qs.GetQueueTypes();
            return Ok(new Response<IEnumerable<QueueType>>(queueTypes, "Get QueueTypes Successful"));
        }

        /// <summary>
        /// Returns a list of members for the specified queue.
        /// </summary>
        /// <param name="queueId"></param>
        /// <returns></returns>
        [HttpGet("Members/{queueId}")]
        public async Task<ActionResult<IEnumerable<QueueMemberDto>>> GetMembers(int queueId)
        {
            if (!_qs.PbxqueueExists(queueId))
            {
                return NotFound(new Response<IEnumerable<QueueMemberDto>>("Queue is Not Found"));
            }

            var members = await _qs.GetMembers(queueId);
            return Ok(new Response<IEnumerable<QueueMemberDto>>(members, "Get QueueMembers Successful"));
        }

        /// <summary>
        /// Returns a list of users that are eligible to be added to the requested queue as members.
        /// </summary>
        /// <param name="queueId"></param>
        [HttpGet("EligibleMembers/{queueId}")]
        public async Task<ActionResult<IEnumerable<UserDto>>> GetEligibleMembers(int queueId)
        {
            if (!_qs.PbxqueueExists(queueId))
            {
                return NotFound(new Response<IEnumerable<UserDto>>("Queue is Not Found"));
            }

            var users = await _qs.GetEligibleMembers(queueId);
            return Ok(new Response<IEnumerable<UserDto>>(users, "Get EligibleMembers Successful"));
        }

        /// <summary>
        /// Can be used to add one or many members to the queue.
        /// </summary>
        /// <param name="queueId"></param>
        /// <param name="Users"></param>
        /// <returns>All members from the specified queue</returns>
        [HttpPost("Members/{queueId}")]
        public async Task<ActionResult<IEnumerable<QueueMemberDto>>> AddMembers(int queueId, List<UserDto> Users)
        {
            if (!_qs.PbxqueueExists(queueId))
            {
                return NotFound(new Response<IEnumerable<QueueMemberDto>>("Queue is Not Found"));
            }

            var members = await _qs.AddMembers(queueId, Users);
            return Ok(new Response<IEnumerable<QueueMemberDto>>(members, "Add QueueMembers Successful"));
        }

        /// <summary>
        /// Removes a member from a queue
        /// </summary>
        /// <param name="memberId"></param>
        /// <returns></returns>
        [HttpDelete("Members/{memberId}")]
        public async Task<IActionResult> DeleteMember(int memberId)
        {
            if (!_qs.PbxqueueMemberExists(memberId))
            {
                return NotFound(new Response<QueueDto>("QueueMember is Not Found"));
            }

            return await _qs.DeleteMember(memberId) ? NoContent() : BadRequest(new Response<QueueDto>("Delete Queue Member Failed"));
        }

        /// <summary>
        /// Returns a list of supoervisors for the specified queue
        /// </summary>
        /// <param name="queueId"></param>
        /// <returns></returns>
        [HttpGet("Supervisors/{queueId}")]
        public async Task<ActionResult<IEnumerable<QueueSupervisor>>> GetSupervisors(int queueId)
        {
            if (!_qs.PbxqueueExists(queueId))
            {
                return NotFound(new Response<IEnumerable<QueueSupervisor>>("Queue is Not Found"));
            }

            var supervisors = await _qs.GetSupervisors(queueId);
            return Ok(new Response<IEnumerable<QueueSupervisor>>("Get Superviosrs Successful"));
        }

        /// <summary>
        /// Returns a list of users that are eligible to be added to the requested queue as Supervisors.
        /// </summary>
        /// <param name="queueId"></param>
        [HttpGet("EligibleSupervisors/{queueId}")]
        public async Task<ActionResult<IEnumerable<UserDto>>> GetEligibleSupervisors(int queueId)
        {
            if (!_qs.PbxqueueExists(queueId))
            {
                return NotFound(new Response<IEnumerable<UserDto>>("Queue is Not Found"));
            }

            var users = await _qs.GetEligibleSupervisors(queueId);
            return Ok(new Response<IEnumerable<UserDto>>(users, "Get Eligible Supervisors Successful"));
        }

        /// <summary>
        /// Can be used to add one or many supervisors to the queue.
        /// </summary>
        /// <param name="queueId"></param>
        /// <param name="Users"></param>
        /// <returns>All members from the specified queue</returns>
        [HttpPost("Supervisors/{queueId}")]
        public async Task<ActionResult<IEnumerable<QueueSupervisor>>> AddSupervisors(int queueId, List<UserDto> Users)
        {
            if (!_qs.PbxqueueExists(queueId))
            {
                return NotFound(new Response<IEnumerable<QueueSupervisor>>("Queue is Not Found"));
            }

            var supervisors = await _qs.AddSupervisors(queueId, Users);
            return Ok(new Response<IEnumerable<QueueSupervisor>>(supervisors, "Add Supervisors Successful"));
        }

        /// <summary>
        /// Removed the specified supervisor from a queue
        /// </summary>
        /// <param name="supervisorId"></param>
        /// <returns></returns>
        [HttpDelete("Supervisors/{supervisorId}")]
        public async Task<IActionResult> DeleteSupervisor(int supervisorId)
        {
            //AUTH: Need to add a verification for all Deletes. Even though its by primary key, to avoid bugs on the interfaceing causing damage. 
            if (!_qs.PbxqueueSupervisorExists(supervisorId))
            {
                return NotFound(new Response<QueueSupervisor>("Queue Supervisor is Not Found"));
            }

            return await _qs.DeleteSupervisor(supervisorId) ? NoContent() : BadRequest(new Response<QueueSupervisor>("Delete Queue Supervisor Failed"));
        }
    }
}
