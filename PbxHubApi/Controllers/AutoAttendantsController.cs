using Microsoft.AspNetCore.Mvc;
using PbxHubApi.Common.AutoAttendantModels;
using PbxHubApi.Common.Databases.Microsoft.Pbx.Data;
using PbxHubApi.Common.Databases.Microsoft.Pbx.Models;
//using PbxHubApi.Common.Databases.Microsoft.Pbx.PbxHubService;
using PbxHubApi.Common.Services;
using System.Collections.Generic;
using System.Threading.Tasks;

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
        // private readonly IAutoAttendantService _aas;
        // private readonly IClientService _cs;
        //private readonly IPbxHubDatabaseService _context;

        /// <summary>
        /// Enables the user to create change and delete automated attendants for their system
        /// </summary>
        public AutoAttendantsController(CdynePBXContext context/*, IAutoAttendantService aas, IClientService cs*/)
        {
            _context = context;
            _aas = new AutoAttendantService(_context);
            _cs = new ClientService(_context);
        }

        /// <summary>
        /// Gets a template for createing a new AutoAttendant
        /// </summary>
        /// <param name="clientid"></param>
        /// <returns></returns>
        [HttpGet("GetTemplate/{clientid}")]
        public async Task<ActionResult<AutoAttendant>> GetTemplate(int clientid)
        {
            if (!_cs.ClientExists(clientid)) //AUTH: Check auth user has permission to manage this client and apply to every method that has client id
            {
                return NotFound("ClientId Not Found");
            }


            return await _aas.GetTemplate(clientid);
        }

        /// <summary>
        /// Returns the information for the specfifed AutoAttendant
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("{id}")]
        public async Task<ActionResult<AutoAttendant>> GetAutoAttendant(int id)
        {
            if (!_aas.AutoAttendantExistsById(id))
            {
                return NotFound();
            }
            return await _aas.GetAAById(id);
        }

        /// <summary>
        /// Creates a new AutoAttendant. It is recommended that you use the template and then edit it later. 
        /// </summary>
        /// <param name="clientid"></param>
        /// <param name="aa"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult<AutoAttendant>> PostAutoAttendant(AutoAttendant aa)
        {
            //AUTH: Add Client Check Here

            if (aa.Routing.Count != 12)
            {
                return BadRequest("Digit Route Error");
            }


            return await _aas.CreateAutoAttendant(aa);
        }

        /// <summary>
        /// Allows you to adjust the settings for the passed in AutoAttendant
        /// </summary>
        /// <param name="aa"></param>
        /// <returns></returns>
        [HttpPut("{id}")]
        public async Task<ActionResult<AutoAttendant>> PutAutoAttendant(int id, AutoAttendant aa)
        {
            if (id != aa.id)
            {
                return BadRequest();
            }
                
            if (aa.Routing.Count > 0 && aa.Routing.Count != 12)
            {
                return BadRequest("Digit Route Error");
            }

            return await _aas.EditAutoAttendant(id, aa);
        }

        /// <summary>
        /// Removes an AutoAttendant and all of its traces from the system.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="clientid"></param>
        /// <returns></returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAutoAttendant(int id)
        {
            if (!_aas.AutoAttendantExistsById(id))
            {
                return NotFound();
            }

            return await _aas.DeleteAutoAttendant(id) ? NoContent() : NotFound();
        }

        /// <summary>
        /// Returns all eligable time zones
        /// </summary>
        /// <returns></returns>
        [HttpGet("GetTimeZones")]
        public async Task<ActionResult<IEnumerable<PbxTimeZone>>> GetTimeZones()
        {
            return await _aas.GetAllTimeZones();
        }

    }
}
