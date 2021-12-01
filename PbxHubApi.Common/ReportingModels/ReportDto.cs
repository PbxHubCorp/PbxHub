using System;
using System.ComponentModel.DataAnnotations;
using PbxHubApi.Database.PbxModels;

namespace PbxHubApi.Common.ReportingModels
{
    public class ReportDto
    {
        public int ReportId { get; set; }
        [Required]
        [StringLength(50)]
        public string ReportName { get; set; }
        [Required]
        [StringLength(10)]
        public string Delivery { get; set; }
        [Required]
        [StringLength(10)]
        public string Type { get; set; }
        [Required]
        [StringLength(10)]
        public string Schedule { get; set; }
        [Required]
        public int FilterId { get; set; }
        [Required]
        [StringLength(50)]
        public string FilterName { get; set; }
        public DateTime Time { get; set; }
        [Required]
        public int ClientId { get; set; }

        public static ReportDto ToDto(Report _report) =>
            new ReportDto
            {
                ReportId = _report.Id,
                ReportName = _report.Name,
                Delivery = _report.Delivery,
                Type = _report.Type,
                Schedule = _report.Schedule,
                FilterId = _report.FilterId,
                Time = _report.Time,
                ClientId = _report.ClientId
            };

        public static Report FromDto(ReportDto _reportDto) =>
            new Report
            {
                Id = _reportDto.ReportId,
                Name = _reportDto.ReportName,
                Delivery = _reportDto.Delivery,
                Type = _reportDto.Type,
                Schedule = _reportDto.Schedule,
                FilterId = _reportDto.FilterId,
                Time = _reportDto.Time,
                ClientId = _reportDto.ClientId
            };

        public static void Merge(ReportDto reportDto, ref Report report)
        {
            report.Name = reportDto.ReportName;
            report.Delivery = reportDto.Delivery;
            report.Type = reportDto.Type;
            report.Schedule = reportDto.Schedule;
            report.FilterId = reportDto.FilterId;
            report.Time = reportDto.Time;
            report.ClientId = reportDto.ClientId;
        }
    }
}
