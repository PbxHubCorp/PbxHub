using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using PbxHubApi.Common.DtoHelpers;
using PbxHubApi.Database.PbxModels;

namespace PbxHubApi.Common.ReportingModels
{
    public enum CallDirectionType
    {
        Any = 1,
        Inbound,
        Outbound
    }

    public enum CallResultType
    {
        Any = 1,
        Answered,
        Abandoned,
        WentToVoicemail
    }

    public enum FieldType
    {
        CallerIdNumber = 1,
        CallerIdName,
        NumberDialed,
        UserName,
        CallLength,
        CallCostPerMinute,
        CallCostTotal,
        CallSegmentCount,
        ChannelCount,
        Direction
    }

    public enum IncludeSegmentType
    {
        Count = 1,
        Detail
    }

    public enum SegmentFieldType
    {
        QueueName = 1,
        CallFlowName,
        SegmentLength,
        SegmentType,
        UserName,
        ChannelState,
        Miscinfo
    }

    public enum TimespanType
    {
        Today = 1,
        Yesterday,
        Last24Hours,
        Last8Hours,
        ThisWeek,
        LastWeek,
        ThisMonth,
        LastMonth
    }

    public class CallStateFilterDto
    {
        public int StateId { get; set; }
        [Required]
        public CallDirectionType CallDirection { get; set; }
        public List<int> UserIds { get; set; }
        public List<int> QueueIds { get; set; }        
        public List<int> CallFlowIds { get; set; }
        public List<int> NumberIds { get; set; }
        public List<int> CallerIds { get; set; }
        public TimespanType TimeSpan { get; set; }
        public CallResultType CallResult { get; set; }
        public int MinLength { get; set; }
        public int MaxLength { get; set; }
        public List<FieldType> Fields { get; set; }
        public IncludeSegmentType IncludeSegment { get; set; }
        public List<SegmentFieldType> SegmentFields { get; set; }
        public int ClientId { get; set; }

        public static CallStateFilterDto ToDto(CallStateFilter _state) =>
            new CallStateFilterDto
            {
                StateId = _state.Id,
                CallDirection = (CallDirectionType)_state.CallDirection,
                UserIds = ConvertHelper.ConvertStringToIntList(_state.Users),
                QueueIds = ConvertHelper.ConvertStringToIntList(_state.Queues),                
                CallFlowIds = ConvertHelper.ConvertStringToIntList(_state.CallFlows),
                NumberIds = ConvertHelper.ConvertStringToIntList(_state.Numbers),
                CallerIds = ConvertHelper.ConvertStringToIntList(_state.CallerIds),
                TimeSpan = _state.TimeSpan == null ? TimespanType.Last24Hours : Enum.Parse<TimespanType>(_state.TimeSpan),
                CallResult = (CallResultType)_state.CallResult,
                MinLength = _state.MinLength,
                MaxLength = _state.MaxLength,
                Fields = ConvertHelper.ConvertStringToFieldList(_state.Fields),
                IncludeSegment = (IncludeSegmentType)Enum.Parse(typeof(IncludeSegmentType), _state.IncludeSegemnt),
                SegmentFields = ConvertHelper.ConvertStringToSegmentFieldList(_state.SegmentFields),
                ClientId = _state.ClientId
            };

        public static CallStateFilter FromDto(CallStateFilterDto _stateDto) =>
            new CallStateFilter
            {
                Id = _stateDto.StateId,
                CallDirection = ((int)_stateDto.CallDirection),
                Users = ConvertHelper.ConvertIntListToString(_stateDto.UserIds),
                Queues = ConvertHelper.ConvertIntListToString(_stateDto.QueueIds),                
                CallFlows = ConvertHelper.ConvertIntListToString(_stateDto.CallFlowIds),
                Numbers = ConvertHelper.ConvertIntListToString(_stateDto.NumberIds),
                CallerIds = ConvertHelper.ConvertIntListToString(_stateDto.CallerIds),
                TimeSpan = Enum.GetName<TimespanType>(_stateDto.TimeSpan),
                CallResult = ((int)_stateDto.CallResult),
                MinLength = _stateDto.MinLength,
                MaxLength = _stateDto.MaxLength,
                Fields = ConvertHelper.ConvertFieldListToString(_stateDto.Fields),
                IncludeSegemnt = _stateDto.IncludeSegment.ToString(),
                SegmentFields = ConvertHelper.ConvertSegmentFieldListToString(_stateDto.SegmentFields),
                ClientId = _stateDto.ClientId
            };

        public static void Merge(CallStateFilterDto stateDto, ref CallStateFilter state)
        {
            state.Id = stateDto.StateId;
            state.CallDirection = ((int)stateDto.CallDirection);
            state.Users = ConvertHelper.ConvertIntListToString(stateDto.UserIds);
            state.Queues = ConvertHelper.ConvertIntListToString(stateDto.QueueIds);
            state.CallFlows = ConvertHelper.ConvertIntListToString(stateDto.CallFlowIds);
            state.Numbers = ConvertHelper.ConvertIntListToString(stateDto.NumberIds);
            state.CallerIds = ConvertHelper.ConvertIntListToString(stateDto.CallerIds);
            state.TimeSpan = Enum.GetName<TimespanType>(stateDto.TimeSpan);
            state.CallResult = ((int)stateDto.CallResult);
            state.MinLength = stateDto.MinLength;
            state.MaxLength = stateDto.MaxLength;
            state.Fields = ConvertHelper.ConvertFieldListToString(stateDto.Fields);
            state.IncludeSegemnt = stateDto.IncludeSegment.ToString();
            state.SegmentFields = ConvertHelper.ConvertSegmentFieldListToString(stateDto.SegmentFields);
            state.ClientId = stateDto.ClientId;
        }
    }
}
