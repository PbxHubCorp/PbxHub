using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using PbxHubApi.Services;
using System;
using System.Threading.Tasks;
using PbxHub.Shared.Wrappers;
using System.Collections.Generic;
using PbxHubApi.Common.PbxControlModels;

namespace PbxHubApi.Controllers
{
    /// <summary>
    /// Allows Customers to use the PbxControl Methods
    /// </summary>
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class PbxControlController : Controller
    {
        private readonly IPbxControlService _pcs;
        private readonly IClientService _cs;
        private readonly IUriService _uris;
        private readonly IPbxServerService _pss;

        /// <summary>
        /// Allows Customers to use the PbxControl Methods
        /// </summary>
        public PbxControlController(
            IPbxControlService pcs, IClientService cs, IUriService uris, IPbxServerService pss)
        {
            _pcs = pcs;
            _cs = cs;
            _uris = uris;
            _pss = pss;
        }


        /// <summary>
        /// Allows the user to get a list of peers that are connected to the specified server
        /// </summary>
        /// <param name="machineName"></param>
        /// <returns></returns>
        [HttpGet("Peers/{machineName}")]
        public async Task<ActionResult<List<string>>> Getpeers(
            [FromRoute] string machineName)
        {
            if (!await _pss.PbxServerExistsByName(machineName))
            {
                return NotFound();
            }
            var ret = await _pcs.GetPeers(machineName);

            return ret != null ? Ok(new Response<List<string>>(ret, "Pbx Peers Returned Successfully")) : BadRequest();
        }

        /// <summary>
        /// Adds Phone Numbers to a Dialer Campaign and re-activates the Campaign if needed
        /// </summary>
        /// <param name="insertOutboundDialPlanPhoneNumbers"></param>
        /// <returns></returns>
        [HttpPost("OutboundDialPlanAddNumbers")]
        public async Task<ActionResult<List<long>>> OutboundDialPlanAddNumbers(
           InsertOutboundDialPlanPhoneNumbers insertOutboundDialPlanPhoneNumbers)
        {
            var endppoint = HttpContext.GetEndpoint();
            var ret = await _pcs.InsertOutboundDialPlanPhoneNumbers(insertOutboundDialPlanPhoneNumbers);

            return ret.Count > 1 ? Ok(new Response<List<long>>(ret, "Numbers Added")) :
                BadRequest(new Response<List<long>>(ret, "No Numbers Added"));
        }

        /// <summary>
        /// Adds Phone Numbers to a Dialer Campaign and re-activates the Campaign if needed
        /// </summary>
        /// <param name="outboundDialPlanInformation"></param>
        /// <returns></returns>
        [HttpPost("StartOutboundDialPlan")]
        public async Task<ActionResult<OutboundDialPlanReturn>> StartOutboundDialPlan(
           OutboundDialPlanInformation outboundDialPlanInformation)
        {
            var endpoint = HttpContext.Connection.RemoteIpAddress;
            var ret = await _pcs.StartOutboundDialPlan(outboundDialPlanInformation, endpoint);

            return ret.Succeeded ? Ok(ret) :
                BadRequest(ret);
        }
    }
}
