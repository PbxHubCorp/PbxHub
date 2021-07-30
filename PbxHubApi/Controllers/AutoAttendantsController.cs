using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using PbxHubApi.Common.AutoAttendantModels;
using PbxHubApi.Common.Databases.Microsoft.Pbx.Data;
using PbxHubApi.Common.Databases.Microsoft.Pbx.Models;
using PbxHubApi.Common.Services;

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
                return NotFound();
            }

            if (aa.Routing.Count != 12)
            {
                return BadRequest("Digit Route Error");
            }

            return await _aas.CreateAutoAttendant(aa);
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
                return NotFound();
            }
            return await _aas.GetAAById(autoAttendantId);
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
                return BadRequest();
            }

            if (aa.Routing.Count > 0 && aa.Routing.Count != 12)
            {
                return BadRequest("Digit Route Error");
            }

            return await _aas.EditAutoAttendant(autoAttendantId, aa);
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
                return NotFound();
            }

            return await _aas.DeleteAutoAttendant(autoAttendantId) ? NoContent() : NotFound();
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
                return NotFound("ClientId Not Found");
            }
            return await _aas.GetTemplate(clientId);
        }

        /// <summary>
        /// Returns all eligable time zones
        /// </summary>
        /// <returns></returns>
        [HttpGet("TimeZones")]
        public async Task<ActionResult<IEnumerable<PbxTimeZone>>> TimeZones()
        {
            return await _aas.GetAllTimeZones();
        }
    }
}
