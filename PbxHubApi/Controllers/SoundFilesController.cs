using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.IO;
using System.Collections.Generic;
using System.Net.Http.Headers;
using PbxHubApi.Filters;
using PbxHubApi.Helpers;
using PbxHubApi.Services;
using PbxHubApi.Wrappers;
using PbxHubApi.Common.DtoModels;
using PbxHubApi.Common.SoundModels;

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
        private readonly IUriService _uris;

        public SoundFilesController(ISoundFileService sfs, IUriService uris)
        {
            _sfs = sfs;
            _uris = uris;
        }

        /// <summary>
        /// Upload the sound file
        /// </summary>
        /// <param name="clientId"></param>
        /// <returns></returns>
        [Route("Upload/{clientId}")]
        [HttpPost, DisableRequestSizeLimit]
        public async Task<ActionResult<SoundFileDto>> Upload(int clientId)
        {
            try
            {
                var formCollection = await Request.ReadFormAsync();
                var file = formCollection.Files.First();

                var folderName = Path.Combine("StaticFiles", "Sounds");                
                var pathToSave = Path.Combine(Directory.GetCurrentDirectory(), folderName);
                if (Directory.Exists(pathToSave) == false)
                {
                    Directory.CreateDirectory(pathToSave);
                }

                if (file.Length > 0)
                {
                    var fileName = ContentDispositionHeaderValue.Parse(file.ContentDisposition).FileName.Trim('"');
                    var inputPath = Path.Combine(pathToSave, fileName);
                    var outputPath = Path.Combine(pathToSave, "result.wav");

                    using (var stream = new FileStream(inputPath, FileMode.Create))
                    {
                        file.CopyTo(stream);
                        stream.Close();
                    }

                    int ret = Native.ConvertSound(inputPath, outputPath);

                    using (var target = new MemoryStream())
                    using (var fs = new FileStream(outputPath, FileMode.Open, FileAccess.Read))
                    {
                        byte[] bytes = new byte[fs.Length];
                        fs.Read(bytes, 0, (int)fs.Length);
                        target.Write(bytes, 0, (int)fs.Length);
                        fs.Close();
                        var sfDto = await _sfs.CreateSoundFile(clientId, fileName, target);

                        System.IO.File.Delete(inputPath);
                        System.IO.File.Delete(outputPath);

                        return sfDto != null ? Ok(new Response<SoundFileDto>(sfDto)) : BadRequest();
                    }
                }
                else
                {
                    return BadRequest();
                }
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Internal server error: {ex}");
            }
        }

        /// <summary>
        /// Get SoundFile by Id
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        [HttpGet("{Id}")]
        public async Task<ActionResult<SoundFileDto>> Get(int Id)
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
        public async Task<ActionResult<SoundData>> GetSoundData(Guid soundId)
        {
            if (!await _sfs.SoundFileExistBySoundId(soundId))
            {
                return NotFound();
            }

            var soundData = await _sfs.GetSoundData(soundId);

            return soundData != null ? Ok(new Response<SoundData>(soundData)) : BadRequest();
        }
    }
}
