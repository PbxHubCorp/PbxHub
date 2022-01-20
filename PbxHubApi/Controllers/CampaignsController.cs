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
        private readonly ICampaignService _campaignService;

        public CampaignsController(ICampaignService campaignService)
        {
            _campaignService = campaignService;
        }

        [HttpGet("{clientId}")]
        public async Task<ActionResult<List<Campaign>>> Get([FromRoute] int clientId)
        {
            var response = await _campaignService.GetCampaignsForClientAsync(clientId);
            return Ok(response);
        }

        [HttpPost("{clientId}")]
        public async Task<ActionResult<int>> Post([FromRoute] int clientId, [FromBody] AddEditCampaign model)
        {
            if (clientId != model.ClientId) return BadRequest("Campaign ClientId does not match route ClientId");
            
            var response = await _campaignService.SaveAsync(model);
            return Ok(response);
        }
    }
}