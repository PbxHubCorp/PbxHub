using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PbxHubApi.Common.DialPlanCampaignsModels;
using PbxHubApi.Database.Contexts.SqlServer;
using PbxHubApi.Wrappers;

namespace PbxHubApi.Services
{
    public interface IDialPlanCampaignsService
    {
        Task<Response<List<DialPlanCampaign>>> GetDialPlanCampaigns(int clientId);
    }

    public class DialPlanCampaignsService : IDialPlanCampaignsService
    {
        private readonly SCdynePBXContext _pbxDbContext;

        public DialPlanCampaignsService(SCdynePBXContext pbxDbContext)
        {
            _pbxDbContext = pbxDbContext;
        }

        public async Task<Response<List<DialPlanCampaign>>> GetDialPlanCampaigns(int clientId)
        {
            try
            {
                if (clientId == default)
                {
                    throw new ArgumentOutOfRangeException(nameof(clientId), clientId, $"Client cannot be default");
                }

                var dialPlanCampaigns = await GetDialPlanCampaignsFromContext(clientId);
                return new Response<List<DialPlanCampaign>>(dialPlanCampaigns);
            }
            catch (Exception e)
            {
                // TODO: add logging
                return Response<List<DialPlanCampaign>>.Failed(e.Message);
            }
        }

        #region DataAccess

        private async Task<List<DialPlanCampaign>> GetDialPlanCampaignsFromContext(int clientId)
        {
            var dialPlanCampaigns = await _pbxDbContext
                .OutboundDialPlans
                .AsNoTracking()
                .Where(ob => ob.ClientId == clientId)
                .Select(db => new DialPlanCampaign(db.ClientId, db.RestrictionCheckUrl, db.DialPlanId, db.CallerId,
                    db.StartDialDate, db.Complete, false, false))
                .ToListAsync();

            return dialPlanCampaigns;
        }

        #endregion
    }
}