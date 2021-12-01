using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PbxHubApi.Wrappers;
using PbxHubApi.Services;
using PbxHubApi.Services.Reporting;
using PbxHubApi.Common.ReportingModels;

namespace PbxHubApi.Controllers
{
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

        [HttpPost("{clientId}")]
        public async Task<ActionResult<ReportDto>> Create(
            [FromRoute] int clientId, [FromBody] ReportDto reportDto)
        {
            if (!await _cs.ClientExistsById(clientId))
            {
                return NotFound();
            }

            var report = await _rs.CreateReport(clientId, reportDto);

            return report != null ? Ok(new Response<ReportDto>(report, "New Report war Created Successfully.")) : BadRequest();
        }

        [HttpGet("{reportId}")]
        public async Task<ActionResult<ReportDto>> Get(
            [FromRoute] int reportId)
        {
            var report = await _rs.GetReportById(reportId);
            return report != null ? Ok(new Response<ReportDto>(report)) : NotFound();
        }

        [HttpPut("{reportId}")]
        public async Task<ActionResult<ReportDto>> Update(
            [FromRoute] int reportId, [FromBody] ReportDto reportDto)
        {
            if (reportId != reportDto.ReportId)
            {
                return BadRequest();
            }

            if (!await _rs.ReportExistsById(reportId))
            {
                return NotFound();
            }

            var report = await _rs.UpdateReport(reportId, reportDto);

            return report != null ? Ok(new Response<ReportDto>(report, "Report was Updated Successfully.")) : BadRequest();
        }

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

        [HttpGet("Deliveries")]
        public async Task<ActionResult<IEnumerable<string>>> GetDeliveries()
        {
            var deliveries = await _rs.GetDeliveries();
            return Ok(new Response<IEnumerable<string>>(deliveries));
        }

        [HttpGet("Types")]
        public async Task<ActionResult<IEnumerable<string>>> GetTypes()
        {
            var deliveries = await _rs.GetTypes();
            return Ok(new Response<IEnumerable<string>>(deliveries));
        }

        [HttpGet("Schedules")]
        public async Task<ActionResult<IEnumerable<string>>> GetSchedules()
        {
            var deliveries = await _rs.GetSchedules();
            return Ok(new Response<IEnumerable<string>>(deliveries));
        }
    }
}
