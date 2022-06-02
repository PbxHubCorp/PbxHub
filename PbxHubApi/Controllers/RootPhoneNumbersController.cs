using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Collections.Generic;
using System.Threading.Tasks;
using PbxHub.Shared.Wrappers;
using PbxHubApi.Filters;
using PbxHubApi.Helpers;
using PbxHubApi.Services;
using PbxHubApi.Common.NumberRouteModels;

namespace PbxHubApi.Controllers
{
    /// <summary>
    /// Used by admins to add and remove numbers from the system.
    /// </summary>
    [Authorize]
    [Route("api/[controller]")] //May also be used eventually for ordering numbers and assiging e911 address's as well. 
    [ApiController]
    public class RootPhoneNumbersController : ControllerBase
    {
        private readonly IRootPhoneNumberService _rns;
        private readonly IClientService _cs;
        private readonly IUriService _uris;

        /// <summary>
        /// Allows the user to route inbound calls based on the callerid and phone number dialed. As well as created outbound callerid pools to be used by dialplans or users.
        /// </summary>
        public RootPhoneNumbersController(
            IRootPhoneNumberService rns, IClientService cs, IUriService uris)
        {   
            _rns = rns;
            _cs = cs;
            _uris = uris;
        }

        /// <summary>
        /// Should only be available to the Administrator and customer service rolls. Gets a list of all of the Phone Numbers in the system.
        /// </summary>
        /// <param name="pageFilter"></param>
        /// <param name="searchFilter"></param>
        /// <returns></returns>
        [HttpGet] //AUTH make sure auth user has permission
        public async Task<ActionResult<IEnumerable<RootPhoneNumber>>> GetList(
            [FromQuery] PaginationFilter pageFilter, [FromQuery] SearchFilter searchFilter)
        {
            var route = Request.Path.Value;
            var validPageFilter = new PaginationFilter(pageFilter.PageNumber, pageFilter.PageSize);
            var validSearchFilter = new SearchFilter(searchFilter.SearchText);
            var (pagedData, totalRecords) = await _rns.GetRootPhoneNumbers(validPageFilter.PageNumber, validPageFilter.PageSize, validSearchFilter.SearchText);
            var pagedResponse = PaginationHelper.CreatePagedReponse<RootPhoneNumber>(pagedData, validPageFilter, totalRecords, _uris, route);
            return Ok(pagedResponse);
        }

        /// <summary>
        /// Should only be available to the Administrator and customer service rolls. Adds a number to the system so that it can be assigned at the clent level. 
        /// </summary>
        /// <param name="phoneNumber"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult<RootPhoneNumber>> Create(
            [FromBody] PhoneNumberDto phoneNumber)
        {
            if (!await _cs.ClientExistsById(phoneNumber.ClientId))
            {
                return NotFound(PbxHub.Shared.Wrappers.Response.Failed("Unable to find the Client."));
            }

            if (await _rns.RootPhoneNumberExists(phoneNumber))
            {
                return BadRequest(PbxHub.Shared.Wrappers.Response.Failed("The PhoneNumber is already exist."));
            }

            var rootPhoneNumber = await _rns.CreateRootPhoneNumber(phoneNumber);
            return rootPhoneNumber != null 
                ? Ok(new Response<RootPhoneNumber>(rootPhoneNumber, "New RootPhoneNumber was Created Successfully.")) 
                : BadRequest(PbxHub.Shared.Wrappers.Response.Failed("An error occurred on the server. Unable to create the PhoneNumber."));
        }

        /// <summary>
        /// You can only update a PhoneNumber if it is currently assigned to ClientID 1.
        /// This allows you to assign this number to a client, or un-archive it. 
        /// </summary>
        /// <param name="phoneNumber"></param>
        /// <returns></returns>
        [HttpPut]
        public async Task<ActionResult<RootPhoneNumber>> Update(
            [FromBody] PhoneNumberDto phoneNumber)
        {
            if (!await _rns.RootPhoneNumberExists(phoneNumber))
            {
                return BadRequest(PbxHub.Shared.Wrappers.Response.Failed("Unable to find the PhoneNumber."));
            }

            var rootPhoneNumber = await _rns.UpdateRootPhoneNumber(phoneNumber);
            return rootPhoneNumber != null 
                ? Ok(new Response<RootPhoneNumber>(rootPhoneNumber, "RootPhoneNumber was Updated Successfully.")) 
                : BadRequest(PbxHub.Shared.Wrappers.Response.Failed("An error occurred on the server. Unable to update the PhoneNumber."));
        }

        /// <summary>
        /// Should only be available to the Administrator and customer service rolls. 
        /// Removes any routes associated with this number and assigns it back to ClientID 1.
        /// If the ClientID is already 1 it will archive it instead.
        /// </summary>
        /// <param name="rootPhoneNumberId"></param>
        /// <returns></returns>
        [HttpDelete("{rootPhoneNumberId}")]
        public async Task<ActionResult> Delete(
            [FromRoute] int rootPhoneNumberId)
        {
            
            if (!await _rns.RootPhoneNumberExistsById(rootPhoneNumberId))
            {
                return NotFound(PbxHub.Shared.Wrappers.Response.Failed("Unable to find the PhoneNumber."));
            }

            return await _rns.DeleteRootPhoneNumber(rootPhoneNumberId) 
                ? NoContent() 
                : BadRequest(PbxHub.Shared.Wrappers.Response.Failed("An error occurred on the server. Unable to delete the PhoneNumber."));
        }
    }
}
