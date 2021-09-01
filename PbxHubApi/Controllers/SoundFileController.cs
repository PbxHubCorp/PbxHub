using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.IO;
using System.Net.Http.Headers;
using PbxHubApi.Services;
using PbxHubApi.Wrappers;
using PbxHubApi.Common.DtoModels;

namespace PbxHubApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SoundFileController : ControllerBase
    {
        private readonly ISoundFileService _sfs;

        public SoundFileController(ISoundFileService sfs)
        {
            _sfs = sfs;
        }

        [Route("Upload/{clientId}")]
        [HttpPost, DisableRequestSizeLimit]
        public async Task<ActionResult<SoundFileDto>> Upload(int clientId)
        {
            try
            {
                var formCollection = await Request.ReadFormAsync();
                var file = formCollection.Files.First();

                //var folderName = Path.Combine("StaticFiles", "Sounds");                
                //var pathToSave = Path.Combine(Directory.GetCurrentDirectory(), folderName);
                //if (Directory.Exists(pathToSave) == false)
                //{
                //    Directory.CreateDirectory(pathToSave);
                //}

                if (file.Length > 0)
                {
                    var fileName = ContentDispositionHeaderValue.Parse(file.ContentDisposition).FileName.Trim('"');
                    //var fullPath = Path.Combine(pathToSave, fileName);
                    //var dbPath = Path.Combine(folderName, fileName);

                    /*using (var stream = new FileStream(fullPath, FileMode.Create))
                    {
                        file.CopyTo(stream);
                        stream.Close();
                    }*/

                    using (var target = new MemoryStream())
                    //using (FileStream fs = new FileStream(fullPath, FileMode.Open, FileAccess.Read))
                    {
                        //byte[] bytes = new byte[fs.Length];
                        //fs.Read(bytes, 0, (int)fs.Length);
                        //target.Write(bytes, 0, (int)fs.Length);
                        file.CopyTo(target);
                        var sfDto = await _sfs.CreateSoundFile(clientId, target);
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
    }
}
