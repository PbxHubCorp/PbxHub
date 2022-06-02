using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Collections.Generic;
using System.Threading.Tasks;
using PbxHub.Shared;
using PbxHub.Shared.Wrappers;
using PbxHubApi.Filters;
using PbxHubApi.Helpers;
using PbxHubApi.Services;
using PbxHubApi.Common.NumberRouteModels;
using PbxHubApi.Common.UserModels;

namespace PbxHubApi.Controllers
{
    /// <summary>
    /// Allows the user to route inbound calls based on the callerid and phone number dialed. As well as created outbound callerid pools to be used by dialplans or users.
    /// </summary>
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class NumberRoutesController : ControllerBase
    {
        private readonly INumberRoutingService _nrs;
        private readonly IClientService _cs;
        private readonly IUriService _uris;

        /// <summary>
        /// Allows the user to route inbound calls based on the callerid and phone number dialed. As well as created outbound callerid pools to be used by dialplans or users.
        /// </summary>
        public NumberRoutesController(
            INumberRoutingService nrs, IClientService cs, IUriService uris)
        {
            _nrs = nrs;
            _cs = cs;
            _uris = uris;
        }

        /// <summary>
        /// Adds a number route to the system
        /// </summary>
        /// <param name="clientId"></param>
        /// <param name="nr"></param>
        /// <returns></returns>
        [HttpPost("{clientId}")]
        public async Task<ActionResult<NumberRoute>> Create(
            [FromRoute] int clientId, [FromBody] NumberRoute nr)
        {
            if (!await _cs.ClientExistsById(clientId))
            {
                return NotFound(PbxHub.Shared.Wrappers.Response.Failed("Unable to find the Client."));
            }

            if (nr.UserFirst != null)
            {
                if (nr.UserFirst.id == 0)
                {
                    nr.UserFirst = null;
                }
            }

            if (nr.Destination != null)
            {
                if (nr.Destination.id == 0)
                {
                    nr.Destination = null;
                }
            }

            if (nr.CallerIdPool != null)
            {
                if (nr.CallerIdPool.PoolId == 0)
                {
                    nr.CallerIdPool = null;
                }
            }

            if (await _nrs.NumberRouteExistsByNumberAndCallerId(nr.PhoneNumber, nr.CallerId))
            {
                return BadRequest(Response<NumberRoute>.Failed("The NumberRoute is already existing."));
            }

            var numberRoute = await _nrs.CreateNumberRoute(clientId, nr);

            return numberRoute != null 
                ? Ok(new Response<NumberRoute>(numberRoute, "The NumberRoute was Created Successfully.")) 
                : BadRequest(PbxHub.Shared.Wrappers.Response.Failed("An error occurred on the server. Unable to create the NumberRoute."));
        }

        /// <summary>
        /// Gets a single number route by id
        /// </summary>
        /// <param name="numberRouteId"></param>
        /// <returns></returns>
        [HttpGet("{numberRouteId}")]
        public async Task<ActionResult<NumberRoute>> Get(
            [FromRoute] int numberRouteId)
        {
            if (!await _nrs.NumberRouteExistsById(numberRouteId))
            {
                return NotFound(PbxHub.Shared.Wrappers.Response.Failed("Unable to find the NumberRoute."));
            }

            var nr = await _nrs.GetNumberRouteById(numberRouteId);
            return nr != null 
                ? Ok(new Response<NumberRoute>(nr)) 
                : BadRequest(PbxHub.Shared.Wrappers.Response.Failed("An error occurred on the server. Unable to get the NumbrRoute."));
        }

        /// <summary>
        /// Changes a number route that already exits
        /// </summary>
        /// <param name="numberRouteId"></param>
        /// <param name="nr"></param>
        /// <returns></returns>
        [HttpPut("{numberRouteId}")]
        public async Task<ActionResult<NumberRoute>> Update(
            [FromRoute] int numberRouteId, [FromBody] NumberRoute nr)
        {
            if (!await _nrs.NumberRouteExistsById(numberRouteId))
            {
                return NotFound(PbxHub.Shared.Wrappers.Response.Failed("Unable to find the NumberRoute."));
            }

            if (nr.UserFirst != null)
            {
                if (nr.UserFirst.id == 0)
                {
                    nr.UserFirst = null;
                }
            }

            if (nr.Destination != null)
            {
                if (nr.Destination.id == 0)
                {
                    nr.Destination = null;
                }
            }

            if (nr.CallerIdPool != null)
            {
                if (nr.CallerIdPool.PoolId == 0)
                {
                    nr.CallerIdPool = null;
                }
            }

            if (await _nrs.NumberRouteExistsByNumberAndCallerId(nr.PhoneNumber, nr.CallerId))
            {
                return BadRequest(Response<NumberRoute>.Failed("The NumberRoute is already existing."));
            }

            var numberRoute = await _nrs.UpdateNumberRoute(numberRouteId, nr);

            return numberRoute != null 
                ? Ok(new Response<NumberRoute>(numberRoute, "The NumberRoute was Updated Successfully.")) 
                : BadRequest(PbxHub.Shared.Wrappers.Response.Failed("An error occurred on the server. Unable to update the NumbrRoute."));
        }

        /// <summary>
        /// Deletes a number route from the system
        /// </summary>
        /// <param name="numberRouteId"></param>
        /// <returns></returns>
        [HttpDelete("{numberRouteId}")]
        public async Task<IActionResult> Delete(
            [FromRoute] int numberRouteId)
        {
            if (!await _nrs.NumberRouteExistsById(numberRouteId))
            {
                return NotFound(PbxHub.Shared.Wrappers.Response.Failed("Unable to find the NumbrRoute."));
            }

            if (numberRouteId <= 6)
            {
                return BadRequest(PbxHub.Shared.Wrappers.Response.Failed("The Id of the NumbrRout is not valid."));
            }

            return await _nrs.DeleteNumberRoute(numberRouteId) 
                ? NoContent() 
                : BadRequest(PbxHub.Shared.Wrappers.Response.Failed("An error occurred on the server. Unable to delete the NumbrRoute."));
        }

        /// <summary>
        /// Returns a list of Phone Numbers that the client is allowed to route in Phone Number Routing
        /// </summary>
        /// <param name="clientId"></param>
        /// <param name="pageFilter"></param>
        /// <param name="searchFilter"></param>
        /// <returns></returns>
        [HttpGet("EligiblePhoneNumbers/{clientId}")]
        public async Task<ActionResult<IEnumerable<PhoneNumberDto>>> GetClientPhoneNumbers(
            [FromRoute] int clientId, [FromQuery] PaginationFilter pageFilter, [FromQuery] SearchFilter searchFilter)
        {
            if (!await _cs.ClientExistsById(clientId))
            {
                return NotFound(PbxHub.Shared.Wrappers.Response.Failed("Unable to find the Client."));
            }

            var route = Request.Path.Value;
            var validPageFilter = new PaginationFilter(pageFilter.PageNumber, pageFilter.PageSize);
            var validSearchFilter = new SearchFilter(searchFilter.SearchText);
            var (pagedData, totalRecords) = await _nrs.GetPhoneNumbersByClientId(clientId, validPageFilter.PageNumber, validPageFilter.PageSize, validSearchFilter.SearchText);
            var pagedResponse = PaginationHelper.CreatePagedReponse<PhoneNumberDto>(pagedData, validPageFilter, totalRecords, _uris, route);
            return Ok(pagedResponse);
        }
        
        /// <summary>
        /// Gets all default number routes for client
        /// </summary>
        /// <param name="clientId"></param>
        /// <param name="listParameters"></param>
        /// <returns></returns>
        [HttpGet("NumberRoutes/{clientId:int}/DefaultRoutes")]
        public async Task<ActionResult<PagedList<NumberRoute>>> GetDefaultNumberRoutes(
            [FromRoute] int clientId, [FromQuery] ListParameters listParameters)
        {
            if (!await _cs.ClientExistsById(clientId))
            {
                return NotFound(PbxHub.Shared.Wrappers.Response.Failed("Unable to get the Client."));
            }
            var result = await _nrs.GetEligibleDefaultNumberRoutePhoneNumbers(clientId, listParameters); 
            return Ok(result);
        }

        /// <summary>
        /// Gets all callerId number routes for client
        /// </summary>
        /// <param name="clientId"></param>
        /// <param name="listParameters"></param>
        /// <param name="callerId"></param>
        /// <returns></returns>
        [HttpGet("NumberRoutes/{clientId:int}/CallerIdRoutes")]
        public async Task<ActionResult<PagedList<NumberRoute>>> GetCallerIdNumberRoutes(
            [FromRoute] int clientId, [FromQuery] ListParameters listParameters, [FromQuery] long callerId)
        {
            if (!await _cs.ClientExistsById(clientId))
            {
                return NotFound(PbxHub.Shared.Wrappers.Response.Failed("Unable to find the Client."));
            }
            var result = await _nrs.GetEligibleCallerIdNumberRoutePhoneNumbers(clientId, listParameters, callerId);
            return Ok(result);
        }

        /// <summary>
        /// Get the available users for setting as the first user
        /// </summary>
        /// <param name="clientId"></param>
        /// <param name="pageFilter"></param>
        /// <param name="searchFilter"></param>
        /// <returns></returns>
        [HttpGet("EligibleFirstUsers/{clientId}")]
        public async Task<ActionResult<IEnumerable<UserLite>>> GetFirstUsers(
            [FromRoute] int clientId, [FromQuery] PaginationFilter pageFilter, [FromQuery] SearchFilter searchFilter)
        {
            var route = Request.Path.Value;
            var validPageFilter = new PaginationFilter(pageFilter.PageNumber, pageFilter.PageSize);
            var validSearchFilter = new SearchFilter(searchFilter.SearchText);
            var (pagedData, totalRecords) = await _nrs.GetFirstUsersByClientId(clientId, validPageFilter.PageNumber, validPageFilter.PageSize, validSearchFilter.SearchText);
            var pagedResponse = PaginationHelper.CreatePagedReponse<UserLite>(pagedData, validPageFilter, totalRecords, _uris, route);
            return Ok(pagedResponse);
        }

        [HttpPut("AssignCallerIdPool/{clientId:int}/{callerIdPoolId:int}")]
        public async Task<ActionResult> BulkAssignCallerIdPoolId([FromRoute] int clientId, [FromRoute] int callerIdPoolId,
            [FromBody] List<int> numberRouteIds)
        {
            var response = await _nrs.BulkAssignCallerIdPoolId(clientId, callerIdPoolId, numberRouteIds);
            return Ok(response);
        }
        
        [HttpPut("AssignCallFlow/{clientId:int}/{callFlowId:int}")]
        public async Task<ActionResult> BulkAssignCallFlow([FromRoute] int clientId, [FromRoute] int callFlowId,
            [FromBody] List<int> numberRouteIds)
        {
            var response = await _nrs.BulkAssignCallFlow(clientId, callFlowId, numberRouteIds);
            return Ok(response);
        }

        [HttpPost("{clientId:int}/CreateMultiple")]
        public async Task<ActionResult<NumberRoute>> CreateMultiple(
            [FromRoute] int clientId, [FromBody] BulkCreateNumberRoute numberRoutes)
        {
            var response = await _nrs.CreateNumberRoutes(clientId, numberRoutes);
            return Ok(response);
        }

        /// <summary>
        /// Gets a list of numbers that aren't in use
        /// </summary>
        /// <param name="clientId"></param>
        /// <param name="filter"></param>
        /// <returns></returns>
        [HttpGet("GetAvailableNumbers/{clientId:int}")]
        public async Task<ActionResult<List<PhoneNumberDto>>> GetAvailableNumbers(
            [FromRoute] int clientId, [FromQuery] SearchFilter filter)
        {
            if (!await _cs.ClientExistsById(clientId))
            {
                return BadRequest(PbxHub.Shared.Wrappers.Response.Failed("Unable to find the Client."));
            }

            var validSearchFilter = new SearchFilter(filter.SearchText);
            return Ok(await _nrs.GetAvailableNumbers(clientId, validSearchFilter));
        }

        /// <summary>
        /// Gets a list of numbers assigned to this user
        /// </summary>
        /// <param name="userKey"></param>
        /// <returns></returns>
        [HttpGet("GetAssignedNumbers/{userKey:Guid}")]
        public async Task<ActionResult<List<PhoneNumberDto>>> GetAssignedNumbers(
            [FromRoute] Guid userKey) => Ok(await _nrs.GetAssignedNumbers(userKey));

        /// <summary>
        /// Creates a custom number route
        /// Note: This only works with 1 client key
        /// </summary>
        /// <param name="customRoute"></param>
        /// <returns></returns>
        [HttpGet("CreateRouteCustom")]
        public async Task<ActionResult<bool>> CreateRouteCustom(
            [FromQuery] CustomRoute customRoute) => Ok(await _nrs.CreateRouteCustom(customRoute));

    }
}
