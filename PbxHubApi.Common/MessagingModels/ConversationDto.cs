using PbxHubApi.Common.UserModels;
using System;
using System.Collections.Generic;
using PbxHubApi.Database.PbxModels;

namespace PbxHubApi.Common.MessagingModels
{
    public class ConversationDto
    {
        public long Id { get; set; }
        public Guid OwnerUserKey { get; set; }
        public DirectoryUser ToUser { get; set; }
        public string ToPhoneNumber { get; set; }
        public bool Active { get; set; }
    }
}
