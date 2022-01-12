using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PbxHubApi.Common.CampaignsModels;
using PbxHubApi.Database.Contexts.SqlServer;
using PbxHubApi.Wrappers;

namespace PbxHubApi.Services
{
    public interface ICampaignsService
    {
        Task<Response<List<Campaign>>> GetCampaignsForClientAsync(int clientId);
    }

    public class CampaignsService : ICampaignsService
    {
        private readonly SCdynePBXContext _pbxDbContext;

        public CampaignsService(SCdynePBXContext pbxDbContext)
        {
            _pbxDbContext = pbxDbContext;
        }

        public async Task<Response<List<Campaign>>> GetCampaignsForClientAsync(int clientId)
        {
            try
            {
                if (clientId == default)
                {
                    throw new ArgumentOutOfRangeException(nameof(clientId), clientId, $"Client cannot be default");
                }

                var dialPlanCampaigns = await GetCampaignsFromContextAsync(clientId);
                return new Response<List<Campaign>>(dialPlanCampaigns);
            }
            catch (Exception e)
            {
                // TODO: add logging
                return Response<List<Campaign>>.Failed(e.Message);
            }
        }

        #region DataAccess

        private async Task<List<Campaign>> GetCampaignsFromContextAsync(int clientId)
        {
            var dialPlanCampaigns = await _pbxDbContext
                .OutboundDialPlans
                .AsNoTracking()
                .Where(ob => ob.ClientId == clientId)
                .Select(db => new Campaign(db.ClientId, db.RestrictionCheckUrl, db.DialPlanId, db.CallerId,
                    db.StartDialDate, db.Complete, false, false))
                .ToListAsync();

            return dialPlanCampaigns;
        }

        #endregion
    }
}