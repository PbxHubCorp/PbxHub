using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using PbxHubApi.Common.VoiceMailModels;
using PbxHubApi.Services;
using PbxHubApi.Filters;
using PbxHubApi.Helpers;
using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;

namespace PbxHubApi.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class VoiceMailsController : ControllerBase
    {
        private readonly IUserService _us;
        private readonly IVoiceMailService _vms;
        private readonly IUriService _uris;

        public VoiceMailsController(IUserService us, IVoiceMailService vms, IUriService uris)
        {
            _us = us;
            _vms = vms;
            _uris = uris;
        }

        [HttpGet("{userId}")]
        public async Task<ActionResult<IEnumerable<VoiceMailDto>>> GetList(
            [FromRoute] int userId, [FromQuery] PaginationFilter pageFilter)
        {
            if (!await _us.PhoneUserExistsById(userId))
            {
                return NotFound();
            }

            var route = Request.Path.Value;
            var validPageFilter = new PaginationFilter(pageFilter.PageNumber, pageFilter.PageSize);
            var (pagedData, totalRecords) = await _vms.GetVoiceMailList(userId, validPageFilter.PageNumber, validPageFilter.PageSize);
            var pagedResponse = PaginationHelper.CreatePagedReponse<VoiceMailDto>(pagedData, validPageFilter, totalRecords, _uris, route);
            return Ok(pagedResponse);
        }
    }
}
