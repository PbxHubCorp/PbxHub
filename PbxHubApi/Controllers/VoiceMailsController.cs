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
        public async Task<ActionResult<List<VoiceMailDto>>> GetList(
            [FromRoute] int userId, [FromQuery] VoiceMailListParameters parameters)
        {
            var response = await _vms.GetVoiceMailList(userId, parameters.PageNumber, parameters.PageSize, parameters.ShowArchived);

            if (response.Succeeded)
            {
                var result = PaginationHelper.CreatePagedReponse(response.Data.Items,
                    new PaginationFilter(parameters.PageNumber, parameters.PageSize),
                    response.Data.TotalRecords, _uris, Request.Path.Value);

                return Ok(result);
            }

            var errorResult = new PagedResponse<List<VoiceMailDto>>(default, parameters.PageNumber, parameters.PageSize)
            {
                Succeeded = false,
                Error = response.Error
            };

            return BadRequest(errorResult);
        }


        /// <summary>
        /// Allows the user to change the archive value for a voice mail.
        /// </summary>
        /// <param name="soundKey"></param>
        /// <param name="voiceMail"></param>
        /// <returns></returns>
        [HttpPut("ToggleArchive/{soundKey}")]
        public async Task<ActionResult<Response<bool>>> ToggleArchive([FromRoute] Guid soundKey, [FromBody] VoiceMailDto voiceMail)
        {
            var response = await _vms.ToggleArchiveVoiceMail(soundKey);

            if (response.Succeeded) return Ok(response);

            return NotFound(response);
        }

        /// <summary>
        /// Returns The SoundData in .Wav Format with an 8000Hz SampleRate 
        /// </summary>
        /// <param name="soundKey"></param>
        /// <returns></returns>
        [HttpGet("GetSoundData/{soundKey}")]
        public async Task<ActionResult<Response<SoundData>>> GetSoundData([FromRoute] Guid soundKey)
        {
            var response = await _vms.GetSoundFile(soundKey);

            if (response.Succeeded) return Ok(response);

            return NotFound(response);
        }

        /// <summary>
        /// Allows the user to mark a voice mail as played. (no longer new)
        /// </summary>
        /// <param name="soundKey"></param>
        /// <param name="voiceMail"></param>
        /// <returns></returns>
        [HttpPut("MarkAsPlayed/{soundKey}")]
        public async Task<ActionResult<Response<bool>>> MarkAsPlayed([FromRoute] Guid soundKey, [FromBody] VoiceMailDto voiceMail)
        {
            var response = await _vms.MarkAsPlayed(soundKey);

            if (response.Succeeded) return Ok(response);

            return NotFound(response);
        }
    }
}
