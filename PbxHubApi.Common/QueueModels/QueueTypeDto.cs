using System.ComponentModel.DataAnnotations;
using PbxHubApi.Database.PbxModels;

namespace PbxHubApi.Common.QueueModels
{
    public class QueueTypeDto
    {
        public byte QueueTypeId { get; set; }
        [Required]
        [StringLength(50)]
        public string QueueTypeName { get; set; }

        public static QueueTypeDto ToDto(QueueType q) =>
            new QueueTypeDto
            {
                QueueTypeId = q.QueueTypeId,
                QueueTypeName = q.QueueTypeName
            };

        public static QueueType FromDto(QueueTypeDto q) =>
            new QueueType
            {
                QueueTypeId = q.QueueTypeId,
                QueueTypeName = q.QueueTypeName
            };
    }
}
