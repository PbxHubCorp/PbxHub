using System;
using Microsoft.AspNetCore.Mvc;
using PbxHubApi.Wrappers;
using System.Collections.Generic;
using System.Threading.Tasks;
using PbxHubApi.Common.DialPlanCampaignsModels;
using PbxHubApi.Services;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace PbxHubApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DialPlanCampaignsController : ControllerBase
    {
        private readonly IDialPlanCampaignsService _dialPlanCampaignsService;

        public DialPlanCampaignsController(IDialPlanCampaignsService dialPlanCampaignsService)
        {
            _dialPlanCampaignsService = dialPlanCampaignsService;
        }

        // GET: api/<DialPlanCampaignsController>
        [HttpGet("{clientId}")]
        public async Task<ActionResult<List<DialPlanCampaign>>> Get([FromRoute] int clientId)
        {
            var response = await _dialPlanCampaignsService.GetDialPlanCampaigns(clientId);

            return response.Succeeded
                ? Ok(response)
                : BadRequest(response.Error);
        }
    }
}