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
        private readonly IAutoAttendantService _aas;
        private readonly IUriService _uris;

        public SoundFilesController(ISoundFileService sfs, IAutoAttendantService aas, IUriService uris)
        {
            _sfs = sfs;
            _aas = aas;
            _uris = uris;
        }

        [HttpGet("{clientId}")]
        public async Task<ActionResult<IEnumerable<SoundFileDto>>> GetList(int clientId, [FromQuery] PaginationFilter pageFilter, [FromQuery] SearchFilter searchFilter)
        {
            var route = Request.Path.Value;
            var validPageFilter = new PaginationFilter(pageFilter.PageNumber, pageFilter.PageSize);
            var validSearchFilter = new SearchFilter(searchFilter.SearchText);
            var (pagedData, totalRecords) = await _sfs.GetSoundList(clientId, validPageFilter.PageNumber, validPageFilter.PageSize, validSearchFilter.SearchText);
            var pagedResponse = PaginationHelper.CreatePagedReponse<SoundFileDto>(pagedData, validPageFilter, totalRecords, _uris, route);
            return Ok(pagedResponse);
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
        /// Assign the Sound to the AutoAttendant
        /// </summary>
        /// <param name="autoAttendantId"></param>
        /// <param name="type"></param>
        /// <param name="soundFile"></param>
        /// <returns></returns>
        [HttpPut("AssignSound/{autoAttendantId}")]
        public async Task<ActionResult<GreetingSound>> AssignGreetingSound(int autoAttendantId, [FromQuery] GreetingType type, [FromBody] SoundFileDto soundFile)
        {
            if (!await _sfs.SoundFileExist(soundFile))
            {
                return NotFound();
            }

            if (!await _aas.AutoAttendantExistsById(autoAttendantId))
            {
                return NotFound();
            }

            var greetingSound = await _aas.SetGreetingSound(autoAttendantId, type, soundFile);

            return greetingSound != null ? Ok(new Response<GreetingSound>(greetingSound)) : BadRequest();
        }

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
