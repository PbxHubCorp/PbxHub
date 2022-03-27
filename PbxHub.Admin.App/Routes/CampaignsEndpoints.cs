using PbxHub.Common.Campaigns;

namespace PbxHub.Admin.App.Routes
{
    public static class CampaignsEndpoints
    {
        public const string CampaignApiUrlBase = @"/api/Campaigns";

        public static string GetAll(int clientId, CampaignListParameters param) =>
            $"{CampaignApiUrlBase}/{clientId}" +
            $"?PageNumber={param.PageNumber}&PageSize={param.PageSize}&SearchText={param.SearchTerm}" +
            $"&ShowCompleted={param.ShowCompleted}" +
            $"&ShowArchived={param.ShowArchived}";

        public static string Save(int clientId) =>
            $"{CampaignApiUrlBase}/{clientId}";
        public static string Delete(int clientId, int campaignId) =>
            $"{CampaignApiUrlBase}/{clientId}/{campaignId}";

        public static string GetById(int clientId, int campaignId) =>
            $"{CampaignApiUrlBase}/{clientId}/{campaignId}";

    }
}