using System;
using System.ComponentModel.DataAnnotations;
using PbxHubApi.Database.PbxModels;

namespace PbxHubApi.Common.ReportingModels
{
    public enum FilterType
    {
        CallState = 1,
        UserState
    }

    public class FilterDto
    {
        public int FilterId { get; set; }
        [Required]
        [StringLength(50)]
        public string FilterName { get; set; }
        [Required]
        public FilterType Type { get; set; }
        [Required]
        public int StateId { get; set; }
        [Required]
        public int ClientId { get; set; }

        public static FilterDto ToDto(Filter _filter) =>
            new FilterDto
            {
                FilterId = _filter.FilterId,
                FilterName = _filter.Name,
                Type = (FilterType)_filter.Type,
                StateId = _filter.StateId,
                ClientId = _filter.ClientId
            };

        public static Filter FromDto(FilterDto _filterDto) =>
            new Filter
            {
                FilterId = _filterDto.FilterId,
                Name = _filterDto.FilterName,
                Type = ((int)_filterDto.Type),
                StateId = _filterDto.StateId,
                ClientId = _filterDto.ClientId
            };

        public static void Merge(FilterDto filterDto, ref Filter filter)
        {
            filter.Name = filterDto.FilterName;
            filter.Type = ((int)filterDto.Type);
            filter.StateId = filterDto.StateId;
            filter.ClientId = filterDto.ClientId;
        }
    }
}
