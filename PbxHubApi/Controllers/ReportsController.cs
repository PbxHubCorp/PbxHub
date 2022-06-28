using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Threading.Tasks;
using PbxHub.Shared;
using PbxHub.Shared.Wrappers;
using PbxHubApi.Services;
using PbxHubApi.Services.Reporting;
using PbxHubApi.Common.ReportingModels;

namespace PbxHubApi.Controllers
{
    /// <summary>
    /// Allows the user to manage the Reports
    /// </summary>
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]    
    public class ReportsController : ControllerBase
    {
        private readonly IReportsService _rs;
        private readonly IClientService _cs;

        public ReportsController(
            IReportsService rs, IClientService cs)
        {
            _rs = rs;
            _cs = cs;
        }

        /// <summary>
        /// Create the Report with Client ID
        /// </summary>
        /// <param name="clientId"></param>
        /// <param name="reportDto"></param>
        /// <returns></returns>
        [HttpPost("{clientId}")]
        public async Task<ActionResult<ReportDto>> Create(
            [FromRoute] int clientId, [FromBody] EditReportViewModel vm)
        {
            if (!await _cs.ClientExistsById(clientId))
            {
                return NotFound();
            }

            var report = await _rs.CreateReport(clientId, vm.Report, vm.EmailRecipientUserIds);

            return report != null ? Ok(new Response<ReportDto>(report, "New Report was Created Successfully.")) : BadRequest();
        }

        /// <summary>
        /// Get the Report by ID
        /// </summary>
        /// <param name="reportId"></param>
        /// <returns></returns>
        [HttpGet("{reportId}")]
        public async Task<ActionResult<ReportDto>> Get(
            [FromRoute] int reportId)
        {
            if (!await _rs.ReportExistsById(reportId))
            {
                return NotFound();
            }

            var report = await _rs.GetReportById(reportId);
            return report != null ? Ok(new Response<ReportDto>(report)) : NotFound();
        }

        /// <summary>
        /// Update the Report by ID
        /// </summary>
        /// <param name="reportId"></param>
        /// <param name="reportDto"></param>
        /// <returns></returns>
        [HttpPut("{reportId}")]
        public async Task<ActionResult<ReportDto>> Update(
            [FromRoute] int reportId, [FromBody] EditReportViewModel vm)
        {
            if (reportId != vm.Report.ReportId)
            {
                return BadRequest();
            }

            if (!await _rs.ReportExistsById(reportId))
            {
                return NotFound();
            }

            var report = await _rs.UpdateReport(reportId, vm.Report, vm.EmailRecipientUserIds);

            return report != null ? Ok(new Response<ReportDto>(report, "Report was Updated Successfully.")) : BadRequest();
        }

        /// <summary>
        /// Delete the Report
        /// </summary>
        /// <param name="reportId"></param>
        /// <returns></returns>
        [HttpDelete("{reportId}")]
        public async Task<IActionResult> Delete(
            [FromRoute] int reportId)
        {
            if (!await _rs.ReportExistsById(reportId))
            {
                return NotFound();
            }

            return await _rs.DeleteReport(reportId) ? NoContent() : BadRequest();
        }

        [HttpGet("getReportFiles/{reportGuid:guid}")]
        public async Task<IActionResult> GetReportFiles([FromRoute] Guid reportGuid,
            [FromQuery] ListParameters listParameters)
        {
            return Ok(await _rs.GetReportFilesAsync(reportGuid, listParameters));
        }

        [HttpGet("download/{reportGuid:guid}")]
        //[Produces(typeof(Response<FileMetaData>))]
        public async Task<IActionResult> Download([FromRoute] Guid reportGuid)
        {
            var response = await _rs.DownloadReportAsync(reportGuid);
            return Ok(response);
        }

        [HttpGet("trigger/{reportGuid:guid}")]
        public async Task<IActionResult> TriggerReport([FromRoute] Guid reportGuid)
        {
            return Ok(await _rs.TriggerReportAsync(reportGuid));
        }

        [HttpGet("emailRecipients/{reportGuid:guid}")]
        [Produces(typeof(Response<List<int>>))]
        public async Task<IActionResult> GetEmailRecipients([FromRoute] Guid reportGuid)
            => Ok(await _rs.GetEmailRecipientUserIds(reportGuid));
    }

    public class EditReportViewModel
    {
        public ReportDto Report { get; set; }
        public List<int> EmailRecipientUserIds { get; set; }
    }
}
