using PbxHubApi.Common.Databases.Microsoft.Pbx.Models;
using System;
using System.Collections.Generic;

namespace PbxHubApi.Common.Dto
{
    public class QueueDto
    {
        public Guid QueueKey { get; set; }
        public string QueueName { get; set; }
        public string AppendCallerIdnameWith { get; set; }
        public bool AllowFollowMe { get; set; }
        public short MaxQueueWait { get; set; }
        public QueueType QueueType { get; set; }
        public byte? OverrideRingTime { get; set; }
        public bool? AllowCallWaiting { get; set; }
        public byte NoAnswerAdvanceTimer { get; set; }
        public bool WrapEnabled { get; set; }
        public short WrapLength { get; set; }
        public virtual List<QueueMemberDto> Members { get; set; }
        public int QueueId { get; set; }

        public static QueueDto ToDto(Pbxqueue p) =>
          new QueueDto
          {
              QueueKey = p.QueueKey,
              QueueName = p.QueueName,
              AppendCallerIdnameWith = p.AppendCallerIdnameWith,
              AllowFollowMe = p.AllowFollowMe,
              MaxQueueWait = p.MaxQueueWait,
              OverrideRingTime = p.OverrideRingTime,
              AllowCallWaiting = p.AllowCallWaiting,
              NoAnswerAdvanceTimer = p.NoAnswerAdvanceTimer,
              WrapEnabled = p.WrapEnabled,
              WrapLength = p.WrapLength,
              QueueId = p.QueueId
              
          };

        public static void Merge(QueueDto p, ref Pbxqueue q)
        {
            q.QueueKey = p.QueueKey;
            q.QueueName = p.QueueName;
            q.AppendCallerIdnameWith = p.AppendCallerIdnameWith;
            q.AllowFollowMe = p.AllowFollowMe;
            q.MaxQueueWait = p.MaxQueueWait;
            q.OverrideRingTime = p.OverrideRingTime;
            q.AllowCallWaiting = p.AllowCallWaiting;
            q.NoAnswerAdvanceTimer = p.NoAnswerAdvanceTimer;
            q.WrapEnabled = p.WrapEnabled;
            q.WrapLength = p.WrapLength;
            q.QueueTypeId = p.QueueType.QueueTypeId;
        }

        public static Pbxqueue FromDto(QueueDto p) =>
            new Pbxqueue
            {
                QueueKey = p.QueueKey,
                QueueName = p.QueueName,
                AppendCallerIdnameWith = p.AppendCallerIdnameWith,
                AllowFollowMe = p.AllowFollowMe,
                MaxQueueWait = p.MaxQueueWait,
                OverrideRingTime = p.OverrideRingTime,
                AllowCallWaiting = p.AllowCallWaiting,
                NoAnswerAdvanceTimer = p.NoAnswerAdvanceTimer,
                WrapEnabled = p.WrapEnabled,
                WrapLength = p.WrapLength,
                QueueId = p.QueueId,
                QueueTypeId = p.QueueType.QueueTypeId 
            };

    }
}
