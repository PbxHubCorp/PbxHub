using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PbxHubApi.Common.Databases.Microsoft.Pbx.Data;
using PbxHubApi.Common.Databases.Microsoft.Pbx.Models;
using PbxHubApi.Common.NumberRouteModels;
using PbxHubApi.Common.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PbxHubApi.Controllers
{
    /// <summary>
    /// Used by admins to add and remove numbers from the system.
    /// </summary>
    [Route("api/[controller]")] //May also be used eventually for ordering numbers and assiging e911 address's as well. 
    [ApiController]
    public class RootPhoneNumberController : ControllerBase
    {
        private readonly CdynePBXContext _context;
        private readonly RootPhoneNumberService _rns;
        private readonly ClientService _cs;

        /// <summary>
        /// Allows the user to route inbound calls based on the callerid and phone number dialed. As well as created outbound callerid pools to be used by dialplans or users.
        /// </summary>
        public RootPhoneNumberController(CdynePBXContext context)
        {
            _context = context;
            _rns = new RootPhoneNumberService(_context);
            _cs = new ClientService(_context);
        }

        /// <summary>
        /// Should only be available to the Administrator and customer service rolls. Gets a list of all of the Phone Numbers in the system.
        /// </summary>
        /// <returns></returns>
        [HttpGet("GetRootPhoneNumbers")] //AUTH make sure auth user has permission
        public async Task<ActionResult<IEnumerable<RootPhoneNumber>>> GetRootPhoneNumbers() => await _rns.GetRootPhoneNumbers();

        /// <summary>
        /// Should only be available to the Administrator and customer service rolls. Adds a number to the system so that it can be assigned at the clent level. 
        /// </summary>
        /// <param name="phonenumber"></param>
        /// <returns></returns>
        [HttpPost("AddClientRootPhoneNumber")]
        public async Task<ActionResult<RootPhoneNumber>> PostRootPhoneNumber(PhoneNumber phonenumber)
        {
            if (!_cs.ClientExists(phonenumber.ClientId))
            {
                return NotFound("Invalid Client ID");
            }

            if (await _rns.RootNumberExists(phonenumber))
            {
                return BadRequest("PhoneNumber is already in the system");
            }

            return await _rns.AddRootPhoneNumber(phonenumber);
        }

        /// <summary>
        /// Should only be available to the Administrator and customer service rolls. Removes a Phone Number and any routes assotiated with it.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete("DeleteRootPhoneNumber/{id}")]
        public async Task<ActionResult> DeleteRootPhoneNumber(int id)
        {
            
            if (!await _rns.RootNumberIdExists(id))
            {
                return NotFound("PhoneNumber is not in the system");
            }

            return await _rns.DeleteRootPhoneNumber(id) ? NoContent() : BadRequest();
        }
    }
}
