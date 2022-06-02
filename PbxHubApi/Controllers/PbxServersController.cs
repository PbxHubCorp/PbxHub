using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Collections.Generic;
using System.Threading.Tasks;
using PbxHub.Shared.Wrappers;
using PbxHubApi.Filters;
using PbxHubApi.Helpers;
using PbxHubApi.Services;
using PbxHubApi.Common.MaintenanceModels;

namespace PbxHubApi.Controllers
{
    /// <summary>
    /// Used by admins to add and remove PbxServers To/From the system
    /// </summary>
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class PbxServersController : ControllerBase
    {
        private readonly IPbxServerService _pss;
        private readonly IUriService _uris;

        /// <summary>
        /// Allows the user to add edit and remove pbx servers from the system.
        /// </summary>
        public PbxServersController(
            IPbxServerService pss, IUriService uris)
        {
            _pss = pss;
            _uris = uris;
        }

        /// <summary>
        ///  Gets the list of servers in the system.
        /// </summary>
        /// <param name="pageFilter"></param>
        /// <param name="searchFilter"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PbxServerDto>>> GetServers(
            [FromQuery] PaginationFilter pageFilter, [FromQuery] SearchFilter searchFilter)
        {
            var route = Request.Path.Value;
            var validPageFilter = new PaginationFilter(pageFilter.PageNumber, pageFilter.PageSize);
            var validSearchFilter = new SearchFilter(searchFilter.SearchText);
            var (pagedData, totalRecords) = await _pss.GetServers(validPageFilter.PageNumber, validPageFilter.PageSize, validSearchFilter.SearchText);
            var pagedResponse = PaginationHelper.CreatePagedReponse<PbxServerDto>(pagedData, validPageFilter, totalRecords, _uris, route);
            return Ok(pagedResponse);
        }

        /// <summary>
        /// Allows the user to create a new PbxServer in the system.
        /// </summary>
        /// <param name="pbxServer"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult<PbxServerDto>> Create(
            [FromBody] PbxServerDto pbxServer)
        {
            if (await _pss.PbxServerExists(pbxServer))
            {
                return BadRequest(PbxHub.Shared.Wrappers.Response.Failed("The PbxServer is already exist."));
            }

            var _pbxServer = await _pss.CreatePbxServer(pbxServer);
            return _pbxServer != null 
                ? Ok(new Response<PbxServerDto>(_pbxServer, "New PbxServer was Created Successfully.")) 
                : BadRequest(PbxHub.Shared.Wrappers.Response.Failed("An error occurred on the server. Unable to create the PbxServer."));
        }

        /// <summary>
        /// Allows the user to get PbxServer by machine name
        /// </summary>
        /// <param name="machineName"></param>
        /// <returns></returns>
        [HttpGet("{machineName}")]
        public async Task<ActionResult<PbxServerDto>> Get(
            [FromRoute] string machineName)
        {
            if (!await _pss.PbxServerExistsByName(machineName))
            {
                return NotFound(PbxHub.Shared.Wrappers.Response.Failed("Unable to find the PbxServer."));
            }

            var pbxServer = await _pss.GetPbxServerByName(machineName);
            return pbxServer != null 
                ? Ok(new Response<PbxServerDto>(pbxServer)) 
                : BadRequest(PbxHub.Shared.Wrappers.Response.Failed("An error occurred on the server. Unable to get the PbxServer."));
        }

        /// <summary>
        /// Allows the user to update PbxServer
        /// </summary>
        /// <param name="machineName"></param>
        /// <param name="pbxServer"></param>
        /// <returns></returns>
        [HttpPut("{machineName}")]
        public async Task<ActionResult<PbxServerDto>> Update(
            [FromRoute] string machineName, [FromBody] PbxServerDto pbxServer)
        {
            if (!await _pss.PbxServerExistsByName(machineName))
            {
                return NotFound(PbxHub.Shared.Wrappers.Response.Failed("Unable to find the PbxServer."));
            }

            if (machineName != pbxServer.HostName)
            {
                return BadRequest(PbxHub.Shared.Wrappers.Response.Failed("The HostName is not match."));
            }

            var server = await _pss.UpdatePbxServer(machineName, pbxServer);
            return server != null 
                ? Ok(new Response<PbxServerDto>(server, "PbxServer was Updated Successfully.")) 
                : BadRequest(PbxHub.Shared.Wrappers.Response.Failed("An error occurred on the server. Unable to update the PbxServer."));
        }

        /// <summary>
        /// Allows the user to delete the PbxServer
        /// </summary>
        /// <param name="machineName"></param>
        /// <returns></returns>
        [HttpDelete("{machineName}")]
        public async Task<IActionResult> Delete(
            [FromRoute] string machineName)
        {
            if (!await _pss.PbxServerExistsByName(machineName))
            {
                return NotFound(PbxHub.Shared.Wrappers.Response.Failed("Unable to find the PbxServer."));
            }

            return await _pss.DeletePbxServer(machineName) 
                ? NoContent() 
                : BadRequest(PbxHub.Shared.Wrappers.Response.Failed("An error occurred on the server. Unable to delete the PbxServer."));
        }
    }
}
