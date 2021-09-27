using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using PbxHubApi.Filters;
using PbxHubApi.Helpers;
using PbxHubApi.Services;
using PbxHubApi.Wrappers;
using PbxHubApi.Common.NumberRouteModels;
using PbxHubApi.Database.PbxModels;
using PbxHubApi.Common.ServerModels;

namespace PbxHubApi.Controllers
{
    /// <summary>
    /// Used by admins to add and remove PbxServers To/From the system
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class PbxServersController : ControllerBase
    {
        private readonly IPbxServerService _rss;
        private readonly IClientService _cs;
        private readonly IUriService _uris;

        /// <summary>
        /// Allows the user to add edit and remove pbx servers from the system.
        /// </summary>
        public PbxServersController(IPbxServerService rss, IClientService cs, IUriService uris)
        {
            _rss = rss;
            _cs = cs;
            _uris = uris;
        }

        /// <summary>
        ///  Gets the list of servers in the system.
        /// </summary>
        /// <param name="pageFilter"></param>
        /// <param name="searchFilter"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PbxServerDto>>> GetServers([FromQuery] PaginationFilter pageFilter, [FromQuery] SearchFilter searchFilter)
        {
            var route = Request.Path.Value;
            var validPageFilter = new PaginationFilter(pageFilter.PageNumber, pageFilter.PageSize);
            var validSearchFilter = new SearchFilter(searchFilter.SearchText);
            var (pagedData, totalRecords) = await _rss.GetServers(validPageFilter.PageNumber, validPageFilter.PageSize, validSearchFilter.SearchText);
            var pagedResponse = PaginationHelper.CreatePagedReponse<PbxServerDto>(pagedData, validPageFilter, totalRecords, _uris, route);
            return Ok(pagedResponse);
        }

        /// <summary>
        /// Allows the user to create a new PbxServer in the system.
        /// </summary>
        /// <param name="pbxServer"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult<PbxServerDto>> Create(PbxServerDto pbxServer)
        {
            if (await _rss.PbxServerExists(pbxServer))
            {
                return BadRequest();
            }

            var _pbxServer = await _rss.CreatePbxServer(pbxServer);

            return _pbxServer != null ? Ok(new Response<PbxServerDto>(_pbxServer, "New PbxServer was Created Successfully.")) : BadRequest();
        }

        /// <summary>
        /// Allows the user to get PbxServer by machine name
        /// </summary>
        /// <param name="machineName"></param>
        /// <returns></returns>
        [HttpGet("{machineName}")]
        public async Task<ActionResult<PbxServerDto>> Get(string machineName)
        {
            var pbxServer = await _rss.GetPbxServerByName(machineName);
            return pbxServer != null ? Ok(new Response<PbxServerDto>(pbxServer)) : NotFound();
        }

        /// <summary>
        /// Allows the user to update PbxServer
        /// </summary>
        /// <param name="machineName"></param>
        /// <param name="pbxServer"></param>
        /// <returns></returns>
        [HttpPut("{machineName}")]
        public async Task<ActionResult<PbxServerDto>> Update(string machineName, PbxServerDto pbxServer)
        {
            if (!await _rss.PbxServerExistsByName(machineName))
            {
                return NotFound();
            }

            var server = await _rss.UpdatePbxServer(machineName, pbxServer);

            return server != null ? Ok(new Response<PbxServerDto>(server, "PbxServer was Updated Successfully.")) : BadRequest();
        }

        /// <summary>
        /// Allows the user to delete the PbxServer
        /// </summary>
        /// <param name="machineName"></param>
        /// <returns></returns>
        [HttpDelete("{machineName}")]
        public async Task<IActionResult> Delete(string machineName)
        {
            if (!await _rss.PbxServerExistsByName(machineName))
            {
                return NotFound();
            }

            return await _rss.DeletePbxServer(machineName) ? NoContent() : BadRequest();
        }
    }
}
