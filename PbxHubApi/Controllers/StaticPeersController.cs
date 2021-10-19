using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using PbxHubApi.Filters;
using PbxHubApi.Helpers;
using PbxHubApi.Services;
using PbxHubApi.Wrappers;
using PbxHubApi.Common.StaticPeerModels;

namespace PbxHubApi.Controllers
{
    /// <summary>
    /// Used by admins to add and remove Static Peers from the system.
    /// </summary>
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class StaticPeersController : ControllerBase
    {
        private readonly IStaticPeerService _sps;
        private readonly IUriService _uris;

        /// <summary>
        ///  Allows the user to add edit and remove Static Peers from the system.
        /// </summary>
        public StaticPeersController(IStaticPeerService sps, IUriService uris)
        {
            _sps = sps;
            _uris = uris;
        }

        /// <summary>
        /// Get the list of StaticPeers
        /// </summary>
        /// <param name="pageFilter"></param>
        /// <param name="searchFilter"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<StaticPeerDto>>> GetStaticPeers([FromQuery] PaginationFilter pageFilter, [FromQuery] SearchFilter searchFilter)
        {
            var route = Request.Path.Value;
            var validPageFilter = new PaginationFilter(pageFilter.PageNumber, pageFilter.PageSize);
            var validSearchFilter = new SearchFilter(searchFilter.SearchText);
            var (pagedData, totalRecords) = await _sps.GetStaticPeers(validPageFilter.PageNumber, validPageFilter.PageSize, validSearchFilter.SearchText);
            var pagedResponse = PaginationHelper.CreatePagedReponse<StaticPeerDto>(pagedData, validPageFilter, totalRecords, _uris, route);
            return Ok(pagedResponse);
        }

        [HttpPost]
        public async Task<ActionResult<StaticPeerDto>> Create(StaticPeerDto staticPeer)
        {
            if (await _sps.StaticPeerExists(staticPeer))
            {
                return BadRequest();
            }

            var _staticPeer = await _sps.CreateStaticPeer(staticPeer);
            return _staticPeer != null ? Ok(new Response<StaticPeerDto>(_staticPeer, "New StaticPeer was Created Successfully.")) : BadRequest();
        }
    }
}
