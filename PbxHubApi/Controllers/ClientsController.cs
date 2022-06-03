using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Collections.Generic;
using System.Threading.Tasks;
using PbxHub.Shared.Wrappers;
using PbxHubApi.Filters;
using PbxHubApi.Helpers;
using PbxHubApi.Services;
using PbxHubApi.Services.Reporting;
using PbxHubApi.Common.ClientModels;
using PbxHubApi.Common.AuthModels;
using PbxHubApi.Common.AutoAttendantModels;
using PbxHubApi.Common.CallBlockingModels;
using PbxHubApi.Common.CallFlowModels;
using PbxHubApi.Common.NumberRouteModels;
using PbxHubApi.Common.QueueModels;
using PbxHubApi.Common.SharedModels;
using PbxHubApi.Common.SoundModels;
using PbxHubApi.Common.UserModels;
using PbxHubApi.Common.ReportingModels;

namespace PbxHubApi.Controllers
{
    /// <summary>
    /// Client controller is used to control the client settings as well get complete lists of most objects for each client.
    /// </summary>
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ClientsController : ControllerBase
    {
        private readonly IClientService _cs;
        private readonly IAutoAttendantService _aas;
        private readonly IBlockNumberService _bns;
        private readonly ICallerIdPoolService _cips;
        private readonly ICallFlowService _cfs;
        private readonly INumberRoutingService _nrs;
        private readonly IQueueService _qs;
        private readonly IUserService _us;
        private readonly ISoundFileService _sfs;
        private readonly IReportsService _rs;
        private readonly IFiltersService _fs;
        private readonly IUriService _uris;

        /// <summary>
        /// Client controller is used to control the client settings as well get complete lists of most objects for each client.
        /// </summary>
        public ClientsController(
            IClientService cs, IAutoAttendantService aas, IBlockNumberService bns, ICallerIdPoolService cips, ICallFlowService cfs,
            INumberRoutingService nrs, IQueueService qs, IUserService us, ISoundFileService sfs, IReportsService rs,
            IFiltersService fs, IUriService uris)
        {
            _cs = cs;
            _aas = aas;
            _bns = bns;
            _cips = cips;
            _cfs = cfs;
            _nrs = nrs;
            _qs = qs;
            _us = us;
            _sfs = sfs;
            _rs = rs;
            _fs = fs;
            _uris = uris;
        }

        /// <summary>
        /// Gets all clients for admin user and customer service this will return a complete list and should not be allowed for users without permission
        /// </summary>
        /// <param name="pageFilter"></param>
        /// <param name="searchFilter"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ClientDto>>> GetList(
            [FromQuery] PaginationFilter pageFilter, [FromQuery] SearchFilter searchFilter)
        {
            var route = Request.Path.Value;
            var validPageFilter = new PaginationFilter(pageFilter.PageNumber, pageFilter.PageSize);
            var validSearchFilter = new SearchFilter(searchFilter.SearchText);
            var (pagedData, totalRecords) = await _cs.GetClients(validPageFilter.PageNumber, validPageFilter.PageSize, validSearchFilter.SearchText);
            var pagedResponse = PaginationHelper.CreatePagedReponse<ClientDto>(pagedData, validPageFilter, totalRecords, _uris, route);
            return Ok(pagedResponse);
        }

        /// <summary>
        /// Returns all of the Clients that are part of the same account
        /// </summary>
        /// <param name="clientId"></param>
        /// <param name="pageFilter"></param>
        /// <param name="searchFilter"></param>
        /// <returns></returns>
        [HttpGet("Clients/{clientId}")]
        public async Task<ActionResult<IEnumerable<ClientDto>>> GetClients(
            [FromRoute] int clientId, [FromQuery] PaginationFilter pageFilter, [FromQuery] SearchFilter searchFilter)
        {
            //(based on client parentid column)
            if (!await _cs.ClientExistsById(clientId))
            {
                return NotFound(PbxHub.Shared.Wrappers.Response.Failed("Unable to find the Client."));
            }

            var route = Request.Path.Value;
            var validPageFilter = new PaginationFilter(pageFilter.PageNumber, pageFilter.PageSize);
            var validSearchFilter = new SearchFilter(searchFilter.SearchText);
            var (pagedData, totalRecords) = await _cs.GetClients(validPageFilter.PageNumber, validPageFilter.PageSize, validSearchFilter.SearchText, clientId);
            var pagedResponse = PaginationHelper.CreatePagedReponse<ClientDto>(pagedData, validPageFilter, totalRecords, _uris, route);
            return Ok(pagedResponse);
        }

        /// <summary>
        /// Creates a new client
        /// </summary>
        /// <param name="clientDto"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult<ClientDto>> Create(
            [FromBody] ClientDto clientDto)
        {
            var client = await _cs.CreateClient(clientDto);
            return client != null 
                ? Ok(new Response<ClientDto>(client, "New Client was Created Successfully.")) 
                : BadRequest(PbxHub.Shared.Wrappers.Response.Failed("An error occurred on the server. Unable to create the Client."));
        }

        /// <summary>
        /// Gets a single clients details
        /// </summary>
        /// <param name="clientId"></param>
        /// <returns></returns>
        [HttpGet("{clientId}")]
        public async Task<ActionResult<ClientDto>> Get(
            [FromRoute] int clientId)
        {
            if (!await _cs.ClientExistsById(clientId))
            {
                return NotFound(PbxHub.Shared.Wrappers.Response.Failed("Unable to find the Client."));
            }

            var client = await _cs.GetClientById(clientId);
            return client != null 
                ? Ok(new Response<ClientDto>(client)) 
                : BadRequest(PbxHub.Shared.Wrappers.Response.Failed("An error occurred on the server. Unable to get the Client."));
        }

        /// <summary>
        /// Edits a clients details
        /// </summary>
        /// <param name="clientId"></param>
        /// <param name="clientDto"></param>
        /// <returns></returns>
        [HttpPut("{clientId}")]
        public async Task<ActionResult<ClientDto>> Update(
            [FromRoute] int clientId, [FromBody] ClientDto clientDto)
        {
            if (clientId != clientDto.ClientId)
            {
                return BadRequest(PbxHub.Shared.Wrappers.Response.Failed("The Id of the Client is not matching."));
            }

            if (!await _cs.ClientExistsById(clientId))
            {
                return NotFound(PbxHub.Shared.Wrappers.Response.Failed("Unable to find the Client."));
            }

            var client = await _cs.UpdateClient(clientId, clientDto);

            return client != null 
                ? Ok(new Response<ClientDto>(client, "Client was Updated Successfully.")) 
                : BadRequest(PbxHub.Shared.Wrappers.Response.Failed("An error occurred on the server. Unable to update the Client."));
        }

        /// <summary>
        /// Archives a client
        /// </summary>
        /// <param name="clientId"></param>
        /// <returns></returns>
        [HttpDelete("{clientId}")]
        public async Task<IActionResult> Delete(
            [FromRoute] int clientId)
        {
            if (!await _cs.ClientExistsById(clientId))
            {
                return NotFound(PbxHub.Shared.Wrappers.Response.Failed("Unable to find the Client."));
            }

            return await _cs.Archive(clientId, _us) 
                ? NoContent() 
                : BadRequest(PbxHub.Shared.Wrappers.Response.Failed("An error occurred on the server. Unable to delete the Client."));
        }

        /// <summary>
        /// Get Permission
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        [HttpGet("Permission")]
        public async Task<ActionResult<bool>> GetPermission(
            [FromQuery] LoginInfoFilter filter)
        {
            LoginInfoFilter validFilter = new LoginInfoFilter(filter.Email, filter.Password);

            LoginInfo loginInfo = new LoginInfo();
            loginInfo.email = validFilter.Email;
            loginInfo.password = validFilter.Password;

            var (ret, message) = await _cs.GetPermission(loginInfo);

            return Ok(new Response<bool>(ret, message));            
        }

        /// <summary>
        /// Gets all AutoAttendants for the specified client.
        /// </summary>
        /// <param name="clientId"></param>
        /// <param name="pageFilter"></param>
        /// <param name="searchFilter"></param>
        /// <returns></returns>
        [HttpGet("AutoAttendants/{clientId}")]
        public async Task<ActionResult<IEnumerable<AutoAttendant>>> GetAutoAttendants(
            [FromRoute] int clientId, [FromQuery] PaginationFilter pageFilter, [FromQuery] SearchFilter searchFilter)
        {
            if (!await _cs.ClientExistsById(clientId)) //AUTH: Check auth user has permission to manage this client and apply to every method that has client id
            {
                return NotFound(PbxHub.Shared.Wrappers.Response.Failed("Unable to find the Client."));
            }

            var route = Request.Path.Value;
            var validPageFilter = new PaginationFilter(pageFilter.PageNumber, pageFilter.PageSize);
            var validSearchFilter = new SearchFilter(searchFilter.SearchText);
            var (pagedData, totalRecords) = await _aas.GetAutoAttendantsByClientId(clientId, validPageFilter.PageNumber, validPageFilter.PageSize, validSearchFilter.SearchText);
            var pagedResponse = PaginationHelper.CreatePagedReponse<AutoAttendant>(pagedData, validPageFilter, totalRecords, _uris, route);
            return Ok(pagedResponse);
        }

        /// <summary>
        /// Get all Block phone numbers for the specified client
        /// </summary>
        /// <param name="clientId"></param>
        /// <param name="pageFilter"></param>
        /// <param name="searchFilter"></param>
        /// <returns></returns>
        [HttpGet("BlockNumbers/{clientId}")]
        public async Task<ActionResult<IEnumerable<BlockNumber>>> GetBlockNumbers(
            [FromRoute] int clientId, [FromQuery] PaginationFilter pageFilter, [FromQuery] SearchFilter searchFilter)
        {
            if (!await _cs.ClientExistsById(clientId))
            {
                return NotFound(PbxHub.Shared.Wrappers.Response.Failed("Unable to find the Client."));
            }

            var route = Request.Path.Value;
            var validPageFilter = new PaginationFilter(pageFilter.PageNumber, pageFilter.PageSize);
            var validSearchFilter = new SearchFilter(searchFilter.SearchText);
            var (pagedData, totalRecords) = await _bns.GetBlockNumbersByCliendId(clientId, validPageFilter.PageNumber, validPageFilter.PageSize, validSearchFilter.SearchText);
            var pagedResponse = PaginationHelper.CreatePagedReponse<BlockNumber>(pagedData, validPageFilter, totalRecords, _uris, route);
            return Ok(pagedResponse);
        }

        /// <summary>
        /// Gets all CallerId Pools for the specified client
        /// </summary>
        /// <param name="clientId"></param>
        /// <param name="pageFilter"></param>
        /// <param name="searchFilter"></param>
        /// <returns></returns>
        [HttpGet("CallerIdPools/{clientId}")]
        public async Task<ActionResult<IEnumerable<CallerIdPool>>> GetCallerIdPools(
            [FromRoute] int clientId, [FromQuery] PaginationFilter pageFilter, [FromQuery] SearchFilter searchFilter)
        {
            if (!await _cs.ClientExistsById(clientId)) //AUTH Check that the authinticated user has permission to manage this client
            {
                return NotFound(PbxHub.Shared.Wrappers.Response.Failed("Unable to find the Client."));
            }

            var route = Request.Path.Value;
            var validPageFilter = new PaginationFilter(pageFilter.PageNumber, pageFilter.PageSize);
            var validSearchFilter = new SearchFilter(searchFilter.SearchText);
            var (pagedData, totalRecords) = await _cips.GetCallerIdPoolsByClientId(clientId, validPageFilter.PageNumber, validPageFilter.PageSize, validSearchFilter.SearchText);
            var pagedResponse = PaginationHelper.CreatePagedReponse<CallerIdPool>(pagedData, validPageFilter, totalRecords, _uris, route);
            return Ok(pagedResponse);
        }

        /// <summary>
        ///  Gets all CallFlows for the specified client.
        /// </summary>
        /// <param name="clientId"></param>
        /// <param name="pageFilter"></param>
        /// <param name="searchFilter"></param>
        /// <returns></returns>
        [HttpGet("CallFlows/{clientId}")]
        public async Task<ActionResult<IEnumerable<CallFlow>>> GetCallFlows(
            [FromRoute] int clientId, [FromQuery] PaginationFilter pageFilter, [FromQuery] SearchFilter searchFilter)
        {
            if (!await _cs.ClientExistsById(clientId))
            {
                return NotFound(PbxHub.Shared.Wrappers.Response.Failed("Unable to find the Client."));
            }

            var route = Request.Path.Value;
            var validPageFilter = new PaginationFilter(pageFilter.PageNumber, pageFilter.PageSize);
            var validSearchFilter = new SearchFilter(searchFilter.SearchText);
            var (pagedData, totalRecords) = await _cfs.GetCallFlowsByClientId(clientId, validPageFilter.PageNumber, validPageFilter.PageSize, validSearchFilter.SearchText);
            var pagedResponse = PaginationHelper.CreatePagedReponse<CallFlow>(pagedData, validPageFilter, totalRecords, _uris, route);
            return Ok(pagedResponse);
        }

        /// <summary>
        /// Gets all number routes for the specified client.
        /// </summary>
        /// <param name="clientId"></param>
        /// <param name="pageFilter"></param>
        /// <param name="searchFilter"></param>
        /// <returns></returns>
        [HttpGet("NumberRoutes/{clientId}")]
        public async Task<ActionResult<IEnumerable<NumberRoute>>> GetNumberRoutes(
            [FromRoute] int clientId, [FromQuery] PaginationFilter pageFilter, [FromQuery] SearchFilter searchFilter)
        {
            if (!await _cs.ClientExistsById(clientId))
            {
                return NotFound(PbxHub.Shared.Wrappers.Response.Failed("Unable to find the Client."));
            }

            var route = Request.Path.Value;
            var validPageFilter = new PaginationFilter(pageFilter.PageNumber, pageFilter.PageSize);
            var validSearchFilter = new SearchFilter(searchFilter.SearchText);
            var (pagedData, totalRecords) = await _nrs.GetNumberRoutesByClientId(clientId, validPageFilter.PageNumber, validPageFilter.PageSize, validSearchFilter.SearchText);
            var pagedResponse = PaginationHelper.CreatePagedReponse<NumberRoute>(pagedData, validPageFilter, totalRecords, _uris, route);
            return Ok(pagedResponse);
        }

        /// <summary>
        /// Gets all Queues for the specified client
        /// </summary>
        /// <param name="clientId"></param>
        /// <param name="pageFilter"></param>
        /// <param name="searchFilter"></param>
        /// <returns></returns>
        [HttpGet("Queues/{clientId}")]
        public async Task<ActionResult<IEnumerable<QueueDto>>> GetQueues(
            [FromRoute] int clientId, [FromQuery] PaginationFilter pageFilter, [FromQuery] SearchFilter searchFilter)
        {
            if (!await _cs.ClientExistsById(clientId))
            {
                return NotFound(PbxHub.Shared.Wrappers.Response.Failed("Unable to find the Client."));
            }

            var route = Request.Path.Value;
            var validPageFilter = new PaginationFilter(pageFilter.PageNumber, pageFilter.PageSize);
            var validSearchFilter = new SearchFilter(searchFilter.SearchText);
            var (pagedData, totalRecords) = await _qs.GetQueuesByClientId(clientId, validPageFilter.PageNumber, validPageFilter.PageSize, validSearchFilter.SearchText);
            var pagedResponse = PaginationHelper.CreatePagedReponse<QueueDto>(pagedData, validPageFilter, totalRecords, _uris, route);
            return Ok(pagedResponse);
        }

        /// <summary>
        ///  Gets all users for the specified client.
        /// </summary>
        /// <param name="clientId"></param>
        /// <param name="pageFilter"></param>
        /// <param name="searchFilter"></param>
        /// <returns></returns>
        [HttpGet("Users/{clientId}")]
        public async Task<ActionResult<IEnumerable<UserDto>>> GetPhoneUsers(
            [FromRoute] int clientId, [FromQuery] PaginationFilter pageFilter, [FromQuery] SearchFilter searchFilter)
        {
            if (!await _cs.ClientExistsById(clientId))
            {
                return NotFound(PbxHub.Shared.Wrappers.Response.Failed("Unable to find the Client."));
            }

            var route = Request.Path.Value;
            var validPageFilter = new PaginationFilter(pageFilter.PageNumber, pageFilter.PageSize);
            var validSearchFilter = new SearchFilter(searchFilter.SearchText);
            var (pagedData, totalRecords) = await _us.GetPhoneUsersByClientId(clientId, validPageFilter.PageNumber, validPageFilter.PageSize, validSearchFilter.SearchText);
            var pagedResponse = PaginationHelper.CreatePagedReponse<UserDto>(pagedData, validPageFilter, totalRecords, _uris, route);
            return Ok(pagedResponse);
        }

        /// <summary>
        /// Gets all sound files for the specified client.
        /// </summary>
        /// <param name="clientId"></param>
        /// <param name="pageFilter"></param>
        /// <param name="searchFilter"></param>
        /// <returns></returns>
        [HttpGet("SoundFiles/{clientId}")]
        public async Task<ActionResult<IEnumerable<SoundFileDto>>> GetSoundFiles(
            [FromRoute] int clientId, [FromQuery] PaginationFilter pageFilter, [FromQuery] SearchFilter searchFilter)
        {
            if (!await _cs.ClientExistsById(clientId))
            {
                return NotFound(PbxHub.Shared.Wrappers.Response.Failed("Unable to find the Client."));
            }

            var route = Request.Path.Value;
            var validPageFilter = new PaginationFilter(pageFilter.PageNumber, pageFilter.PageSize);
            var validSearchFilter = new SearchFilter(searchFilter.SearchText);
            var (pagedData, totalRecords) = await _sfs.GetSoundList(clientId, validPageFilter.PageNumber, validPageFilter.PageSize, validSearchFilter.SearchText);
            var pagedResponse = PaginationHelper.CreatePagedReponse<SoundFileDto>(pagedData, validPageFilter, totalRecords, _uris, route);
            return Ok(pagedResponse);
        }

        /// <summary>
        /// Gets all Reports for the specified client.
        /// </summary>
        /// <param name="clientId"></param>
        /// <param name="pageFilter"></param>
        /// <param name="searchFilter"></param>
        /// <returns></returns>
        [HttpGet("Reports/{clientId}")]
        public async Task<ActionResult<IEnumerable<ReportDto>>> GetReports(
            [FromRoute] int clientId, [FromQuery] PaginationFilter pageFilter, [FromQuery] SearchFilter searchFilter)
        {
            if (!await _cs.ClientExistsById(clientId))
            {
                return NotFound(PbxHub.Shared.Wrappers.Response.Failed("Unable to find the Client."));
            }

            var route = Request.Path.Value;
            var validPageFilter = new PaginationFilter(pageFilter.PageNumber, pageFilter.PageSize);
            var validSearchFilter = new SearchFilter(searchFilter.SearchText);
            var (pagedData, totalRecords) = await _rs.GetReportsByClientId(clientId, validPageFilter.PageNumber, validPageFilter.PageSize, validSearchFilter.SearchText);
            var pagedResponse = PaginationHelper.CreatePagedReponse<ReportDto>(pagedData, validPageFilter, totalRecords, _uris, route);
            return Ok(pagedResponse);
        }

        /// <summary>
        /// Gets all ReportFilters for the specified client.
        /// </summary>
        /// <param name="clientId"></param>
        /// <param name="pageFilter"></param>
        /// <param name="searchFilter"></param>
        /// <returns></returns>
        [HttpGet("ReportFilters/{clientId}")]
        public async Task<ActionResult<IEnumerable<FilterDto>>> GetReportFilters(
            [FromRoute] int clientId, [FromQuery] PaginationFilter pageFilter, [FromQuery] SearchFilter searchFilter)
        {
            if (!await _cs.ClientExistsById(clientId))
            {
                return NotFound(PbxHub.Shared.Wrappers.Response.Failed("Unable to find the Client."));
            }

            var route = Request.Path.Value;
            var validPageFilter = new PaginationFilter(pageFilter.PageNumber, pageFilter.PageSize);
            var validSearchFilter = new SearchFilter(searchFilter.SearchText);
            var (pagedData, totalRecords) = await _fs.GetFiltersByClientId(clientId, validPageFilter.PageNumber, validPageFilter.PageSize, validSearchFilter.SearchText);
            var pagedResponse = PaginationHelper.CreatePagedReponse<FilterDto>(pagedData, validPageFilter, totalRecords, _uris, route);
            return Ok(pagedResponse);
        }

        /// <summary>
        /// Gets all users with voicemail enabled for the specified client.
        /// </summary>
        /// <param name="clientId"></param>
        /// <returns></returns>
        [HttpGet("VoicemailUsers/{clientId}")]
        public async Task<ActionResult<IEnumerable<UserDto>>> GetVoicemailUsers(
            [FromRoute] int clientId)
        {
            if (!await _cs.ClientExistsById(clientId))
            {
                return NotFound(PbxHub.Shared.Wrappers.Response.Failed("Unable to find the Client."));
            }

            var users = await _us.GetVoicemailUsers(clientId);

            return Ok(new Response<IEnumerable<UserDto>>(users));
        }

        /// <summary>
        /// This is the destination types that were made for auto attendant and should be refactored as such eventually
        /// </summary>
        /// <returns></returns>
        [HttpGet("DestinationTypes")]
        public async Task<ActionResult<IEnumerable<DestinationType>>> DestinationTypes()
        {
            var destinationTypes = await _cs.GetDestinationTypes();
            return Ok(new Response<IEnumerable<DestinationType>>(destinationTypes));
        }

        /// <summary>
        /// Returns all eligable time zones
        /// </summary>
        /// <returns></returns>
        [HttpGet("PbxTimeZones")]
        public async Task<ActionResult<IEnumerable<PbxTimeZoneDto>>> GetTimeZones(
            [FromQuery] PaginationFilter pageFilter, [FromQuery] SearchFilter searchFilter)
        {
            var route = Request.Path.Value;
            var validPageFilter = new PaginationFilter(pageFilter.PageNumber, pageFilter.PageSize);
            var validSearchFilter = new SearchFilter(searchFilter.SearchText);
            var (pagedData, totalRecords) = await _cs.GetAllTimeZones(validPageFilter.PageNumber, validPageFilter.PageSize, validSearchFilter.SearchText);
            var pagedResponse = PaginationHelper.CreatePagedReponse<PbxTimeZoneDto>(pagedData, validPageFilter, totalRecords, _uris, route);
            return Ok(pagedResponse);
        }

        /// <summary>
        /// Checks to See if any dialplans have tts enabled
        /// </summary>
        /// <param name="clientId"></param>
        /// <returns></returns>
        [HttpGet("CheckForTts/{clientId}")]
        public async Task<ActionResult<bool>> CheckForTts(
            [FromRoute] int clientId)
        {
            if (!await _cs.ClientExistsById(clientId))
            {
                return NotFound(PbxHub.Shared.Wrappers.Response.Failed("Unable to find the Client."));
            }

            return Ok(new Response<bool>(await _cs.CheckForTts(clientId)));
        }
    }
}
