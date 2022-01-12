using System;
using Microsoft.AspNetCore.Mvc;
using PbxHubApi.Wrappers;
using System.Collections.Generic;
using System.Threading.Tasks;
using PbxHubApi.Common.CampaignsModels;
using PbxHubApi.Services;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace PbxHubApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CampaignsController : ControllerBase
    {
        private readonly ICampaignsService _campaignsService;

        public CampaignsController(ICampaignsService campaignsService)
        {
            _campaignsService = campaignsService;
        }

        // GET: api/<DialPlanCampaignsController>
        [HttpGet("{clientId}")]
        public async Task<ActionResult<List<Campaign>>> Get([FromRoute] int clientId)
        {
            var response = await _campaignsService.GetCampaignsForClientAsync(clientId);

            return response.Succeeded
                ? Ok(response)
                : BadRequest(response.Error);
        }
    }
}