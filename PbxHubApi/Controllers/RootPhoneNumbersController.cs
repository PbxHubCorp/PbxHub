using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using PbxHubApi.Common.NumberRouteModels;
using PbxHubApi.Services;
using PbxHubApi.Wrapped;
using PbxHubApi.Models.Contexts;
using PbxHubApi.Models.PbxModels;

namespace PbxHubApi.Controllers
{
    /// <summary>
    /// Used by admins to add and remove numbers from the system.
    /// </summary>
    [Route("api/[controller]")] //May also be used eventually for ordering numbers and assiging e911 address's as well. 
    [ApiController]
    public class RootPhoneNumbersController : ControllerBase
    {
        private readonly CdynePBXContext _context;
        private readonly RootPhoneNumberService _rns;
        private readonly ClientService _cs;

        /// <summary>
        /// Allows the user to route inbound calls based on the callerid and phone number dialed. As well as created outbound callerid pools to be used by dialplans or users.
        /// </summary>
        public RootPhoneNumbersController(CdynePBXContext context)
        {
            _context = context;
            _rns = new RootPhoneNumberService(_context);
            _cs = new ClientService(_context);
        }

        /// <summary>
        /// Should only be available to the Administrator and customer service rolls. Gets a list of all of the Phone Numbers in the system.
        /// </summary>
        /// <returns></returns>
        [HttpGet] //AUTH make sure auth user has permission
        public async Task<ActionResult<IEnumerable<RootPhoneNumber>>> GetList()
        {
            var phoneNumbers = await _rns.GetRootPhoneNumbers();
            return Ok(new Response<IEnumerable<RootPhoneNumber>>(phoneNumbers, "Get RootPhoneNumbers Successful"));
        }

        /// <summary>
        /// Should only be available to the Administrator and customer service rolls. Adds a number to the system so that it can be assigned at the clent level. 
        /// </summary>
        /// <param name="phonenumber"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult<RootPhoneNumber>> Create(PhoneNumber phonenumber)
        {
            if (!_cs.ClientExists(phonenumber.ClientId))
            {
                return NotFound(new Response<RootPhoneNumber>("Invalid Client ID"));
            }

            if (await _rns.RootNumberExists(phonenumber))
            {
                return BadRequest(new Response<RootPhoneNumber>("PhoneNumber is already in the system"));
            }

            var phoneNumber = await _rns.AddRootPhoneNumber(phonenumber);

            return Ok(new Response<RootPhoneNumber>(phoneNumber, "Create New PhoneNumber Successful"));
        }

        /// <summary>
        /// Should only be available to the Administrator and customer service rolls. Removes a Phone Number and any routes assotiated with it.
        /// </summary>
        /// <param name="rootPhoneNumberId"></param>
        /// <returns></returns>
        [HttpDelete("{rootPhoneNumberId}")]
        public async Task<ActionResult> Delete(int rootPhoneNumberId)
        {
            
            if (!await _rns.RootNumberIdExists(rootPhoneNumberId))
            {
                return NotFound(new Response<RootPhoneNumber>("PhoneNumber is not in the system"));
            }

            return await _rns.DeleteRootPhoneNumber(rootPhoneNumberId) ? NoContent() : BadRequest(new Response<RootPhoneNumber>("Delete the PhoneNumber Failed"));
        }
    }
}
