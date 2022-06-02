using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using PbxHub.Shared.Wrappers;
using PbxHubApi.Services;
using PbxHubApi.Common.CallFlowModels;
using PbxHubApi.Common.SharedModels;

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
        public CallFlowsController(
            ICallFlowService cfs, IClientService cs)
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
        public async Task<ActionResult<CallFlow>> Create(
            [FromRoute] int clientId, [FromBody] CallFlow CF)
        {
            //auth check if the authinticated user has permission to manage this client
            if (!await _cs.ClientExistsById(clientId))
            {
                return NotFound(PbxHub.Shared.Wrappers.Response.Failed("Unable to find the client"));
            }

            if (CF.ClientId != clientId)
            {
                CF.ClientId = clientId;
            }

            var callFlow = await _cfs.CreateCallFlow(CF);

            return callFlow != null 
                ? Ok(new Response<CallFlow>(callFlow, "New CallFlow was Created Successfully.")) 
                : BadRequest(PbxHub.Shared.Wrappers.Response.Failed("An error occurred on the server. Unable to create the CallFlow."));
        }

        /// <summary>
        /// Returns a single Call Flow based on the specified id.
        /// </summary>
        /// <param name="callFlowId"></param>
        /// <returns></returns>
        [HttpGet("{callFlowId}")]
        public async Task<ActionResult<CallFlow>> Get(
            [FromRoute] int callFlowId)
        {
            if (!await _cfs.CallFlowExistsById(callFlowId))
            {
                return NotFound(PbxHub.Shared.Wrappers.Response.Failed("Unable to find the CallFlow."));
            }

            var callFlow = await _cfs.GetCallFlowById(callFlowId);
            return callFlow != null 
                ? Ok(new Response<CallFlow>(callFlow)) 
                : BadRequest(PbxHub.Shared.Wrappers.Response.Failed("An error occurred on the server. Unable to get the CallFlow."));
        }

        /// <summary>
        /// Only allows you to adjust the name and Time Zone of the Call Flow.
        /// See methods that pertain to steps and extensions for changing other values.
        /// </summary>
        /// <param name="callFlowId"></param>
        /// <param name="cf"></param>
        /// <returns></returns>
        [HttpPut("{callFlowId}")]
        public async Task<ActionResult<CallFlow>> Update(
            [FromRoute] int callFlowId, [FromBody] CallFlow cf)
        {
            if (!await _cfs.CallFlowExistsById(callFlowId))
            {
                return NotFound(PbxHub.Shared.Wrappers.Response.Failed("Unable to find the CallFlow."));
            }

            var callFlow = await _cfs.UpdateCallFlow(callFlowId, cf);

            return callFlow != null 
                ? Ok(new Response<CallFlow>(callFlow, "CallFlow was Updated Successfully.")) 
                : BadRequest(PbxHub.Shared.Wrappers.Response.Failed("An error occurred on the server. Unable to update the CallFlow."));
        }

        /// <summary>
        /// Deletes the entire Call Flow and everything related to it
        /// </summary>
        /// <param name="callFlowId"></param>
        /// <returns></returns>
        [HttpDelete("{callFlowId}")]
        public async Task<ActionResult> Delete(
            [FromRoute] int callFlowId)
        {
            if (!await _cfs.CallFlowExistsById(callFlowId))
            {
                return NotFound(PbxHub.Shared.Wrappers.Response.Failed("Unable to find the CallFlow."));
            }

            return await _cfs.DeleteCallFlow(callFlowId) 
                ? NoContent() 
                : BadRequest(PbxHub.Shared.Wrappers.Response.Failed("An error occurred on the server. Unable to delete the CallFlow."));
        }

        /// <summary>
        /// Adds a new extension to the call flow. Can NOT Add duplicates. Can NOT contain white space.
        /// </summary>
        /// <param name="callFlowId"></param>
        /// <param name="ext"></param>
        /// <returns></returns>
        [HttpPost("Extensions/{callFlowId}")]
        public async Task<ActionResult<CallFlow>> CreateExtension(
            [FromRoute] int callFlowId, [FromBody] Extension ext)
        {
            if (ext.Name.Any(Char.IsWhiteSpace))
            {
                return BadRequest(PbxHub.Shared.Wrappers.Response.Failed("The name cannot contain the space."));
            }

            if (await _cfs.ExtensionExistsByName(callFlowId, ext.Name))
            {
                return NotFound(PbxHub.Shared.Wrappers.Response.Failed("Unable to find the Extension."));
            }

            var callFlow = await _cfs.AddExtension(callFlowId, ext);

            return callFlow != null 
                ? Ok(new Response<CallFlow>(callFlow, "New Extension was Created Successfully.")) 
                : BadRequest(PbxHub.Shared.Wrappers.Response.Failed("An error occurred on the server. Unable to create the Extension."));
        }

        /// <summary>
        /// Changes the name of an extension. If you change the "start" extension then it will generate a new one with the default NoOp step.
        /// </summary>
        /// <param name="callFlowId"></param>
        /// <param name="extList"></param>
        /// <returns></returns>
        [HttpPut("Extensions/{callFlowId}")]
        public async Task<ActionResult<CallFlow>> UpdateExtensions(
            [FromRoute] int callFlowId, [FromBody] List<Extension> extList)
        {
            if (!await _cfs.CallFlowExistsById(callFlowId))
            {
                return NotFound(PbxHub.Shared.Wrappers.Response.Failed("Unable to find the CallFlow."));
            }

            if (extList.Count != 2)
            {
                return BadRequest(PbxHub.Shared.Wrappers.Response.Failed("The extension count is not valid."));
            }

            if (!await _cfs.ExtensionExistsByName(callFlowId, extList[0].Name))
            {
                return NotFound(PbxHub.Shared.Wrappers.Response.Failed("Unable to find the Extension."));
            }

            foreach (var ext in extList)
            {
                if (ext.Name.Any(Char.IsWhiteSpace))
                {
                    return BadRequest(PbxHub.Shared.Wrappers.Response.Failed("The name cannot contain the space."));
                }
            }
            
            var callFlow = await _cfs.UpdateExtension(callFlowId, extList);

            return callFlow != null 
                ? Ok(new Response<CallFlow>(callFlow, "Extension was Updated Successfully.")) 
                : BadRequest(PbxHub.Shared.Wrappers.Response.Failed("An error occurred on the server. Unable to update the Extension."));
        }

        /// <summary>
        /// Deletes an extension and all of its steps. If you delete the "start" extension then it will generate a new one with the default NoOp step.
        /// </summary>
        /// <param name="callFlowId"></param>
        /// <param name="extensionName"></param>
        /// <returns></returns>
        [HttpDelete("Extensions/{callFlowId}/{extensionName}")]
        public async Task<ActionResult> DeleteExtension(
            [FromRoute] int callFlowId, [FromRoute] string extensionName)
        {
            if (!await _cfs.CallFlowExistsById(callFlowId))
            {
                return NotFound(PbxHub.Shared.Wrappers.Response.Failed("Unable to find the CallFlow."));
            }

            if (!await _cfs.ExtensionExistsByName(callFlowId, extensionName))
            {
                return NotFound(PbxHub.Shared.Wrappers.Response.Failed("Unable to find the Extension."));
            }

            var callFlow = await _cfs.DeleteExtension(callFlowId, extensionName);

            return callFlow != null 
                ? NoContent() 
                : BadRequest(PbxHub.Shared.Wrappers.Response.Failed("An error occurred on the server. Unable to delete the Extension."));
        }

        /// <summary>
        /// Adds a new step to the CallFlow. StepExtension must be specified.
        /// </summary>
        /// <param name="callFlowId"></param>
        /// <param name="s"></param>
        /// <returns></returns>
        [HttpPost("Steps/{callFlowId}")]
        public async Task<ActionResult<CallFlow>> CreateStep(
            [FromRoute] int callFlowId, [FromBody] Step s)
        {
            if (s.StepExtension == null)
            {
                return BadRequest(PbxHub.Shared.Wrappers.Response.Failed("The Extension is not set."));
            }

            if (!await _cfs.CallFlowExistsById(callFlowId))
            {
                return NotFound(PbxHub.Shared.Wrappers.Response.Failed("Unable to find the CallFlow."));
            }

            var callFlow = await _cfs.AddStep(callFlowId, s);

            return callFlow != null 
                ? Ok(new Response<CallFlow>(callFlow, "New Step was Created Successfully.")) 
                : BadRequest(PbxHub.Shared.Wrappers.Response.Failed("An error occurred on the server. Unable to create the Step."));
        }


        /// <summary>
        /// Allows the user to change the step destination or app. StepExtension must be specified.
        /// </summary>
        /// <param name="callFlowId"></param>
        /// <param name="s"></param>
        /// <returns></returns>
        [HttpPut("Steps/{callFlowId}")]
        public async Task<ActionResult<CallFlow>> UpdateStep(
            [FromRoute] int callFlowId, [FromBody] Step s)
        {
            if (!await _cfs.CallFlowExistsById(callFlowId))
            {
                return NotFound(PbxHub.Shared.Wrappers.Response.Failed("Unable to find the CallFlow."));
            }

            if (!await _cfs.StepExistsById(s.Id))
            {
                return NotFound(PbxHub.Shared.Wrappers.Response.Failed("Unable to find the Step."));
            }

            if (s.StepExtension == null)
            {
                return BadRequest(PbxHub.Shared.Wrappers.Response.Failed("The Extension is not set."));
            }

            var callFlow = await _cfs.UpdateStep(callFlowId, s);

            return callFlow != null 
                ? Ok(new Response<CallFlow>(callFlow, "Step was Updated Successfully.")) 
                : BadRequest(PbxHub.Shared.Wrappers.Response.Failed("An error occurred on the server. Unable to update the Step."));
        }

        /// <summary>
        /// Deletes a specified step from the Call Flow, and re-numbers the steps as needed.
        /// </summary>
        /// <param name="callFlowId"></param>
        /// <param name="stepId"></param>
        /// <returns></returns>
        [HttpDelete("Steps/{callflowId}/{stepId}")]
        public async Task<ActionResult> DeleteStep(
            [FromRoute] int callFlowId, [FromRoute] int stepId)
        {
            if (!await _cfs.CallFlowExistsById(callFlowId))
            {
                return NotFound(PbxHub.Shared.Wrappers.Response.Failed("Unable to find the CallFlow."));
            }

            if (!await _cfs.StepExistsById(stepId))
            {
                return NotFound(PbxHub.Shared.Wrappers.Response.Failed("Unable to find the Step."));
            }

            var callFlow = await _cfs.DeleteStep(callFlowId, stepId);

            return callFlow != null 
                ? NoContent() 
                : BadRequest(PbxHub.Shared.Wrappers.Response.Failed("An error occurred on the server. Unable to delete the Step."));
        }

        /// <summary>
        /// Returns a Template for createing a new Call Flow
        /// New Call Flows SHOULD be submitted as this template and then edited later.
        /// </summary>
        /// <param name="clientId"></param>
        /// <returns></returns>
        [HttpGet("Template/{clientId}")]
        public async Task<ActionResult<CallFlow>> GetTemplate(
            [FromRoute] int clientId)
        {
            if (!await _cs.ClientExistsById(clientId))
            {
                return NotFound(PbxHub.Shared.Wrappers.Response.Failed("Unable to find the Client."));
            }

            var callFlow = await _cfs.GetCallFlowTemplate(clientId);

            return callFlow != null 
                ? Ok(new Response<CallFlow>(callFlow)) 
                : BadRequest(PbxHub.Shared.Wrappers.Response.Failed("An error occurred on the server. Unable to get the template of the CallFlow."));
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
