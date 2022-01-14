using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using PbxHubApi.Common.CampaignsModels;
using PbxHubApi.Services;

namespace PbxHubApi.Controllers
{
    [Authorize]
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
            return Ok(response);
        }

        [HttpPost("{clientId}")]
        public async Task<ActionResult<int>> Post([FromRoute] int clientId, [FromBody] AddEditCampaign model)
        {
            var response = await _campaignsService.SaveAsync(clientId, model);
            return Ok(response);
        }
    }
}