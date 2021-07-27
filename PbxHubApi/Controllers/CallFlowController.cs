using Microsoft.AspNetCore.Mvc;
using PbxHubApi.Common.AutoAttendantModels;
using PbxHubApi.Common.CallFlowModels;
using PbxHubApi.Common.Databases.Microsoft.Pbx.Data;
using PbxHubApi.Common.Databases.Microsoft.Pbx.Models;
using PbxHubApi.Common.Services;
using PbxHubApi.Common.SharedModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PbxHubApi.Controllers
{
    /// <summary>
    /// Call Flows are used to route calls to various destinations in order. You can ring a call to multiple queues or users without the call going to voicemail
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class CallFlowController : ControllerBase
    {
        private readonly CdynePBXContext _context;
        private readonly ClientService _cs;
        private readonly CallFlowService _cfs;

        /// <summary>
        /// Call Flows are used to route calls to various destinations in order. You can ring a call to multiple queues or users without the call going to voicemail
        /// </summary>
        public CallFlowController(CdynePBXContext context)
        {
            _context = context;
            _cfs = new CallFlowService(_context);
            _cs = new ClientService(_context);
        }

        /// <summary>
        /// Gets all Call Flows for the specified client.
        /// </summary>
        /// <param name="clientid"></param>
        /// <returns></returns>
        [HttpGet("GetCallFlows/{clientid}")]
        public async Task<ActionResult<IEnumerable<CallFlow>>> GetCallFlowsByClientId(int clientid)
        {
            if (!_cs.ClientExists(clientid))
            {
                return NotFound("Client Not Found");
            }

            return await _cfs.GetCallFlowsByClientId(clientid);
        }

        /// <summary>
        /// Only allows you to adjust the name and Time Zone of the Call Flow.
        /// See methods that pertain to steps and extensions for changing other values.
        /// </summary>
        /// <param name="cf"></param>
        /// <returns></returns>
        [HttpPut("EditCallFlow")]
        public async Task<ActionResult<CallFlow>> ChangeNameAndTimeZone(CallFlow cf)
        {
            if (!_cfs.CallFlowExists(cf.id))
            {
                return NotFound("CallFlow Not Found");
            }

            return await _cfs.ChangeNameAndTimeZone(cf);
        }

        /// <summary>
        /// Returns a single Call Flow based on the specified id.
        /// </summary>
        /// <param name="callflowid"></param>
        /// <returns></returns>
        [HttpGet("GetCallFlow/{callflowid}")]
        public async Task<ActionResult<CallFlow>> GetCallFlow(int callflowid)
        {
            if (!_cfs.CallFlowExists(callflowid))
            {
                return NotFound("CallFlow Not Found");
            }

            return await _cfs.GetCallFlowById(callflowid);
        }


        /// <summary>
        /// Returns a Template for createing a new Call Flow
        /// New Call Flows SHOULD be submitted as this template and then edited later.
        /// </summary>
        /// <param name="clientid"></param>
        /// <returns></returns>
        [HttpGet("GetTemplate/{clientid}")]
        public async Task<ActionResult<CallFlow>> GetCallFlowTemplate(int clientid)
        {
            if (!_cs.ClientExists(clientid))
            {
                return NotFound("Client Not Found");
            }

            return await _cfs.GetCallFlowTemplate(clientid);
        }

        /// <summary>
        /// Creates a new Call Flow for the client specified.
        /// It is recommendad to create the new Call Flow using 
        /// the template returned from api/CallFlow/GetTemplate/{clientid}, and then edit the details as needed.
        /// </summary>
        /// <param name="clientid"></param>
        /// <param name="CF"></param>
        /// <returns></returns>
        [HttpPost("{clientid}")]
        public async Task<ActionResult<CallFlow>> PostCallFlow(int clientid, CallFlow CF)
        {
            //auth check if the authinticated user has permission to manage this client
            if (!_cs.ClientExists(clientid))
            {
                return NotFound("Client Not Found");
            }

            if (CF.ClientId != clientid)
            {
                CF.ClientId = clientid;
            }

            return await _cfs.CreateCallFlow(CF);
        }

        /// <summary>
        /// Deletes the entire Call Flow and everything related to it
        /// </summary>
        /// <param name="callflowid"></param>
        /// <returns></returns>
        [HttpDelete("DeleteCallFlow/{callflowid}")]
        public async Task<ActionResult> DeleteCallFlow(int callflowid)
        {
            if (!_cfs.CallFlowExists(callflowid))
            {
                return NotFound("CallFlow Not Found");
            }

            if (await _cfs.DeleteCallFlow(callflowid))
            {
                return NoContent();
            }
            else
            {
                return BadRequest("Unable to Delete");
            }
        }

        /// <summary>
        /// Returns all extensions used in the call flow.
        /// </summary>
        /// <param name="callflowid"></param>
        /// <returns></returns>
        [HttpGet("GetExtensions/{callflowid}")]
        public async Task<ActionResult<IEnumerable<Extension>>> GetExtensions(int callflowid)
        {
            if (!_cfs.CallFlowExists(callflowid))
            {
                return NotFound("CallFlow Not Found");
            }

            return await _cfs.GetExtensions(callflowid);
        }

        /// <summary>
        /// Adds a new extension to the call flow. Can NOT Add duplicates. Can NOT contain white space.
        /// </summary>
        /// <param name="callflowid"></param>
        /// <param name="ext"></param>
        /// <returns></returns>
        [HttpPost("AddExtension/{callflowid}")]
        public async Task<ActionResult<CallFlow>> PostExtension(int callflowid, Extension ext)
        {

            if (ext.Name.Contains(" "))
            {
                return BadRequest("Extension Can NOT Contain Whitespace Characters");
            }

            if (_cfs.ExtensionExists(callflowid, ext.Name))
            {
                return BadRequest("Extension Already Exists");
            }

            return await _cfs.AddExtension(callflowid, ext);
        }

        /// <summary>
        /// Changes the name of an extension. If you change the "start" extension then it will generate a new one with the default NoOp step.
        /// </summary>
        /// <param name="callflowid"></param>
        /// <param name="extlist"></param>
        /// <returns></returns>
        [HttpPut("ChangeExtension/{callflowid}")]
        public async Task<ActionResult<CallFlow>> PutExtension(int callflowid, List<Extension> extlist)
        {
            if (extlist.Count != 2)
            {
                return NotFound("Only Two extensions can be submited they should be submitted in order old then new");
            }

            if (!_cfs.ExtensionExists(callflowid, extlist[0].Name))
            {
                return BadRequest("Current Extension must be submitted as the first item");
            }

            foreach (var ext in extlist)
            {
                if (ext.Name.Any(Char.IsWhiteSpace))
                {
                    return BadRequest("Extension Can NOT Contain Whitespace Characters");
                }
            }
            
            return await _cfs.ChangeExtensionName(callflowid, extlist);
        }

        /// <summary>
        /// Deletes an extension and all of its steps. If you delete the "start" extension then it will generate a new one with the default NoOp step.
        /// </summary>
        /// <param name="callflowid"></param>
        /// <param name="extensionname"></param>
        /// <returns></returns>
        [HttpDelete("DeleteExtension/{callflowid}/{extensionname}")]
        public async Task<ActionResult<CallFlow>> DeleteExtension(int callflowid, string extensionname)
        {
            if (!_cfs.CallFlowExists(callflowid))
            {
                return NotFound("CallFlow Not Found");
            }

            if (!_cfs.ExtensionExists(callflowid, extensionname))
            {
                return NotFound("Extension Not Found");
            }

            return await _cfs.DeleteExtension(callflowid, extensionname);
        }

        /// <summary>
        /// Adds a new step to the CallFlow. StepExtension must be specified.
        /// </summary>
        /// <param name="callflowid"></param>
        /// <param name="s"></param>
        /// <returns></returns>
        [HttpPost("AddStep/{callflowid}")]
        public async Task<ActionResult<CallFlow>> AddStep(int callflowid, Step s)
        {
            if (s.StepExtension == null)
            {
                return BadRequest("StepExtension MUST Be Specified");
            }

            if (!_cfs.CallFlowExists(callflowid))
            {
                return NotFound("CallFlow Not Found");
            }

            if (await _cfs.StepExists(s.Id))
            {
                return NotFound("Step already exists try edit");
            }

            return await _cfs.AddNewStep(callflowid, s);
        }


        /// <summary>
        /// Allows the user to change the step destination or app. StepExtension must be specified.
        /// </summary>
        /// <param name="callflowid"></param>
        /// <param name="s"></param>
        /// <returns></returns>
        [HttpPut("EditStep/{callflowid}")]
        public async Task<ActionResult<CallFlow>> EditStep(int callflowid, Step s)
        {

            if (!await _cfs.StepExists(s.Id))
            {
                return NotFound("Step Not Found");
            }

            if (s.StepExtension == null)
            {
                return BadRequest("StepExtension MUST Be Specified");
            }

            if (!_cfs.CallFlowExists(callflowid))
            {
                return NotFound("CallFlow Not Found");
            }
                        
            return await _cfs.EditStep(callflowid, s);
        }

        /// <summary>
        /// Deletes a specified step from the Call Flow, and re-numbers the steps as needed.
        /// </summary>
        /// <param name="callflowid"></param>
        /// <param name="stepid"></param>
        /// <returns></returns>
        [HttpDelete("DeleteStep/{callflowid}/{stepid}")]
        public async Task<ActionResult<CallFlow>> DeleteStep(int callflowid, int stepid)
        {
            if (!_cfs.CallFlowExists(callflowid))
            {
                return NotFound("CallFlow Not Found");
            }

            if (!await _cfs.StepExists(stepid))
            {
                return NotFound("Step Not Found");
            }

            return await _cfs.DeleteStep(callflowid, stepid);
        }

        /// <summary>
        /// Gets all elligable timezones.
        /// </summary>
        /// <returns></returns>
        [HttpGet("GetTimeZones")]
        public async Task<ActionResult<IEnumerable<PbxTimeZone>>> GetTimeZones()
        {
            return await _cfs.GetAllTimeZones();
        }

        /// <summary>
        /// Gets the eligable destination types for Call Flows
        /// </summary>
        /// <param name="clientid"></param>
        /// <returns></returns>
        [HttpGet("GetDestinationTypes/{clientid}")]
        public async Task<ActionResult<List<DestinationType>>> DestinationTypes(int clientid)
        {
            return await _cfs.GetDetinationTypes();
        }

    }
}
