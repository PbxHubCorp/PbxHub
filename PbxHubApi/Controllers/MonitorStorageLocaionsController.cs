using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PbxHubApi.Filters;
using PbxHubApi.Helpers;
using PbxHubApi.Services;
using PbxHubApi.Wrappers;
using PbxHubApi.Common.MaintenanceModels;

namespace PbxHubApi.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class MonitorStorageLocaionsController : ControllerBase
    {
        private readonly IMonitorStorageLocatioinService _msls;
        private readonly IUriService _uris;

        public MonitorStorageLocaionsController(IMonitorStorageLocatioinService msls, IUriService uris)
        {
            _msls = msls;
            _uris = uris;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<MonitorStorageLocationDto>>> GetMonitorStorageLocations([FromQuery] PaginationFilter pageFilter, [FromQuery] SearchFilter searchFilter)
        {
            var route = Request.Path.Value;
            var validPageFilter = new PaginationFilter(pageFilter.PageNumber, pageFilter.PageSize);
            var validSearchFilter = new SearchFilter(searchFilter.SearchText);
            var (pagedData, totalRecords) = await _msls.GetMonitorStorageLocations(validPageFilter.PageNumber, validPageFilter.PageSize, validSearchFilter.SearchText);
            var pagedResponse = PaginationHelper.CreatePagedReponse<MonitorStorageLocationDto>(pagedData, validPageFilter, totalRecords, _uris, route);
            return Ok(pagedResponse);
        }
    }
}
