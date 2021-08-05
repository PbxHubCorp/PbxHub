using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PbxHubApi.Services;
using PbxHubApi.Wrapped;
using PbxHubApi.Common.CallFlowModels;
using PbxHubApi.Common.SharedModels;
using PbxHubApi.Models.Contexts;
using PbxHubApi.Models.PbxModels;

namespace PbxHubApi.Controllers
{
    /// <summary>
    /// Call Flows are used to route calls to various destinations in order. You can ring a call to multiple queues or users without the call going to voicemail
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class CallFlowsController : ControllerBase
    {
        private readonly CdynePBXContext _context;
        private readonly ClientService _cs;
        private readonly CallFlowService _cfs;

        /// <summary>
        /// Call Flows are used to route calls to various destinations in order. You can ring a call to multiple queues or users without the call going to voicemail
        /// </summary>
        public CallFlowsController(CdynePBXContext context)
        {
            _context = context;
            _cfs = new CallFlowService(_context);
            _cs = new ClientService(_context);
        }

        /// <summary>
        /// Creates a new Call Flow for the client specified. It is recommendad to create the new Call Flow using the template returned from api/CallFlows/Template/{clientId}, and then edit the details as needed.
        /// </summary>
        /// <param name="clientId"></param>
        /// <param name="CF"></param>
        /// <returns></returns>
        [HttpPost("{clientId}")]
        public async Task<ActionResult<CallFlow>> Create(int clientId, CallFlow CF)
        {
            //auth check if the authinticated user has permission to manage this client
            if (!_cs.ClientExists(clientId))
            {
                return NotFound();
            }

            if (CF.ClientId != clientId)
            {
                CF.ClientId = clientId;
            }

            var callFlow = await _cfs.CreateCallFlow(CF);

            return Ok(new Response<CallFlow>(callFlow, "New CallFlow was Created Successfully."));
        }

        /// <summary>
        /// Returns a single Call Flow based on the specified id.
        /// </summary>
        /// <param name="callFlowId"></param>
        /// <returns></returns>
        [HttpGet("{callFlowId}")]
        public async Task<ActionResult<CallFlow>> Get(int callFlowId)
        {
            if (!_cfs.CallFlowExists(callFlowId))
            {
                return NotFound();
            }

            var callFlow = await _cfs.GetCallFlowById(callFlowId);

            return Ok(new Response<CallFlow>(callFlow));
        }

        /// <summary>
        /// Only allows you to adjust the name and Time Zone of the Call Flow.
        /// See methods that pertain to steps and extensions for changing other values.
        /// </summary>
        /// <param name="callFlowId"></param>
        /// <param name="cf"></param>
        /// <returns></returns>
        [HttpPut("{callFlowId}")]
        public async Task<ActionResult<CallFlow>> Update(int callFlowId, CallFlow cf)
        {
            if (!_cfs.CallFlowExists(callFlowId))
            {
                return NotFound();
            }

            var callFlow = await _cfs.ChangeNameAndTimeZone(callFlowId, cf);

            return Ok(new Response<CallFlow>(callFlow, "CallFlow was Updated Successfully."));
        }

        /// <summary>
        /// Deletes the entire Call Flow and everything related to it
        /// </summary>
        /// <param name="callFlowId"></param>
        /// <returns></returns>
        [HttpDelete("{callFlowId}")]
        public async Task<ActionResult> Delete(int callFlowId)
        {
            if (!_cfs.CallFlowExists(callFlowId))
            {
                return NotFound();
            }

            return await _cfs.DeleteCallFlow(callFlowId) ? NoContent() : BadRequest();
        }

        /// <summary>
        /// Adds a new extension to the call flow. Can NOT Add duplicates. Can NOT contain white space.
        /// </summary>
        /// <param name="callFlowId"></param>
        /// <param name="ext"></param>
        /// <returns></returns>
        [HttpPost("Extensions/{callFlowId}")]
        public async Task<ActionResult<CallFlow>> CreateExtension(int callFlowId, Extension ext)
        {
            if (ext.Name.Contains(" "))
            {
                return BadRequest();
            }

            if (_cfs.ExtensionExists(callFlowId, ext.Name))
            {
                return BadRequest();
            }

            var callFlow = await _cfs.AddExtension(callFlowId, ext);

            return Ok(new Response<CallFlow>(callFlow, "New Extension was Created Successfully."));
        }

        /// <summary>
        /// Changes the name of an extension. If you change the "start" extension then it will generate a new one with the default NoOp step.
        /// </summary>
        /// <param name="callFlowId"></param>
        /// <param name="extlist"></param>
        /// <returns></returns>
        [HttpPut("Extensions/{callFlowId}")]
        public async Task<ActionResult<CallFlow>> UpdateExtensions(int callFlowId, List<Extension> extlist)
        {
            if (extlist.Count != 2)
            {
                return NotFound();
            }

            if (!_cfs.ExtensionExists(callFlowId, extlist[0].Name))
            {
                return BadRequest();
            }

            foreach (var ext in extlist)
            {
                if (ext.Name.Any(Char.IsWhiteSpace))
                {
                    return BadRequest();
                }
            }
            
            var callFlow = await _cfs.ChangeExtensionName(callFlowId, extlist);

            return Ok(new Response<CallFlow>(callFlow, "Extension was Updated Successfully."));
        }

        /// <summary>
        /// Deletes an extension and all of its steps. If you delete the "start" extension then it will generate a new one with the default NoOp step.
        /// </summary>
        /// <param name="callFlowId"></param>
        /// <param name="extensionname"></param>
        /// <returns></returns>
        [HttpDelete("Extensions/{callFlowId}/{extensionname}")]
        public async Task<ActionResult<CallFlow>> DeleteExtension(int callFlowId, string extensionname)
        {
            if (!_cfs.CallFlowExists(callFlowId))
            {
                return NotFound();
            }

            if (!_cfs.ExtensionExists(callFlowId, extensionname))
            {
                return NotFound();
            }

            var callFlow = await _cfs.DeleteExtension(callFlowId, extensionname);

            return Ok(new Response<CallFlow>(callFlow, "Extension was Deleted Successfully."));
        }

        /// <summary>
        /// Adds a new step to the CallFlow. StepExtension must be specified.
        /// </summary>
        /// <param name="callFlowId"></param>
        /// <param name="s"></param>
        /// <returns></returns>
        [HttpPost("Steps/{callFlowId}")]
        public async Task<ActionResult<CallFlow>> CreateStep(int callFlowId, Step s)
        {
            if (s.StepExtension == null)
            {
                return BadRequest();
            }

            if (!_cfs.CallFlowExists(callFlowId))
            {
                return NotFound();
            }

            if (await _cfs.StepExists(s.Id))
            {
                return NotFound();
            }

            var callFlow = await _cfs.AddNewStep(callFlowId, s);

            return Ok(new Response<CallFlow>(callFlow, "New Step was Created Successfully."));
        }


        /// <summary>
        /// Allows the user to change the step destination or app. StepExtension must be specified.
        /// </summary>
        /// <param name="callFlowId"></param>
        /// <param name="s"></param>
        /// <returns></returns>
        [HttpPut("Steps/{callFlowId}")]
        public async Task<ActionResult<CallFlow>> UpdateStep(int callFlowId, Step s)
        {
            if (!await _cfs.StepExists(s.Id))
            {
                return NotFound();
            }

            if (s.StepExtension == null)
            {
                return BadRequest();
            }

            if (!_cfs.CallFlowExists(callFlowId))
            {
                return NotFound();
            }
                        
            var callFlow = await _cfs.EditStep(callFlowId, s);

            return Ok(new Response<CallFlow>(callFlow, "Step was Updated Successfully."));
        }

        /// <summary>
        /// Deletes a specified step from the Call Flow, and re-numbers the steps as needed.
        /// </summary>
        /// <param name="callFlowId"></param>
        /// <param name="stepId"></param>
        /// <returns></returns>
        [HttpDelete("Steps/{callflowid}/{stepid}")]
        public async Task<ActionResult<CallFlow>> DeleteStep(int callFlowId, int stepId)
        {
            if (!_cfs.CallFlowExists(callFlowId))
            {
                return NotFound();
            }

            if (!await _cfs.StepExists(stepId))
            {
                return NotFound();
            }

            var callFlow = await _cfs.DeleteStep(callFlowId, stepId);

            return Ok(new Response<CallFlow>(callFlow, "Step was Deleted Successfully."));
        }

        /// <summary>
        /// Returns a Template for createing a new Call Flow
        /// New Call Flows SHOULD be submitted as this template and then edited later.
        /// </summary>
        /// <param name="clientId"></param>
        /// <returns></returns>
        [HttpGet("Template/{clientId}")]
        public async Task<ActionResult<CallFlow>> GetTemplate(int clientId)
        {
            if (!_cs.ClientExists(clientId))
            {
                return NotFound();
            }

            var callFlow = await _cfs.GetCallFlowTemplate(clientId);

            return Ok(new Response<CallFlow>(callFlow));
        }

        /// <summary>
        /// Gets all elligable timezones.
        /// </summary>
        /// <returns></returns>
        [HttpGet("TimeZones")]
        public async Task<ActionResult<IEnumerable<PbxTimeZone>>> TimeZones()
        {
            IEnumerable<PbxTimeZone> timeZones = await _cfs.GetAllTimeZones();
            return Ok(new Response<IEnumerable<PbxTimeZone>>(timeZones));
        }

        /// <summary>
        /// Gets the eligable destination types for Call Flows
        /// </summary>
        /// <param name="clientId"></param>
        /// <returns></returns>
        [HttpGet("DestinationTypes/{clientId}")]
        public async Task<ActionResult<List<DestinationType>>> DestinationTypes(int clientId)
        {
            List<DestinationType> destinationTypes = await _cfs.GetDetinationTypes();
            return Ok(new Response<List<DestinationType>>(destinationTypes));
        }
    }
}
