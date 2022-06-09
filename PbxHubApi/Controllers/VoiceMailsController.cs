using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PbxHub.Shared.Wrappers;
using PbxHubApi.Common.SoundModels;
using PbxHubApi.Common.VoiceMailModels;
using PbxHubApi.Filters;
using PbxHubApi.Helpers;
using PbxHubApi.Services;
using System;
using System.Collections.Generic;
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
            [FromRoute] int userId, [FromQuery] VoiceMailListParameters parameters)
        {
            if (!await _us.PhoneUserExistsById(userId))
            {
                return NotFound();
            }

            var route = Request.Path.Value;
            var validPageFilter = new PaginationFilter(parameters.PageNumber, parameters.PageSize);
            var (pagedData, totalRecords) = await _vms.GetVoiceMailList(userId, validPageFilter.PageNumber, validPageFilter.PageSize, parameters.ShowArchived);
            var pagedResponse = PaginationHelper.CreatePagedReponse<VoiceMailDto>(pagedData, validPageFilter, totalRecords, _uris, route);
            return Ok(pagedResponse);
        }

        [HttpPut("{soundKey}")]
        public async Task<ActionResult<Response<bool>>> ArchiveVoiceMail(Guid soundKey)
        {
            var response = await _vms.ArchiveVoiceMail(soundKey);

            if (response.Succeeded) return Ok(response);

            return NotFound(response);
        }

        [HttpGet("GetSoundData/{soundKey}")]
        public async Task<ActionResult<Response<SoundData>>> GetSoundData([FromRoute] Guid soundKey)
        {
            var response = await _vms.GetSoundFile(soundKey);

            if (response.Succeeded) return Ok(response);

            return NotFound(response);
        }
    }
}
