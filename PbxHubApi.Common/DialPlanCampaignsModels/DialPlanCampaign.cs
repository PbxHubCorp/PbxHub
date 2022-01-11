using System;

namespace PbxHubApi.Common.DialPlanCampaignsModels
{
    public record DialPlanCampaign(int ClientId, string CampaignName, int DialPlanId, long CallerId,
        DateTime StartDialDate, bool IsComplete,
        bool IsArchived = false, bool HasRun = false);
}