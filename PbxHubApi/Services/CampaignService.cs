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
        Task<Response<int>> SaveAsync(int clientId, AddEditCampaign model);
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
                EnsureValidClientId(clientId);

                var dialPlanCampaigns = await GetCampaignsFromContextAsync(clientId);
                return new Response<List<Campaign>>(dialPlanCampaigns);
            }
            catch (Exception e)
            {
                // TODO: add logging
                return Response<List<Campaign>>.Failed(e.Message);
            }
        }

        public async Task<Response<int>> SaveAsync(int clientId, AddEditCampaign model)
        {
            try
            {
                EnsureValidClientId(clientId);
                 //check if model exists
                 if (model.Id == 0)
                 {
                     var newCampaignId = await AddAsync(model);
                     return Response<int>.Success(newCampaignId);
                 }

                 //make sure model exists
                 var exists = await GetExistsAsync(model.Id);
                 if (!exists) return Response<int>.Failed("Campaign Not Found!");

                 var updatedId = await UpdateAsync(model);
                     
                 return Response<int>.Success(updatedId);

            }
            catch (Exception e)
            {
                // TODO: add logging
                return Response<int>.Failed("An error occured on the server. Unable to update campaign.");
            }
        }

        
        /// <summary>
        /// Checks to make sure ClientId is not default
        /// </summary>
        /// <param name="clientId"></param>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        private static void EnsureValidClientId(int clientId)
        {
            if (clientId == default)
            {
                throw new ArgumentOutOfRangeException(nameof(clientId), clientId, $"Client cannot be default");
            }
        }

        #region Persistence

        private async Task<List<Campaign>> GetCampaignsFromContextAsync(int clientId)
        {
            var dialPlanCampaigns = await _pbxDbContext
                .OutboundDialPlans
                .AsNoTracking()
                .Where(ob => ob.ClientId == clientId)
                .Select(db => new Campaign(db.OutboundDialPlanId, db.ClientId, db.RestrictionCheckUrl, db.DialPlanId, db.CallerId,
                    db.StartDialDate, db.Complete, false, false))
                .ToListAsync();

            return dialPlanCampaigns;
        }
        
        private async Task<bool> GetExistsAsync(int id)
        {
            var dbObj = await _pbxDbContext.OutboundDialPlans
                .FirstAsync(x => x.OutboundDialPlanId == id);

            return dbObj != null;
        }

        private Task<int> AddAsync(AddEditCampaign model)
        {
            throw new NotImplementedException();
        }

        private Task<int> UpdateAsync(AddEditCampaign model)
        {
            throw new NotImplementedException();
        }


        #endregion
    }
}