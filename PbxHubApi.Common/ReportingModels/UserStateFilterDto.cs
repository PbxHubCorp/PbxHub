using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using PbxHubApi.Common.DtoHelpers;
using PbxHubApi.Database.PbxModels;

namespace PbxHubApi.Common.ReportingModels
{
    public class FilterMode
    {
        public bool UserSelect { get; set; }
        public bool QueueSelect { get; set; }
    }

    public class StateFilter
    {
        public bool DNDTime { get; set; }
        public bool TalkTime { get; set; }
        public bool IdleTime { get; set; }
        public bool WrapTime { get; set; }
    }

    public class CallCountFilter
    {
        public bool Missed { get; set; }
        public bool Answered { get; set; }
        public bool Dialed { get; set; }
    }

    public class CallCountState
    {
        public bool Queue { get; set; }
        public bool Direct { get; set; }
        public bool InternalState { get; set; }
        public bool Dialer { get; set; }
        public bool OverallTotal { get; set; }
        public bool IncludedTotal { get; set; }
    }

    public class UserStateFilterDto
    {
        public int StateId { get; set; }
        public FilterMode FilterMode { get; set; }
        public StateFilter States { get; set; }
        public CallCountFilter CallCounts { get; set; } 
        public CallCountState MissedCallCount { get; set; }
        public CallCountState AnsweredCallCount { get; set; }
        public List<int> UserIds { get; set; }
        public List<int> QueueIds { get; set; }
        public List<int> NumberIds { get; set; }
        public List<int> CallerIds { get; set; }
        public int ClientId { get; set; }
        public TimespanType TimeSpan { get; set; }

        public static UserStateFilterDto ToDto(UserStateFilter _state) =>
            new UserStateFilterDto
            {
                StateId = _state.Id,
                FilterMode = ConvertHelper.ConvertStringToFilterMode(_state.FilterMode),
                States = ConvertHelper.ConvertStringToStateFilter(_state.States),
                CallCounts = ConvertHelper.ConvertStringToCallCountFilter(_state.CallCounts),
                MissedCallCount = ConvertHelper.ConvertStringToCallCountState(_state.MissedCallCounts),
                AnsweredCallCount = ConvertHelper.ConvertStringToCallCountState(_state.AnsweredCallCounts),
                UserIds = ConvertHelper.ConvertStringToIntList(_state.Users),
                QueueIds = ConvertHelper.ConvertStringToIntList(_state.Queues),
                NumberIds = ConvertHelper.ConvertStringToIntList(_state.NumberRoutes),
                CallerIds = ConvertHelper.ConvertStringToIntList(_state.InboundCallerId),
                ClientId = _state.ClientId,
                TimeSpan = _state.TimeSpan == null ? TimespanType.Last24Hours : Enum.Parse<TimespanType>(_state.TimeSpan)
            };

        public static UserStateFilter FromDto(UserStateFilterDto _stateDto) =>
            new UserStateFilter
            {
                Id = _stateDto.StateId,
                FilterMode = ConvertHelper.ConvertFilterModeToString(_stateDto.FilterMode),
                States = ConvertHelper.ConvertStateFilterToString(_stateDto.States),
                CallCounts = ConvertHelper.ConvertCallCountFilterToString(_stateDto.CallCounts),
                MissedCallCounts = ConvertHelper.ConvertCallCountStateToString(_stateDto.MissedCallCount),
                AnsweredCallCounts = ConvertHelper.ConvertCallCountStateToString(_stateDto.AnsweredCallCount),
                Users = ConvertHelper.ConvertIntListToString(_stateDto.UserIds),
                Queues = ConvertHelper.ConvertIntListToString(_stateDto.QueueIds),
                NumberRoutes = ConvertHelper.ConvertIntListToString(_stateDto.NumberIds),
                InboundCallerId = ConvertHelper.ConvertIntListToString(_stateDto.CallerIds),
                ClientId = _stateDto.ClientId,
                TimeSpan = Enum.GetName<TimespanType>(_stateDto.TimeSpan),
            };

        public static void Merge(UserStateFilterDto stateDto, ref UserStateFilter state)
        {
            state.Id = stateDto.StateId;
            state.FilterMode = ConvertHelper.ConvertFilterModeToString(stateDto.FilterMode);
            state.States = ConvertHelper.ConvertStateFilterToString(stateDto.States);
            state.CallCounts = ConvertHelper.ConvertCallCountFilterToString(stateDto.CallCounts);
            state.MissedCallCounts = ConvertHelper.ConvertCallCountStateToString(stateDto.MissedCallCount);
            state.AnsweredCallCounts = ConvertHelper.ConvertCallCountStateToString(stateDto.AnsweredCallCount);
            state.Users = ConvertHelper.ConvertIntListToString(stateDto.UserIds);
            state.Queues = ConvertHelper.ConvertIntListToString(stateDto.QueueIds);
            state.NumberRoutes = ConvertHelper.ConvertIntListToString(stateDto.NumberIds);
            state.InboundCallerId = ConvertHelper.ConvertIntListToString(stateDto.CallerIds);
            state.ClientId = stateDto.ClientId;
            state.TimeSpan = Enum.GetName<TimespanType>(stateDto.TimeSpan);
        }
    }
}
