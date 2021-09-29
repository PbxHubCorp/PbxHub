using System.ComponentModel.DataAnnotations;
using PbxHubApi.Database.PbxModels;

namespace PbxHubApi.Common.QueueModels
{
    public class QueueMemberDto
    {
        public int QueueMemberId { get; set; }
        public int QueueId { get; set; }
        public int UserId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int Extension { get; set; }
        public int CallCount { get; set; }
        [Range(1, 100, ErrorMessage = "Value for {0} must be between {1} and {2}.")]
        public byte Priority { get; set; }
        public int? MaxCallsPerDay { get; set; }

        public static QueueMemberDto ToDto(PbxqueueMember p) =>
            new QueueMemberDto
            {
                QueueMemberId = p.PbxqueueMemberId,
                QueueId = p.QueueId,
                UserId = p.UserId,
                Priority = p.Priority,
                MaxCallsPerDay = p.MaxCallsPerDay
            };

        public static QueueMemberDto Join(PbxqueueMember p, PhoneUser pu) =>
            new QueueMemberDto
            {
                QueueMemberId = p.PbxqueueMemberId,
                QueueId = p.QueueId,
                UserId = p.UserId,
                FirstName = pu.FirstName,
                LastName = pu.LastName,
                Extension = pu.Extension,
                Priority = p.Priority,
                MaxCallsPerDay = p.MaxCallsPerDay
            };

        public static void Update(QueueMemberDto p, ref PbxqueueMember pqm)
        {
            pqm.PbxqueueMemberId = p.QueueMemberId;
            pqm.QueueId = p.QueueId;
            pqm.UserId = p.UserId;
            pqm.Priority = p.Priority;
            pqm.MaxCallsPerDay = p.MaxCallsPerDay;
        }


        public static PbxqueueMember FromDto(QueueMemberDto p) =>
            new PbxqueueMember
            {
                PbxqueueMemberId = p.QueueMemberId,
                QueueId = p.QueueId,
                UserId = p.UserId,
                Priority = p.Priority,
                MaxCallsPerDay = p.MaxCallsPerDay
            };
    }
}
