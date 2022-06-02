using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Collections.Generic;
using System.Threading.Tasks;
using PbxHub.Shared.Wrappers;
using PbxHubApi.Filters;
using PbxHubApi.Helpers;
using PbxHubApi.Services;
using PbxHubApi.Common.QueueModels;
using PbxHubApi.Common.UserModels;

namespace PbxHubApi.Controllers
{
    /// <summary>
    /// Allows the user to adjust Queue settings as well as add/remove users and supervisors
    /// </summary>
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class QueuesController : ControllerBase
    {
        private readonly IQueueService _qs;
        private readonly IClientService _cs;
        private readonly IUriService _uris;

        /// <summary>
        /// Allows the user to adjust Queue settings as well as add/remove users and supervisors
        /// </summary>
        public QueuesController(
            IQueueService qs, IClientService cs, IUriService uris)
        {
            _qs = qs;
            _cs = cs;
            _uris = uris;
        }

        /// <summary>
        /// Creates a new queue
        /// </summary>
        /// <param name="clientId"></param>
        /// <param name="queueDto"></param>
        /// <returns></returns>
        [HttpPost("{clientId}")]
        public async Task<ActionResult<QueueDto>> Create(
            [FromRoute] int clientId, [FromBody] QueueDto queueDto)
        {
            //AUTH User should have permission for this client
            if (!await _cs.ClientExistsById(clientId))
            {
                return NotFound(PbxHub.Shared.Wrappers.Response.Failed("Unable to find the Client."));
            }

            var queue = await _qs.CreateQueue(clientId, queueDto);
            return  queue != null 
                ? Ok(new Response<QueueDto>(queue, "New Queue was Created Successfully.")) 
                : BadRequest(PbxHub.Shared.Wrappers.Response.Failed("An error occurred on the server. Unable to create the Queue."));
        }

        /// <summary>
        /// Returns the specified queues info
        /// </summary>
        /// <param name="queueId"></param>
        /// <returns></returns>
        [HttpGet("{queueId}")]
        public async Task<ActionResult<QueueDto>> Get(
            [FromRoute] int queueId)
        {
            if (!await _qs.QueueExistsById(queueId))
            {
                return NotFound(PbxHub.Shared.Wrappers.Response.Failed("Unable to find the Queue."));
            }

            var queue = await _qs.GetQueueById(queueId);
            return queue != null 
                ? Ok(new Response<QueueDto>(queue)) 
                : NotFound(PbxHub.Shared.Wrappers.Response.Failed("An error occurred on the server. Unable to get the Queue.")) ;
        }

        /// <summary>
        /// Edits a Queues information
        /// </summary>
        /// <param name="queueId"></param>
        /// <param name="queueDto"></param>
        /// <returns></returns>
        [HttpPut("{queueId}")]
        public async Task<ActionResult<QueueDto>> Update(
            [FromRoute] int queueId, [FromBody] QueueDto queueDto)
        {
            if (!await _qs.QueueExistsById(queueId))
            {
                return NotFound(PbxHub.Shared.Wrappers.Response.Failed("Unable to find the Queue."));
            }

            var queue = await _qs.UpdateQueue(queueId, queueDto);
            return queue != null 
                ? Ok(new Response<QueueDto>(queue, "Queue was Updated Successfully.")) 
                : BadRequest(PbxHub.Shared.Wrappers.Response.Failed("An error occurred on the server. Unable to update the Queue."));
        }

        /// <summary>
        /// Removes a queue from the system
        /// </summary>
        /// <param name="queueId"></param>
        /// <returns></returns>
        [HttpDelete("{queueId}")]
        public async Task<IActionResult> Delete(
            [FromRoute] int queueId)
        {
            if (!await _qs.QueueExistsById(queueId))
            {
                return NotFound(PbxHub.Shared.Wrappers.Response.Failed("Unable to find the Queue."));
            }

            return await _qs.DeleteQueue(queueId) 
                ? NoContent() 
                : BadRequest(PbxHub.Shared.Wrappers.Response.Failed("An error occurred on the server. Unable to delete the Queue."));
        }

        /// <summary>
        /// Returns the eligable queue types
        /// </summary>
        /// <returns></returns>
        [HttpGet("QueueTypes")]
        public async Task<ActionResult<IEnumerable<QueueTypeDto>>> GetQueueTypes()
        {
            var queueTypes = await _qs.GetQueueTypes();
            return Ok(new Response<IEnumerable<QueueTypeDto>>(queueTypes));
        }

        /// <summary>
        /// Returns a list of members for the specified queue.
        /// </summary>
        /// <param name="queueId"></param>
        /// <param name="pageFilter"></param>
        /// <returns></returns>
        [HttpGet("Members/{queueId}")]
        public async Task<ActionResult<IEnumerable<QueueMemberDto>>> GetMembers(
            [FromRoute] int queueId, [FromQuery] PaginationFilter pageFilter)
        {
            if (!await _qs.QueueExistsById(queueId))
            {
                return NotFound(PbxHub.Shared.Wrappers.Response.Failed("Unable to find the Queue."));
            }

            var route = Request.Path.Value;
            var validPageFilter = new PaginationFilter(pageFilter.PageNumber, pageFilter.PageSize);
            var (pagedData, totalRecords) = await _qs.GetMembers(queueId, validPageFilter.PageNumber, validPageFilter.PageSize);
            var pagedResponse = PaginationHelper.CreatePagedReponse<QueueMemberDto>(pagedData, validPageFilter, totalRecords, _uris, route);
            return Ok(pagedResponse);
        }

        /// <summary>
        /// Returns a list of users that are eligible to be added to the requested queue as members.
        /// </summary>
        /// <param name="queueId"></param>
        /// <param name="pageFilter"></param>
        /// <param name="searchFilter"></param>
        /// <returns></returns>
        [HttpGet("EligibleMembers/{queueId}")]
        public async Task<ActionResult<IEnumerable<UserDto>>> GetEligibleMembers(
            [FromRoute] int queueId, [FromQuery] PaginationFilter pageFilter, [FromQuery] SearchFilter searchFilter)
        {
            if (!await _qs.QueueExistsById(queueId))
            {
                return NotFound(PbxHub.Shared.Wrappers.Response.Failed("Unable to find the Queue."));
            }

            var route = Request.Path.Value;
            var validPageFilter = new PaginationFilter(pageFilter.PageNumber, pageFilter.PageSize);
            var validSearchFilter = new SearchFilter(searchFilter.SearchText);
            var (pagedData, totalRecords) = await _qs.GetEligibleMembers(queueId, validPageFilter.PageNumber, validPageFilter.PageSize, validSearchFilter.SearchText);
            var pagedResponse = PaginationHelper.CreatePagedReponse<UserDto>(pagedData, validPageFilter, totalRecords, _uris, route);
            return Ok(pagedResponse);
        }

        /// <summary>
        /// Can be used to add one or many members to the queue.
        /// </summary>
        /// <param name="queueId"></param>
        /// <param name="Users"></param>
        /// <returns></returns>
        [HttpPost("Members/{queueId}")]
        public async Task<ActionResult<IEnumerable<QueueMemberDto>>> AddMembers(
            [FromRoute] int queueId, [FromBody] List<UserDto> Users)
        {
            if (!await _qs.QueueExistsById(queueId))
            {
                return NotFound(PbxHub.Shared.Wrappers.Response.Failed("Unable to find the Queue."));
            }

            var members = await _qs.AddMembers(queueId, Users);
            return Ok(new Response<IEnumerable<QueueMemberDto>>(members, "Members were Added Successfully."));
        }

        /// <summary>
        /// Removes a member from a queue
        /// </summary>
        /// <param name="memberId"></param>
        /// <returns></returns>
        [HttpDelete("Members/{memberId}")]
        public async Task<IActionResult> DeleteMember(
            [FromRoute] int memberId)
        {
            if (!await _qs.QueueMemberExistsById(memberId))
            {
                return NotFound(PbxHub.Shared.Wrappers.Response.Failed("Unable to find the QueueMember."));
            }

            return await _qs.DeleteMember(memberId) 
                ? NoContent() 
                : BadRequest(PbxHub.Shared.Wrappers.Response.Failed("An error occurred on the server. Unable to delete the QueueMember."));
        }

        /// <summary>
        /// Removes a member from a queue with QueueId and UserId
        /// </summary>
        /// <param name="queueId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        [HttpDelete("Members/{queueId}/{userId}")]
        public async Task<IActionResult> DeleteMember(
            [FromRoute] int queueId, [FromRoute] int userId)
        {
            if (!await _qs.QueueExistsById(queueId))
            {
                return NotFound(PbxHub.Shared.Wrappers.Response.Failed("Unable to find the Queue."));
            }

            return await _qs.DeleteMember(queueId, userId) 
                ? NoContent() 
                : BadRequest(PbxHub.Shared.Wrappers.Response.Failed("An error occurred on the server. Unable to delete the QueueMember."));
        }

        /// <summary>
        /// Returns a list of supoervisors for the specified queue
        /// </summary>
        /// <param name="queueId"></param>
        /// <param name="pageFilter"></param>
        /// <returns></returns>
        [HttpGet("Supervisors/{queueId}")]
        public async Task<ActionResult<IEnumerable<QueueSupervisorDto>>> GetSupervisors(
            [FromRoute] int queueId, [FromQuery] PaginationFilter pageFilter)
        {
            if (!await _qs.QueueExistsById(queueId))
            {
                return NotFound(PbxHub.Shared.Wrappers.Response.Failed("Unable to find the Queue."));
            }

            var route = Request.Path.Value;
            var validPageFilter = new PaginationFilter(pageFilter.PageNumber, pageFilter.PageSize);
            var (pagedData, totalRecords) = await _qs.GetSupervisors(queueId, validPageFilter.PageNumber, validPageFilter.PageSize);
            var pagedResponse = PaginationHelper.CreatePagedReponse<QueueSupervisorDto>(pagedData, validPageFilter, totalRecords, _uris, route);
            return Ok(pagedResponse);
        }

        /// <summary>
        /// Returns a list of users that are eligible to be added to the requested queue as Supervisors.
        /// </summary>
        /// <param name="queueId"></param>
        /// <param name="pageFilter"></param>
        /// <param name="searchFilter"></param>
        /// <returns></returns>
        [HttpGet("EligibleSupervisors/{queueId}")]
        public async Task<ActionResult<IEnumerable<UserDto>>> GetEligibleSupervisors(
            [FromRoute] int queueId, [FromQuery] PaginationFilter pageFilter, [FromQuery] SearchFilter searchFilter)
        {
            if (!await _qs.QueueExistsById(queueId))
            {
                return NotFound(PbxHub.Shared.Wrappers.Response.Failed("Unable to find the Queue."));
            }

            var route = Request.Path.Value;
            var validPageFilter = new PaginationFilter(pageFilter.PageNumber, pageFilter.PageSize);
            var validSearchFilter = new SearchFilter(searchFilter.SearchText);
            var (pagedData, totalRecords) = await _qs.GetEligibleSupervisors(queueId, validPageFilter.PageNumber, validPageFilter.PageSize, validSearchFilter.SearchText);
            var pagedResponse = PaginationHelper.CreatePagedReponse<UserDto>(pagedData, validPageFilter, totalRecords, _uris, route);
            return Ok(pagedResponse);
        }

        /// <summary>
        /// Can be used to add one or many supervisors to the queue.
        /// </summary>
        /// <param name="queueId"></param>
        /// <param name="Users"></param>
        /// <returns></returns>
        [HttpPost("Supervisors/{queueId}")]
        public async Task<ActionResult<IEnumerable<QueueSupervisorDto>>> AddSupervisors(
            [FromRoute] int queueId, [FromBody] List<UserDto> Users)
        {
            if (!await _qs.QueueExistsById(queueId))
            {
                return NotFound(PbxHub.Shared.Wrappers.Response.Failed("Unable to find the Queue."));
            }

            var supervisors = await _qs.AddSupervisors(queueId, Users);
            return Ok(new Response<IEnumerable<QueueSupervisorDto>>(supervisors, "Supervisors were Added Successfully."));
        }

        /// <summary>
        /// Removed the specified supervisor from a queue
        /// </summary>
        /// <param name="supervisorId"></param>
        /// <returns></returns>
        [HttpDelete("Supervisors/{supervisorId}")]
        public async Task<IActionResult> DeleteSupervisor(
            [FromRoute] int supervisorId)
        {
            //AUTH: Need to add a verification for all Deletes. Even though its by primary key, to avoid bugs on the interfaceing causing damage. 
            if (!await _qs.QueueSupervisorExistsById(supervisorId))
            {
                return NotFound(PbxHub.Shared.Wrappers.Response.Failed("Unable to find the QueueSupervisor."));
            }

            return await _qs.DeleteSupervisor(supervisorId) 
                ? NoContent() 
                : BadRequest(PbxHub.Shared.Wrappers.Response.Failed("An error occurred on the server. Unable to delete the QueueSupervisor."));
        }
    }
}
