namespace PbxHub.Admin.App.Routes
{
    public static class CampaignsEndpoints
    {
        public const string CampaignApiUrlBase = @"/api/Campaigns";
        public static string GetAll(int clientId) => $"{CampaignApiUrlBase}/{clientId}";
        public static string Save(int clientId) => $"{CampaignApiUrlBase}/{clientId}";
    }
}