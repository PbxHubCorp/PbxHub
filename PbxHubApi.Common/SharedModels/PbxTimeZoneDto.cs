using System;
using System.ComponentModel.DataAnnotations;
using PbxHubApi.Database.PbxModels;

namespace PbxHubApi.Common.SharedModels
{
    public class PbxTimeZoneDto
    {
        [Required]
        public int PbxTimeZoneId { get; set; }
        [Required]
        [StringLength(250)]
        public string TimeZoneId { get; set; }
        [Required]
        [StringLength(250)]
        public string StandardName { get; set; }

        public static PbxTimeZoneDto ToDto(PbxTimeZone p) =>
            new PbxTimeZoneDto
            {
                PbxTimeZoneId = p.PbxTimeZoneId,
                TimeZoneId = p.TimeZoneId,
                StandardName = p.StandardName
            };

        public static PbxTimeZone FromDto(PbxTimeZoneDto p) =>
            new PbxTimeZone
            {
                PbxTimeZoneId = p.PbxTimeZoneId,
                TimeZoneId = p.TimeZoneId,
                StandardName = p.StandardName
            };
    }
}
