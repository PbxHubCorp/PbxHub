using System;
using System.Collections.Generic;

namespace PbxHub.Common
{
    public class Queue
    {
        public int queueId { get; set; }
        public string queueKey { get; set; }
        public string queueName { get; set; }
        public string appendCallerIdnameWith { get; set; }
        public bool allowFollowMe { get; set; }
        public int maxQueueWait { get; set; }
        public QueueType queueType { get; set; }
        public Nullable<int> overrideRingTime { get; set; }
        public bool allowCallWaiting { get; set; }
        public int noAnswerAdvanceTimer { get; set; }
        public bool wrapEnabled { get; set; }
        public int wrapLength { get; set; }
        public QueueMember[] members { get; set; }
        public List<Did> didList { get; set; }

        public string queueTypeName
        {
            get
            {
                if (queueType != null)
                {
                    return queueType.queueTypeName;
                }
                return null;
            }
            set
            {
                if (queueType == null)
                {
                    queueType = new QueueType();
                }
                queueType.queueTypeName = value;
            }
        }

        public string DidListStr
        {
            get
            {
                if (didList == null || didList.Count == 0)
                {
                    return "N/A";
                }
                else
                {
                    string firstNumber = didList[0].phoneNumber.ToString();
                    return firstNumber + " (" + didList.Count.ToString() + ")";
                }
            }
        }
    }
}
