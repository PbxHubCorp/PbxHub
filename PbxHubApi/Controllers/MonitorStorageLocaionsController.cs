using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using PbxHub.Shared.Wrappers;
using PbxHubApi.Filters;
using PbxHubApi.Helpers;
using PbxHubApi.Services;
using PbxHubApi.Wrappers;
using PbxHubApi.Common.MaintenanceModels;

namespace PbxHubApi.Controllers
{
    /// <summary>
    /// Used by admins to add and remove MonitorStorageLocation from the system.
    /// </summary>
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class MonitorStorageLocaionsController : ControllerBase
    {
        private readonly IMonitorStorageLocatioinService _msls;
        private readonly IUriService _uris;

        /// <summary>
        /// Allows the user to add edit and remove MonitorStorageLocation from the system.
        /// </summary>
        public MonitorStorageLocaionsController(
            IMonitorStorageLocatioinService msls, IUriService uris)
        {
            _msls = msls;
            _uris = uris;
        }

        /// <summary>
        /// Get the list of MonitorStorageLocations
        /// </summary>
        /// <param name="pageFilter"></param>
        /// <param name="searchFilter"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MonitorStorageLocationDto>>> GetMonitorStorageLocations(
            [FromQuery] PaginationFilter pageFilter, [FromQuery] SearchFilter searchFilter)
        {
            var route = Request.Path.Value;
            var validPageFilter = new PaginationFilter(pageFilter.PageNumber, pageFilter.PageSize);
            var validSearchFilter = new SearchFilter(searchFilter.SearchText);
            var (pagedData, totalRecords) = await _msls.GetMonitorStorageLocations(validPageFilter.PageNumber, validPageFilter.PageSize, validSearchFilter.SearchText);
            var pagedResponse = PaginationHelper.CreatePagedReponse<MonitorStorageLocationDto>(pagedData, validPageFilter, totalRecords, _uris, route);
            return Ok(pagedResponse);
        }

        /// <summary>
        /// Create new MonitorStorageLocation
        /// </summary>
        /// <param name="monitorStorageLocationDto"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult<MonitorStorageLocationDto>> Create(
            [FromBody] MonitorStorageLocationDto monitorStorageLocationDto)
        {
            if (await _msls.MonitorStorageLocationExists(monitorStorageLocationDto))
            {
                return BadRequest();
            }

            var _monitorStorageLocationDto = await _msls.CreateMonitorStorageLocation(monitorStorageLocationDto);
            return _monitorStorageLocationDto != null ? Ok(new Response<MonitorStorageLocationDto>(_monitorStorageLocationDto, "New MonitorStorageLocation was Created Succesffuly.")) : BadRequest();
        }

        /// <summary>
        /// Get the MonitorStorageLocation by Id
        /// </summary>
        /// <param name="monitorStorageLocationId"></param>
        /// <returns></returns>
        [HttpGet("{monitorStorageLocationId}")]
        public async Task<ActionResult<MonitorStorageLocationDto>> Get(
            [FromRoute] int monitorStorageLocationId)
        {
            if (!await _msls.MonitorStorageLocationExistsById(monitorStorageLocationId))
            {
                return NotFound();
            }

            var monitorStorageLocation = await _msls.GetMonitorStorageLocationById(monitorStorageLocationId);
            return monitorStorageLocation != null ? Ok(new Response<MonitorStorageLocationDto>(monitorStorageLocation)) : NotFound();
        }

        /// <summary>
        /// Update the MonitorStorageLocation
        /// </summary>
        /// <param name="monitorStorageLocationId"></param>
        /// <param name="monitorStorageLocationDto"></param>
        /// <returns></returns>
        [HttpPut("{monitorStorageLocationId}")]
        public async Task<ActionResult<MonitorStorageLocationDto>> Update(
            [FromRoute] int monitorStorageLocationId, [FromBody] MonitorStorageLocationDto monitorStorageLocationDto)
        {
            if (!await _msls.MonitorStorageLocationExistsById(monitorStorageLocationId))
            {
                return NotFound();
            }

            if (monitorStorageLocationId != monitorStorageLocationDto.MonitorStorageLocationId)
            {
                return BadRequest();
            }

            var _monitorStorageLocationDto = await _msls.UpdateMonitorStorageLocation(monitorStorageLocationId, monitorStorageLocationDto);
            return _monitorStorageLocationDto != null ? Ok(new Response<MonitorStorageLocationDto>(_monitorStorageLocationDto, "MonitorStorageLocation was Updated Successfully.")) : BadRequest();
        }

        /// <summary>
        /// Delete the MonitorStorageLocation
        /// </summary>
        /// <param name="monitorStorageLocationId"></param>
        /// <returns></returns>
        [HttpDelete("{monitorStorageLocationId}")]
        public async Task<IActionResult> Delete(
            [FromRoute] int monitorStorageLocationId)
        {
            if (!await _msls.MonitorStorageLocationExistsById(monitorStorageLocationId))
            {
                return NotFound();
            }

            return await _msls.DeleteMonitorStorageLocation(monitorStorageLocationId) ? NoContent() : BadRequest();
        }
    }
}
