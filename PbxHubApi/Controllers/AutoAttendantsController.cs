using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using PbxHubApi.Common.AutoAttendantModels;
using PbxHubApi.Services;
using PbxHubApi.Wrapped;
using PbxHubApi.Models.Contexts;
using PbxHubApi.Models.PbxModels;

namespace PbxHubApi.Controllers
{
    /// <summary>
    /// Enables the user to create change and delete automated attendants for their system
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class AutoAttendantsController : ControllerBase
    {
        private readonly CdynePBXContext _context;
        private readonly AutoAttendantService _aas;
        private readonly ClientService _cs;

        /// <summary>
        /// Enables the user to create change and delete automated attendants for their system
        /// </summary>
        public AutoAttendantsController(CdynePBXContext context)
        {
            _context = context;
            _aas = new AutoAttendantService(_context);
            _cs = new ClientService(_context);
        }

        /// <summary>
        /// Creates a new AutoAttendant. It is recommended that you use the template and then edit it later. 
        /// </summary>
        /// <param name="clientId"></param>
        /// <param name="aa"></param>
        /// <returns></returns>
        [HttpPost("{clientId}")]
        public async Task<ActionResult<AutoAttendant>> Create(int clientId, AutoAttendant aa)
        {
            //AUTH: Add Client Check Here
            if (!_cs.ClientExists(clientId))
            {
                return NotFound(new Response<AutoAttendant>("Invalid Client ID"));
            }

            if (aa.Routing.Count != 12)
            {
                return BadRequest(new Response<AutoAttendant>("Digit Route Error"));
            }

            var autoAttendant = await _aas.CreateAutoAttendant(aa);

            return Ok(new Response<AutoAttendant>(autoAttendant, "Created successful."));
        }

        /// <summary>
        /// Returns the information for the specfifed AutoAttendant
        /// </summary>
        /// <param name="autoAttendantId"></param>
        /// <returns></returns>
        [HttpGet("{autoAttendantId}")]
        public async Task<ActionResult<AutoAttendant>> Get(int autoAttendantId)
        {
            if (!_aas.AutoAttendantExistsById(autoAttendantId))
            {
                return NotFound(new Response<AutoAttendant>("AutoAttendant is not found."));
            }
            
            var autoAttendant = await _aas.GetAAById(autoAttendantId);

            return Ok(new Response<AutoAttendant>(autoAttendant, "Get successful."));
        }

        /// <summary>
        /// Allows you to adjust the settings for the passed in AutoAttendant
        /// </summary>
        /// <param name="autoAttendantId"></param>
        /// <param name="aa"></param>
        /// <returns></returns>
        [HttpPut("{autoAttendantId}")]
        public async Task<ActionResult<AutoAttendant>> Update(int autoAttendantId, AutoAttendant aa)
        {
            if (autoAttendantId != aa.id)
            {
                return BadRequest(new Response<AutoAttendant>("The Bad Request."));
            }

            if (aa.Routing.Count > 0 && aa.Routing.Count != 12)
            {
                return BadRequest(new Response<AutoAttendant>("Digit Route Error"));
            }

            var autoAttendant = await _aas.EditAutoAttendant(autoAttendantId, aa);

            return Ok(new Response<AutoAttendant>(autoAttendant, "Updated successful."));
        }

        /// <summary>
        /// Removes an AutoAttendant and all of its traces from the system.
        /// </summary>
        /// <param name="autoAttendantId"></param>
        /// <returns></returns>
        [HttpDelete("{autoAttendantId}")]
        public async Task<IActionResult> Delete(int autoAttendantId)
        {
            if (!_aas.AutoAttendantExistsById(autoAttendantId))
            {
                return NotFound(new Response<AutoAttendant>("AutoAttendant is not found."));
            }

            bool result = await _aas.DeleteAutoAttendant(autoAttendantId);

            return result ? NoContent() : NotFound(new Response<AutoAttendant>("AutoAttendant is not exist."));
        }

        /// <summary>
        /// Gets a template for createing a new AutoAttendant
        /// </summary>
        /// <param name="clientId"></param>
        /// <returns></returns>
        [HttpGet("Template/{clientId}")]
        public async Task<ActionResult<AutoAttendant>> Template(int clientId)
        {
            //AUTH: Check auth user has permission to manage this client and apply to every method that has client id
            if (!_cs.ClientExists(clientId))
            {
                return NotFound(new Response<AutoAttendant>("ClientId Not Found"));
            }

            var autoAttendant = await _aas.GetTemplate(clientId);

            return Ok(new Response<AutoAttendant>(autoAttendant, "Get template successful."));
        }

        /// <summary>
        /// Returns all eligable time zones
        /// </summary>
        /// <returns></returns>
        [HttpGet("TimeZones")]
        public async Task<ActionResult<IEnumerable<PbxTimeZone>>> TimeZones()
        {
            IEnumerable<PbxTimeZone> timeZones = await _aas.GetAllTimeZones();
            return Ok(new Response<IEnumerable<PbxTimeZone>>(timeZones, "Get timezones successful."));
        }
    }
}
