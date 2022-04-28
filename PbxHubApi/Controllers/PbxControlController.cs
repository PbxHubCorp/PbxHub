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
        private readonly IPbxServerService _pss;
        private readonly ICallRecordingService _crs;

        /// <summary>
        /// Allows Customers to use the PbxControl Methods
        /// </summary>
        public PbxControlController(
            IPbxControlService pcs, IPbxServerService pss, ICallRecordingService crs)
        {
            _pcs = pcs;
            _pss = pss;
            _crs = crs;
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

            return ret.Succeeded ? Ok(ret) : BadRequest(ret);
        }

        /// <summary>
        /// get call recording 
        /// </summary>
        /// <param name="cdrid"></param>
        /// <param name="ChannelId"></param>
        /// <returns></returns>
        [HttpGet("channelid={ChannelId}/cdrid={cdrid}")]
        public async Task<IActionResult> GetCallRecordings([FromRoute] int cdrid, [FromRoute] Guid ChannelId)
        {
            var downloadname = ChannelId.ToString().Replace("-", "").Replace(" ", "_").Replace(".", "_");
            var data = await _crs.GetCallRecording(cdrid, ChannelId, downloadname);
            return data.Length == 0 ? BadRequest() : File(data, "audio/wav", $"{downloadname}.wav");
        }
    }
}
