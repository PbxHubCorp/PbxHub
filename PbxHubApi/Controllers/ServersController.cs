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
    /// Used by admins to add and remove numbers from the system.
    /// </summary>
    [Authorize]
    [Route("api/[controller]")] //May also be used eventually for ordering numbers and assiging e911 address's as well. 
    [ApiController]
    public class ServersController : ControllerBase
    {
        private readonly IServerService _rss;
        private readonly IClientService _cs;
        private readonly IUriService _uris;

        /// <summary>
        /// Allows the user to route inbound calls based on the callerid and phone number dialed. As well as created outbound callerid pools to be used by dialplans or users.
        /// </summary>
        public ServersController(IServerService rss, IClientService cs, IUriService uris)
        {
            _rss = rss;
            _cs = cs;
            _uris = uris;
        }

        /// <summary>
        ///  Gets all CallFlows for the specified client.
        /// </summary>
        /// <param name="pageFilter"></param>
        /// <param name="searchFilter"></param>
        /// <returns></returns>
        [HttpGet("Servers")]
        public async Task<ActionResult<IEnumerable<Server>>> GetServers([FromQuery] PaginationFilter pageFilter, [FromQuery] SearchFilter searchFilter)
        {
            var route = Request.Path.Value;
            var validPageFilter = new PaginationFilter(pageFilter.PageNumber, pageFilter.PageSize);
            var validSearchFilter = new SearchFilter(searchFilter.SearchText);
            var (pagedData, totalRecords) = await _rss.GetServers(validPageFilter.PageNumber, validPageFilter.PageSize, validSearchFilter.SearchText);
            var pagedResponse = PaginationHelper.CreatePagedReponse<Server>(pagedData, validPageFilter, totalRecords, _uris, route);
            return Ok(pagedResponse);
        }


    }
}
