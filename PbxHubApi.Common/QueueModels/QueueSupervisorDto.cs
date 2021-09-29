using PbxHubApi.Database.PbxModels;

namespace PbxHubApi.Common.QueueModels
{
    public class QueueSupervisorDto
    {
        public int QueueSupervisorId { get; set; }
        public int QueueId { get; set; }
        public int UserId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int Extension { get; set; }

        public static QueueSupervisorDto ToDto(PbxqueueSupervisor p) =>
            new QueueSupervisorDto
            {
                QueueSupervisorId = p.PbxqueueSupervisorId,
                QueueId = p.QueueId,
                UserId = p.UserId
            };

        public static QueueSupervisorDto Merge(PbxqueueSupervisor p, PhoneUser pu) =>
            new QueueSupervisorDto
            {
                QueueSupervisorId = p.PbxqueueSupervisorId,
                QueueId = p.QueueId,
                UserId = p.UserId,
                FirstName = pu.FirstName,
                LastName = pu.LastName,
                Extension = pu.Extension
            };

        public static void Update(QueueSupervisorDto p, ref PbxqueueSupervisor pqm)
        {
            pqm.PbxqueueSupervisorId = p.QueueSupervisorId;
            pqm.QueueId = p.QueueId;
            pqm.UserId = p.UserId;
        }

        public static PbxqueueSupervisor FromDto(QueueSupervisorDto p) =>
            new PbxqueueSupervisor
            {
                PbxqueueSupervisorId = p.QueueSupervisorId,
                QueueId = p.QueueId,
                UserId = p.UserId,
            };
    }
}
