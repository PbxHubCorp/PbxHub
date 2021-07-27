using PbxHubApi.Common.Databases.Microsoft.Pbx.Models;

namespace PbxHubApi.Common.QueueModels
{
    public class QueueSupervisor
    {
        public int QueueSupervisorId { get; set; }
        public int QueueId { get; set; }
        public int UserId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int Extension { get; set; }


        public static QueueSupervisor ToDto(PbxqueueSupervisor p) =>
       new QueueSupervisor
       {
           QueueSupervisorId = p.PbxqueueSupervisorId,
           QueueId = p.QueueId,
           UserId = p.UserId
       };


        public static QueueSupervisor Join(PbxqueueSupervisor p, PhoneUser pu) =>
         new QueueSupervisor
         {
             QueueSupervisorId = p.PbxqueueSupervisorId,
             QueueId = p.QueueId,
             UserId = p.UserId,
             FirstName = pu.FirstName,
             LastName = pu.LastName,
             Extension = pu.Extension
         };

        public static void Update(QueueSupervisor p, ref PbxqueueSupervisor pqm)
        {
            pqm.PbxqueueSupervisorId = p.QueueSupervisorId;
            pqm.QueueId = p.QueueId;
            pqm.UserId = p.UserId;

        }


        public static PbxqueueSupervisor FromDto(QueueSupervisor p) =>
            new PbxqueueSupervisor
            {
                PbxqueueSupervisorId = p.QueueSupervisorId,
                QueueId = p.QueueId,
                UserId = p.UserId,

            };

    }
}
