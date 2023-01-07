using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PbxHub.Shared.Wrappers;
using PbxHubApi.Common.SoundModels;
using PbxHubApi.Helpers;
using PbxHubApi.Services;
using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;

namespace PbxHubApi.Controllers
{
    /// <summary>
    /// Manage the Sound files for greeting in AutoAttendant
    /// </summary>
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class SoundFilesController : ControllerBase
    {
        private readonly ISoundFileService _sfs;

        public SoundFilesController(
            ISoundFileService sfs)
        {
            _sfs = sfs;
        }

        /// <summary>
        /// Upload the sound file
        /// </summary>
        /// <param name="clientId"></param>
        /// <param name="soundData"></param>
        /// <returns></returns>
        [Route("Upload/{clientId}")]
        [HttpPost, DisableRequestSizeLimit]
        public async Task<ActionResult<SoundFileDto>> Upload(
            [FromRoute] int clientId, [FromBody] SoundData soundData)
        {

            try
            {

                var sound = SoundFileHelper.ProcessIncomingAudioData(soundData);
                var newFileName = soundData.FileName.Remove(soundData.FileName.IndexOf('.'));
                var sfDto = await _sfs.CreateSoundFile(clientId, newFileName, sound);

                return sfDto != null ? Ok(new Response<SoundFileDto>(sfDto, "The Sound File is Uploaded Successfully.")) :
                        Ok(new Response<SoundFileDto>(null, "The Sound File is Unsupported Format."));

            }
            catch (Exception ex)
            {
                return BadRequest(PbxHub.Shared.Wrappers.Response.Failed($"Internal server error: {ex}"));
                //return StatusCode(StatusCodes.Status500InternalServerError, $"Internal server error: {ex}");
            }
        }

        /// <summary>
        /// Get SoundFile by Id
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        [HttpGet("{Id}")]
        public async Task<ActionResult<SoundFileDto>> Get(
            [FromRoute] int Id)
        {
            if (!await _sfs.SoundFileExistById(Id))
            {
                return NotFound();
            }

            var soundFile = await _sfs.GetSoundFileById(Id);

            return soundFile != null ? Ok(new Response<SoundFileDto>(soundFile)) : BadRequest();
        }

        /// <summary>
        /// Get Sound Data with soundId
        /// </summary>
        /// <param name="soundId"></param>
        /// <returns></returns>
        [HttpGet("SoundData/{soundId}")]
        public async Task<ActionResult<SoundData>> GetSoundData(
            [FromRoute] Guid soundId)
        {
            if (!await _sfs.SoundFileExistBySoundId(soundId))
            {
                return NotFound();
            }

            var soundData = await _sfs.GetSoundData(soundId);

            return soundData != null ? Ok(new Response<SoundData>(soundData)) : BadRequest();
        }

        /// <summary>
        /// Delete the SoundFile by SoundId
        /// </summary>
        /// <param name="soundId"></param>
        /// <returns></returns>
        [HttpDelete("{soundId}")]
        public async Task<ActionResult> Delete(
            [FromRoute] Guid soundId)
        {
            if (!await _sfs.SoundFileExistBySoundId(soundId))
            {
                return NotFound();
            }

            return await _sfs.DeleteSoundFile(soundId) ? NoContent() : BadRequest();
        }

        /// <summary>
        /// Download the Sound File
        /// </summary>
        /// <param name="soundId"></param>
        /// <returns></returns>
        [HttpGet("Download/{soundId}")]
        public async Task<IActionResult> Download(
            [FromRoute] Guid soundId)
        {
            HttpResponseMessage response = new HttpResponseMessage(HttpStatusCode.OK);

            var soundFile = await _sfs.GetSoundFileBySoundId(soundId);
            if (soundFile == null)
            {
                return NotFound();
            }

            var soundData = await _sfs.GetSoundData(soundId);
            if (soundData == null)
            {
                return BadRequest();
            }

            return File(soundData.Data, "audio/wav", soundFile.SoundFile);
        }
    }
}
