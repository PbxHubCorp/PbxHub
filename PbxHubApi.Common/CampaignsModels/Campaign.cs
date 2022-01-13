using System;

namespace PbxHubApi.Common.CampaignsModels
{
    public record Campaign(int Id, int ClientId, string CampaignName, int DialPlanId, long CallerId,
        DateTime StartDialDate, bool IsComplete,
        bool IsArchived = false, bool HasRun = false);
}