using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using PbxHubApi.Services;
using PbxHubApi.Wrappers;
using PbxHubApi.Common.CallFlowModels;
using PbxHubApi.Common.SharedModels;
using PbxHubApi.Database.PbxModels;

namespace PbxHubApi.Controllers
{
    /// <summary>
    /// Call Flows are used to route calls to various destinations in order. You can ring a call to multiple queues or users without the call going to voicemail
    /// </summary>
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class CallFlowsController : ControllerBase
    {
        private readonly ICallFlowService _cfs;
        private readonly IClientService _cs;

        /// <summary>
        /// Call Flows are used to route calls to various destinations in order. You can ring a call to multiple queues or users without the call going to voicemail
        /// </summary>
        public CallFlowsController(ICallFlowService cfs, IClientService cs)
        {
            _cfs = cfs;
            _cs = cs;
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
            if (!await _cs.ClientExistsById(clientId))
            {
                return NotFound();
            }

            if (CF.ClientId != clientId)
            {
                CF.ClientId = clientId;
            }

            var callFlow = await _cfs.CreateCallFlow(CF);

            return callFlow != null ? Ok(new Response<CallFlow>(callFlow, "New CallFlow was Created Successfully.")) : BadRequest();
        }

        /// <summary>
        /// Returns a single Call Flow based on the specified id.
        /// </summary>
        /// <param name="callFlowId"></param>
        /// <returns></returns>
        [HttpGet("{callFlowId}")]
        public async Task<ActionResult<CallFlow>> Get(int callFlowId)
        {
            var callFlow = await _cfs.GetCallFlowById(callFlowId);
            return callFlow != null ? Ok(new Response<CallFlow>(callFlow)) : NotFound();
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
            if (!await _cfs.CallFlowExistsById(callFlowId))
            {
                return NotFound();
            }

            var callFlow = await _cfs.UpdateCallFlow(callFlowId, cf);

            return callFlow != null ? Ok(new Response<CallFlow>(callFlow, "CallFlow was Updated Successfully.")) : BadRequest();
        }

        /// <summary>
        /// Deletes the entire Call Flow and everything related to it
        /// </summary>
        /// <param name="callFlowId"></param>
        /// <returns></returns>
        [HttpDelete("{callFlowId}")]
        public async Task<ActionResult> Delete(int callFlowId)
        {
            if (!await _cfs.CallFlowExistsById(callFlowId))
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

            if (await _cfs.ExtensionExistsByName(callFlowId, ext.Name))
            {
                return BadRequest();
            }

            var callFlow = await _cfs.AddExtension(callFlowId, ext);

            return callFlow != null ? Ok(new Response<CallFlow>(callFlow, "New Extension was Created Successfully.")) : BadRequest();
        }

        /// <summary>
        /// Changes the name of an extension. If you change the "start" extension then it will generate a new one with the default NoOp step.
        /// </summary>
        /// <param name="callFlowId"></param>
        /// <param name="extList"></param>
        /// <returns></returns>
        [HttpPut("Extensions/{callFlowId}")]
        public async Task<ActionResult<CallFlow>> UpdateExtensions(int callFlowId, List<Extension> extList)
        {
            if (extList.Count != 2)
            {
                return NotFound();
            }

            if (!await _cfs.ExtensionExistsByName(callFlowId, extList[0].Name))
            {
                return BadRequest();
            }

            foreach (var ext in extList)
            {
                if (ext.Name.Any(Char.IsWhiteSpace))
                {
                    return BadRequest();
                }
            }
            
            var callFlow = await _cfs.UpdateExtension(callFlowId, extList);

            return callFlow != null ? Ok(new Response<CallFlow>(callFlow, "Extension was Updated Successfully.")) : BadRequest();
        }

        /// <summary>
        /// Deletes an extension and all of its steps. If you delete the "start" extension then it will generate a new one with the default NoOp step.
        /// </summary>
        /// <param name="callFlowId"></param>
        /// <param name="extensionName"></param>
        /// <returns></returns>
        [HttpDelete("Extensions/{callFlowId}/{extensionName}")]
        public async Task<ActionResult<CallFlow>> DeleteExtension(int callFlowId, string extensionName)
        {
            if (!await _cfs.CallFlowExistsById(callFlowId))
            {
                return NotFound();
            }

            if (!await _cfs.ExtensionExistsByName(callFlowId, extensionName))
            {
                return NotFound();
            }

            var callFlow = await _cfs.DeleteExtension(callFlowId, extensionName);

            return callFlow != null ? Ok(new Response<CallFlow>(callFlow, "Extension was Deleted Successfully.")) : BadRequest();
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

            if (!await _cfs.CallFlowExistsById(callFlowId))
            {
                return NotFound();
            }

            var callFlow = await _cfs.AddStep(callFlowId, s);

            return callFlow != null ? Ok(new Response<CallFlow>(callFlow, "New Step was Created Successfully.")) : BadRequest();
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
            if (!await _cfs.StepExistsById(s.Id))
            {
                return NotFound();
            }

            if (s.StepExtension == null)
            {
                return BadRequest();
            }

            if (!await _cfs.CallFlowExistsById(callFlowId))
            {
                return NotFound();
            }
                        
            var callFlow = await _cfs.UpdateStep(callFlowId, s);

            return callFlow != null ? Ok(new Response<CallFlow>(callFlow, "Step was Updated Successfully.")) : BadRequest();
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
            if (!await _cfs.CallFlowExistsById(callFlowId))
            {
                return NotFound();
            }

            if (!await _cfs.StepExistsById(stepId))
            {
                return NotFound();
            }

            var callFlow = await _cfs.DeleteStep(callFlowId, stepId);

            return callFlow != null ? Ok(new Response<CallFlow>(callFlow, "Step was Deleted Successfully.")) : BadRequest();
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
            if (!await _cs.ClientExistsById(clientId))
            {
                return NotFound();
            }

            var callFlow = await _cfs.GetCallFlowTemplate(clientId);

            return callFlow != null ? Ok(new Response<CallFlow>(callFlow)) : BadRequest();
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
        /// <returns></returns>
        [HttpGet("DestinationTypes")]
        public async Task<ActionResult<List<DestinationType>>> DestinationTypes()
        {
            List<DestinationType> destinationTypes = await _cfs.GetDetinationTypes();
            return Ok(new Response<List<DestinationType>>(destinationTypes));
        }
    }
}
