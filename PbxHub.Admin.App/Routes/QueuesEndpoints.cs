using PbxHub.Common.Shared;

namespace PbxHub.Admin.App.Routes
{
    public static class QueuesEndpoints
    {
        private const string QueuesApirUrlBase = @"/api/Queues";

        private const string QueuesMembersApiUrlBase = @"/api/Queues/Members";

        private const string QueuesSupervisorsApiUrlBase = @"/api/Queues/Supervisors";

        private const string QueueMembersApiUrlBase = @"/api/QueueMembers";

        public static string CreateQueue(int clientId) =>
            $"{QueuesApirUrlBase}/{clientId}";

        public static string GetQueue(int queueId) =>
            $"{QueuesApirUrlBase}/{queueId}";

        public static string UpdateQueue(int queueId) =>
            $"{QueuesApirUrlBase}/{queueId}";

        public static string DeleteQueue(int queueId) =>
            $"{QueuesApirUrlBase}/{queueId}";

        public static string GetQueueTypes() =>
            $"{QueuesApirUrlBase}/QueueTypes";

        public static string GetMembers(int queueId, ListParameters param) =>
            $"{QueuesMembersApiUrlBase}/{queueId}" +
            $"?PageNumber={param.PageNumber}&PageSize={param.PageSize}&SearchText={param.SearchTerm}";

        public static string GetEligibleMembers(int queueId, ListParameters param) =>
            $"{QueuesApirUrlBase}/EligibleMembers/{queueId}" +
            $"?PageNumber={param.PageNumber}&PageSize={param.PageSize}&SearchText={param.SearchTerm}";

        public static string AddMember(int queueId) =>
            $"{QueuesMembersApiUrlBase}/{queueId}";

        public static string DeleteMember(int memberId) =>
            $"{QueuesMembersApiUrlBase}/{memberId}";

        public static string DeleteMember(int queueId, int userId) =>
            $"{QueuesMembersApiUrlBase}/{queueId}/{userId}";

        public static string GetSupervisors(int queueId, ListParameters param) =>
            $"{QueuesSupervisorsApiUrlBase}/{queueId}" +
            $"?PageNumber={param.PageNumber}&PageSize={param.PageSize}&SearchText={param.SearchTerm}";

        public static string GetEligibleSupervisors(int queueId, ListParameters param) =>
            $"{QueuesApirUrlBase}/EligibleSupervisors/{queueId}" +
            $"?PageNumber={param.PageNumber}&PageSize={param.PageSize}&SearchText={param.SearchTerm}";

        public static string AddSupervisor(int queueId) =>
            $"{QueuesSupervisorsApiUrlBase}/{queueId}";

        public static string DeleteSupervisor(int supervisorId) =>
            $"{QueuesSupervisorsApiUrlBase}/{supervisorId}";

        public static string CreateQueueMember() =>
            $"{QueueMembersApiUrlBase}";

        public static string GetQueueMember(int memberId) =>
            $"{QueueMembersApiUrlBase}/{memberId}";
    }
}
