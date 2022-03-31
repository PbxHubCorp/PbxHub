using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using PbxHub.Shared.Wrappers;
using PbxHubApi.Common.CampaignsModels;
using PbxHubApi.Common.NumberRouteModels;
using PbxHubApi.Filters;
using PbxHubApi.Helpers;
using PbxHubApi.Services;
using PbxHubApi.Wrappers;

namespace PbxHubApi.Controllers
{
    [Authorize]
    [Route("api/[controller]/{clientId}")]
    [ApiController]
    public class CampaignsController : ControllerBase
    {
        private readonly ICampaignService _campaignService;
        private readonly IUriService _uris;

        public CampaignsController(ICampaignService campaignService, IUriService uris)
        {
            _campaignService = campaignService;
            _uris = uris;
        }

        [HttpGet]
        public async Task<ActionResult<List<Campaign>>> Get([FromRoute] int clientId,
            [FromQuery] CampaignListParameters parameters)
        {
            var route = Request.Path.Value;
            var response = await _campaignService.GetCampaignsForClientAsync(clientId, parameters);


            if (response.Succeeded)
            {
                var result = PaginationHelper.CreatePagedReponse(response.Data.Items,
                    new PaginationFilter(parameters.PageNumber, parameters.PageSize),
                    response.Data.TotalRecords, _uris, route);
                
                return Ok(result);
            }
                
            var errorResult = new PagedResponse<List<Campaign>>(default, parameters.PageNumber, parameters.PageSize)
            {
                Succeeded = false,
                Error = response.Error
            };

            return Ok(errorResult);
        }

        [HttpGet("{campaignId:int}")]
        public async Task<ActionResult> GetById([FromRoute] int clientId, [FromRoute] int campaignId)
        {
            var response = await _campaignService.GetByIdAsync(clientId, campaignId);
            return Ok(response);
        }

        [HttpPost]
        public async Task<ActionResult<int>> Post([FromRoute] int clientId, [FromBody] AddEditCampaign model)
        {
            if (clientId != model.ClientId) return BadRequest("Campaign ClientId does not match route ClientId");

            var response = await _campaignService.SaveAsync(model);
            return Ok(response);
        }

        [HttpDelete("{campaignId:int}")]
        public async Task<ActionResult> Delete([FromRoute] int clientId, [FromRoute] int campaignId)
        {
            var response = await _campaignService.DeleteAsync(clientId, campaignId);
            return Ok(response);
        }
    }
}