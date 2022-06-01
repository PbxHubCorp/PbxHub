using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Collections.Generic;
using System.Threading.Tasks;
using PbxHub.Shared;
using PbxHub.Shared.Wrappers;
using PbxHubApi.Filters;
using PbxHubApi.Helpers;
using PbxHubApi.Services;
using PbxHubApi.Common.AutoAttendantModels;
using PbxHubApi.Common.SoundModels;

namespace PbxHubApi.Controllers
{
    /// <summary>
    /// Enables the user to create change and delete automated attendants for their system
    /// </summary>
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class AutoAttendantsController : ControllerBase
    {
        private readonly IAutoAttendantService _aas;
        private readonly ISoundFileService _sfs;
        private readonly IClientService _cs;
        private readonly IUriService _uris;

        /// <summary>
        /// Enables the user to create change and delete automated attendants for their system
        /// </summary>
        public AutoAttendantsController(
            IAutoAttendantService aas, ISoundFileService sfs, IClientService cs, IUriService uris)
        {
            _aas = aas;
            _sfs = sfs;
            _cs = cs;
            _uris = uris;
        }

        /// <summary>
        /// Creates a new AutoAttendant. It is recommended that you use the template and then edit it later. 
        /// </summary>
        /// <param name="clientId"></param>
        /// <param name="aa"></param>
        /// <returns></returns>
        [HttpPost("{clientId}")]
        public async Task<ActionResult<AutoAttendant>> Create(
            [FromRoute] int clientId, [FromBody] AutoAttendant aa)
        {
            //AUTH: Add Client Check Here
            if (!await _cs.ClientExistsById(clientId))
            {
                return NotFound(WrappedResponse.Failed(HttpStatusCode.Status404NotFound, "Client cannot be found."));
            }

            var autoAttendant = await _aas.CreateAutoAttendant(aa);

            return autoAttendant != null
                ? Ok(WrappedResponse<AutoAttendant>.Success(autoAttendant, "New AutoAttendant was Created Successfully.")) 
                : StatusCode(HttpStatusCode.Status500InternalServerError, "An error occurred on the server. Unable to create the AutoAttendant.");
        }

        /// <summary>
        /// Returns the information for the specfifed AutoAttendant
        /// </summary>
        /// <param name="autoAttendantId"></param>
        /// <returns></returns>
        [HttpGet("{autoAttendantId}")]
        public async Task<ActionResult<AutoAttendant>> Get(
            [FromRoute] int autoAttendantId)
        {
            if (!await _aas.AutoAttendantExistsById(autoAttendantId))
            {
                return NotFound(WrappedResponse.Failed(HttpStatusCode.Status404NotFound, "AutoAttendant cannot be found."));
            }

            var autoAttendant = await _aas.GetAutoAttendantById(autoAttendantId);

            return autoAttendant != null 
                ? Ok(new WrappedResponse<AutoAttendant>(autoAttendant, HttpStatusCode.Status200OK)) 
                : StatusCode(HttpStatusCode.Status500InternalServerError, "An error occurred on the server. Unable to get the AutoAttendant.");
        }

        /// <summary>
        /// Allows you to adjust the settings for the passed in AutoAttendant
        /// </summary>
        /// <param name="autoAttendantId"></param>
        /// <param name="aa"></param>
        /// <returns></returns>
        [HttpPut("{autoAttendantId}")]
        public async Task<ActionResult<AutoAttendant>> Update(
            [FromRoute] int autoAttendantId, [FromBody] AutoAttendant aa)
        {
            if (autoAttendantId != aa.id)
            {
                return BadRequest(WrappedResponse.Failed(HttpStatusCode.Status400BadRequest, "The Id is not matching."));
            }

            if (!await _aas.AutoAttendantExistsById(autoAttendantId))
            {
                return NotFound(WrappedResponse.Failed(HttpStatusCode.Status404NotFound, "AutoAttendant cannot be found."));
            }

            var autoAttendant = await _aas.UpdateAutoAttendant(autoAttendantId, aa);

            return autoAttendant != null 
                ? Ok(new WrappedResponse<AutoAttendant>(autoAttendant, HttpStatusCode.Status200OK, "AutoAttendant was Updated Successfully."))
                : StatusCode(HttpStatusCode.Status500InternalServerError, "An error occurred on the server. Unable to update the AutoAttendant.");
        }

        /// <summary>
        /// Removes an AutoAttendant and all of its traces from the system.
        /// </summary>
        /// <param name="autoAttendantId"></param>
        /// <returns></returns>
        [HttpDelete("{autoAttendantId}")]
        public async Task<IActionResult> Delete(
            [FromRoute] int autoAttendantId)
        {
            if (!await _aas.AutoAttendantExistsById(autoAttendantId))
            {
                return NotFound(WrappedResponse.Failed(HttpStatusCode.Status404NotFound, "AutoAttendant cannot be found."));
            }

            return await _aas.DeleteAutoAttendant(autoAttendantId) 
                ? NoContent() 
                : StatusCode(HttpStatusCode.Status500InternalServerError, "An error occurred on the server. Unable to delete the AutoAttendant.");
        }

        /// <summary>
        /// Gets a template for createing a new AutoAttendant
        /// </summary>
        /// <param name="clientId"></param>
        /// <returns></returns>
        [HttpGet("Template/{clientId}")]
        public async Task<ActionResult<AutoAttendant>> Template(
            [FromRoute] int clientId)
        {
            //AUTH: Check auth user has permission to manage this client and apply to every method that has client id
            if (!await _cs.ClientExistsById(clientId))
            {
                return NotFound(WrappedResponse.Failed(HttpStatusCode.Status404NotFound, "Client cannot be found."));
            }

            var autoAttendant = await _aas.GetTemplate(clientId);

            return autoAttendant != null 
                ? Ok(new WrappedResponse<AutoAttendant>(autoAttendant, HttpStatusCode.Status200OK))
                : StatusCode(HttpStatusCode.Status500InternalServerError, "An error occurred on the server. Unable to get the template.");
        }

        /// <summary>
        /// Assgin the sound file to the AutoAttendant
        /// </summary>
        /// <param name="autoAttendantId"></param>
        /// <param name="type"></param>
        /// <param name="soundFile"></param>
        /// <returns></returns>
        [HttpPut("AssignSound/{autoAttendantId}")]
        public async Task<ActionResult<GreetingSound>> AssignGreetingSound(
            [FromRoute] int autoAttendantId, [FromQuery] GreetingType type, [FromBody] SoundFileDto soundFile)
        {
            if (!await _sfs.SoundFileExist(soundFile))
            {
                return NotFound(WrappedResponse.Failed(HttpStatusCode.Status404NotFound, "SoundFile cannot be found."));
            }

            if (!await _aas.AutoAttendantExistsById(autoAttendantId))
            {
                return NotFound(WrappedResponse.Failed(HttpStatusCode.Status404NotFound, "AutoAttendant cannot be found."));
            }

            var greetingSound = await _aas.SetGreetingSound(autoAttendantId, type, soundFile);

            return greetingSound != null 
                ? Ok(new WrappedResponse<GreetingSound>(greetingSound, HttpStatusCode.Status200OK, "SoundFile was assigned to the AutoAttendant."))
                : StatusCode(HttpStatusCode.Status500InternalServerError, "An error occurred on the server. Unable to assign the sound.");
        }

        /// <summary>
        /// Get DigitRoutes with AutoAttenant Id
        /// </summary>
        /// <param name="autoAttendantId"></param>
        /// <param name="pageFilter"></param>
        /// <returns></returns>
        [HttpGet("DigitRoutes/{autoAttendantId}")]
        public async Task<ActionResult<IEnumerable<DigitRoute>>> GetDigitRoutes(
            [FromRoute] int autoAttendantId, [FromQuery] PaginationFilter pageFilter)
        {
            var route = Request.Path.Value;
            var validPageFilter = new PaginationFilter(pageFilter.PageNumber, pageFilter.PageSize);
            var (pagedData, totalRecords) = await _aas.GetDigitRoutesById(autoAttendantId, validPageFilter.PageNumber, validPageFilter.PageSize);
            var pagedResponse = PaginationHelper.CreatePagedReponse<DigitRoute>(pagedData, validPageFilter, totalRecords, _uris, route);
            return Ok(pagedResponse);
        }

        /// <summary>
        /// Get Template DigitRoutes
        /// </summary>
        /// <param name="pageFilter"></param>
        /// <returns></returns>
        [HttpGet("TemplateDigitRoutes")]
        public async Task<ActionResult<IEnumerable<DigitRoute>>> GetTemplateDigitRoutes(
            [FromQuery] PaginationFilter pageFilter)
        {
            var route = Request.Path.Value;
            var validPageFilter = new PaginationFilter(pageFilter.PageNumber, pageFilter.PageSize);
            var (pagedData, totalRecords) = await _aas.GetTemplateDigitRoutes(validPageFilter.PageNumber, validPageFilter.PageSize);
            var pagedResponse = PaginationHelper.CreatePagedReponse<DigitRoute>(pagedData, validPageFilter, totalRecords, _uris, route);
            return Ok(pagedResponse);
        }

        /// <summary>
        /// Update the DigitRoutes of AutoAttendant
        /// </summary>
        /// <param name="autoAttendantId"></param>
        /// <param name="routes"></param>
        /// <returns></returns>
        [HttpPut("UpdateDigitRoutes/{autoAttendantId}")]
        public async Task<ActionResult<IEnumerable<DigitRoute>>> UpdateDigitRoutes(
            [FromRoute] int autoAttendantId, [FromBody] List<DigitRoute> routes)
        {
            if (!await _aas.AutoAttendantExistsById(autoAttendantId))
            {
                return NotFound(WrappedResponse.Failed(HttpStatusCode.Status404NotFound, "AutoAttendant cannot be found."));
            }

            if (routes.Count == 0 || routes.Count < 0)
            {
                return BadRequest(WrappedResponse.Failed(HttpStatusCode.Status400BadRequest, "The count of routes is bigger than zero."));
            }

            var ret = await _aas.UpdateDigitRoutes(autoAttendantId, routes);

            return ret == true 
                ? Ok(new WrappedResponse<List<DigitRoute>>(routes, HttpStatusCode.Status200OK, "DigitRoutes was Updated Successfully."))
                : StatusCode(HttpStatusCode.Status500InternalServerError, "An error occurred on the server. Unable to update the DigitRoutes.");
        }

        [HttpGet("Defaults/{clientId:int}")]
        public async Task<ActionResult<AutoAttendantDefaults>> GetDefaultsAsync([FromRoute] int clientId)
        {
            var response = await _aas.GetDefaultsAsync(clientId);
            return Ok(response);
        }

        [HttpGet("DigitRouteDefaults/{clientId:int}")]
        public async Task<ActionResult<DigitRouteDefaults>> GetRouteDefaultsAsync([FromRoute] int clientId)
        {
            var response = await _aas.GetDigitRoutesDefaultsAsync(clientId);
            return Ok(response);
        }
    }
}
