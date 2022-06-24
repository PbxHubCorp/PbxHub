using System;
using System.ComponentModel.DataAnnotations;
using PbxHubApi.Database.PbxModels;

namespace PbxHubApi.Common.ReportingModels
{
    public enum Delivery
    {
        Email = 1,
        Folder,
        Browser
    }

    public enum ReportType
    {
        Excel = 1,
        CSV,
        Graph
    }

    public enum Schedule
    {
        Daily = 1,
        Weekly,
        Monthly,
        Once
    }

    public class ReportDto
    {
        public int ReportId { get; set; }
        [Required]
        [StringLength(50)]
        public string ReportName { get; set; }
        [Required]
        public Delivery Delivery { get; set; }
        [Required]
        public ReportType Type { get; set; }
        [Required]
        public Schedule Schedule { get; set; }
        [Required]
        public int FilterId { get; set; }
        [Required]
        [StringLength(50)]
        public string FilterName { get; set; }
        public DateTime Time { get; set; }
        public int ClientId { get; set; }

        public Guid ReportGuid { get; set; }

        public static ReportDto ToDto(Report _report) =>
            new ReportDto
            {
                ReportId = _report.Id,
                ReportName = _report.Name,
                Delivery = (Delivery)_report.Delivery,
                Type = (ReportType)_report.Type,
                Schedule = (Schedule)_report.Schedule,
                FilterId = _report.FilterId,
                Time = _report.Time,
                ClientId = _report.ClientId,
                ReportGuid = _report.ReportGuid
            };

        public static Report FromDto(ReportDto _reportDto) =>
            new Report
            {
                Id = _reportDto.ReportId,
                Name = _reportDto.ReportName,
                Delivery = ((int)_reportDto.Delivery),
                Type = ((int)_reportDto.Type),
                Schedule = ((int)_reportDto.Schedule),
                FilterId = _reportDto.FilterId,
                Time = _reportDto.Time,
                ClientId = _reportDto.ClientId,
                ReportGuid = _reportDto.ReportGuid
            };

        public static Report CreateReport(ReportDto reportDto, Guid reportGuid = new Guid())
         => new()
            {
                Id = reportDto.ReportId,
                Name = reportDto.ReportName,
                Delivery = ((int)reportDto.Delivery),
                Type = ((int)reportDto.Type),
                Schedule = ((int)reportDto.Schedule),
                FilterId = reportDto.FilterId,
                Time = reportDto.Time,
                ClientId = reportDto.ClientId,
                ReportGuid = reportGuid
            };


        public static void Merge(ReportDto reportDto, ref Report report)
        {
            report.Name = reportDto.ReportName;
            report.Delivery = ((int)reportDto.Delivery);
            report.Type = ((int)reportDto.Type);
            report.Schedule = ((int)reportDto.Schedule);
            report.FilterId = reportDto.FilterId;
            report.Time = reportDto.Time;
            report.ClientId = reportDto.ClientId;
        }
    }
}
