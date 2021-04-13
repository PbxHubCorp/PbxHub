using System;
using System.ComponentModel.DataAnnotations;


namespace PbxHub.Common
{
    public class Queue
    {
        [Required]
        public int queueId { get; set; }
        [Required]
        public string queueKey { get; set; }
        public string queueName { get; set; }
        public string appendCallerIdnameWith { get; set; }
        [Required]
        public bool allowFollowMe { get; set; }
        [Required]
        public int maxQueueWait { get; set; }
        [Required]
        public int queueTypeId { get; set; }
        public string queueTypeName { get; set; }
        public Nullable<int> overrideRingTime { get; set; }
        public bool allowCallWaiting { get; set; }
        [Required]
        public int noAnswerAdvanceTimer { get; set; }
        [Required]
        public bool wrapEnabled { get; set; }
        [Required]
        public int wrapLength { get; set; }
        public PbxqueueMember pbxqueueMembers { get; set; }
    }

    public class PbxqueueMember
    {

        [Required]
        public int pbxqueueMemberId { get; set; }
        [Required]
        public string entryDate { get; set; }
        [Required]
        public int queueId { get; set; }
        [Required]
        public int userId { get; set; }
        [Required]
        public int callCount { get; set; }
        [Required]
        public int priority { get; set; }
        public int maxCallsPerDay { get; set; }
        [Required]
        public Pbxqueue queue { get; set; }
        public User user { get; set; }
    }

    public class Pbxqueue
    {
        [Required]
        public int queueId { get; set; }
        [Required]
        public string queueKey { get; set; }
        [Required]
        public string clientKey { get; set; }
        [Required]
        [MaxLength(50, ErrorMessage = "The queueName field must be a maximum of 50 characters")]
        public string queueName { get; set; }
        [MaxLength(50, ErrorMessage = "The appendCallerIdnameWith field must be a maximum of 50 characters")]
        public string appendCallerIdnameWith { get; set; }
        [Required]
        public bool allowFollowMe { get; set; }
        [Required]
        public int maxQueueWait { get; set; }
        [Required]
        public int queueTypeId { get; set; }
        public int overrideRingTime { get; set; }
        [Required]
        public bool allowCallWaiting { get; set; }
        [Required]
        public int noAnswerAdvanceTimer { get; set; }
        [Required]
        public bool wrapEnabled { get; set; }
        [Required]
        public int wrapLength { get; set; }
        [Required]
        public int clientId { get; set; }
        public PbxqueueMember pbxqueueMembers { get; set; }        
    }

}
