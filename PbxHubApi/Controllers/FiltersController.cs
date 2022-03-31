using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Threading.Tasks;
using PbxHub.Shared.Wrappers;
using PbxHubApi.Wrappers;
using PbxHubApi.Services;
using PbxHubApi.Services.Reporting;
using PbxHubApi.Common.ReportingModels;

namespace PbxHubApi.Controllers
{
    /// <summary>
    /// Allows the user to manage the Filters
    /// </summary>
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class FiltersController : ControllerBase
    {
        private readonly IFiltersService _fs;
        private readonly IClientService _cs;

        public FiltersController(
            IFiltersService fs, IClientService cs)
        {
            _fs = fs;
            _cs = cs;
        }

        /// <summary>
        /// Create the new Filter with Client ID
        /// </summary>
        /// <param name="clientId"></param>
        /// <param name="filterDto"></param>
        /// <returns></returns>
        [HttpPost("{clientId}")]
        public async Task<ActionResult<FilterDto>> Create(
            [FromRoute] int clientId, [FromBody] FilterDto filterDto)
        {
            if (!await _cs.ClientExistsById(clientId))
            {
                return NotFound();
            }

            var filter = await _fs.CreateFilter(clientId, filterDto);

            return filter != null ? Ok(new Response<FilterDto>(filter, "New Filter was Created Successfully.")) : BadRequest();
        }

        /// <summary>
        /// Get the Filter by ID
        /// </summary>
        /// <param name="filterId"></param>
        /// <returns></returns>
        [HttpGet("{filterId}")]
        public async Task<ActionResult<FilterDto>> Get(
            [FromRoute] int filterId)
        {
            if (!await _fs.FilterExistsById(filterId))
            {
                return NotFound();
            }

            var filter = await _fs.GetFilterById(filterId);
            return filter != null ? Ok(new Response<FilterDto>(filter)) : NotFound();
        }


        /// <summary>
        /// Delete the Filter with ID
        /// </summary>
        /// <param name="filterId"></param>
        /// <returns></returns>
        [HttpDelete("{filterId}")]
        public async Task<IActionResult> Delete(
            [FromRoute] int filterId)
        {
            if (!await _fs.FilterExistsById(filterId))
            {
                return NotFound();
            }

            return await _fs.DeleteFilter(filterId) ? NoContent() : BadRequest();
        }
    }
}
