using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using PbxHubApi.Services;
using PbxHubApi.Wrapped;
using PbxHubApi.Common.NumberRouteModels;
using PbxHubApi.Models.Contexts;
using PbxHubApi.Models.PbxModels;

namespace PbxHubApi.Controllers
{
    /// <summary>
    /// Allows the user to route inbound calls based on the callerid and phone number dialed. As well as created outbound callerid pools to be used by dialplans or users.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class NumberRoutesController : ControllerBase
    {
        private readonly CdynePBXContext _context;
        private readonly NumberRoutingService _nrs;
        private readonly ClientService _cs;

        /// <summary>
        /// Allows the user to route inbound calls based on the callerid and phone number dialed. As well as created outbound callerid pools to be used by dialplans or users.
        /// </summary>
        public NumberRoutesController(CdynePBXContext context)
        {
            _context = context;
            _nrs = new NumberRoutingService(_context);
            _cs = new ClientService(_context);
        }

        /// <summary>
        /// Adds a number route to the system
        /// </summary>
        /// <param name="clientId"></param>
        /// <param name="nr"></param>
        /// <returns></returns>
        [HttpPost("{clientId}")]
        public async Task<ActionResult<NumberRoute>> Create(int clientId, NumberRoute nr)
        {
            if (nr.NumberRouteId > 0)
            {
                BadRequest();
            }

            if (!_cs.ClientExists(clientId))
            {
                return NotFound();
            }

            if (nr.UserFirst != null)
            {
                if (nr.UserFirst.id == 0)
                {
                    nr.UserFirst = null;
                }
            }

            if (nr.Destination != null)
            {
                if (nr.Destination.id == 0)
                {
                    nr.Destination = null;
                }
            }

            if (nr.CallerIdPool != null)
            {
                if (nr.CallerIdPool.PoolId == 0)
                {
                    nr.CallerIdPool = null;
                }
            }

            var numberRoute = await _nrs.AddNumberPool(clientId, nr);
            return Ok(new Response<NumberRoute>(numberRoute));
        }

        /// <summary>
        /// Gets a single number route by id
        /// </summary>
        /// <param name="numberRouteId"></param>
        /// <returns></returns>
        [HttpGet("{numberRouteId}")]
        public async Task<ActionResult<NumberRoute>> Get(int numberRouteId)
        {
            if (!await _nrs.NumberPoolExists(numberRouteId))
            {
                return NotFound();
            }

            var nr = await _nrs.GetNumberRoute(numberRouteId);
            return Ok(new Response<NumberRoute>(nr));
        }

        /// <summary>
        /// Changes a number route that already exits
        /// </summary>
        /// <param name="numberRouteId"></param>
        /// <param name="nr"></param>
        /// <returns></returns>
        [HttpPut("{numberRouteId}")]
        public async Task<ActionResult<NumberRoute>> Edit(int numberRouteId, NumberRoute nr)
        {
            if (!await _nrs.NumberPoolExists(numberRouteId))
            {
                return NotFound();
            }
            if (nr.UserFirst != null)
            {
                if (nr.UserFirst.id == 0)
                {
                    nr.UserFirst = null;
                }
            }

            if (nr.Destination != null)
            {
                if (nr.Destination.id == 0)
                {
                    nr.Destination = null;
                }
            }

            if (nr.CallerIdPool != null)
            {
                if (nr.CallerIdPool.PoolId == 0)
                {
                    nr.CallerIdPool = null;
                }
            }

            var (message, saved, ret) = await _nrs.EditNumberPool((int)nr.ClientId, nr);

            return saved ? Ok(new Response<NumberRoute>(ret)) : BadRequest();
        }

        /// <summary>
        /// Deletes a number route from the system
        /// </summary>
        /// <param name="numberRouteId"></param>
        /// <returns></returns>
        [HttpDelete("{numberRouteId}")]
        public async Task<IActionResult> Delete(int numberRouteId)
        {
            if (!await _nrs.NumberPoolExists(numberRouteId))
            {
                return NotFound();
            }

            if (numberRouteId <= 6)
            {
                return BadRequest();
            }

            return await _nrs.DeleteNumberPool(numberRouteId) ? NoContent() : BadRequest();
        }

        /// <summary>
        /// Returns a list of Phone Numbers that the client is allowed to route in Phone Number Routing
        /// </summary>
        /// <param name="clientId"></param>
        /// <returns></returns>
        [HttpGet("EligiblePhoneNumbers/{clientId}")]
        public async Task<ActionResult<IEnumerable<PhoneNumber>>> GetClientPhoneNumbers(int clientId)
        {
            if (!_cs.ClientExists(clientId))
            {
                return NotFound();
            }

            var phoneNumbers = await _nrs.GetClientPhoneNumbers(clientId);

            return Ok(new Response<IEnumerable<PhoneNumber>>(phoneNumbers));
        }
    }
}
