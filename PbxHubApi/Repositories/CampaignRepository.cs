using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PbxHubApi.Common.CampaignsModels;
using PbxHubApi.Common.CampaignsModels.Enums;
using PbxHubApi.Database.Contexts.SqlServer;
using PbxHubApi.Database.PbxModels;

namespace PbxHubApi.Repositories
{
    public interface ICampaignRepository
    {
        /// <summary>
        /// Gets all campaigns for Client
        /// </summary>
        /// <param name="clientId"></param>
        /// <returns></returns>
        Task<List<Campaign>> GetAllAsync(int clientId);
        
        /// <summary>
        /// Gets campaign by Id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<Campaign> GetByIdAsync(int id);
        
        /// <summary>
        /// Gets dialplan based on campaign type and agent selection
        /// </summary>
        /// <param name="campaignType"></param>
        /// <param name="agentSelectionType"></param>
        /// <returns></returns>
        Task<int> GetDialPlanIdForTypeAsync(CampaignTypeType campaignType, AgentSelectionType agentSelectionType);
        
        /// <summary>
        /// Saves new campaign for client
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        Task<int> AddAsync(AddEditCampaignWithDialPlan model);
        
        /// <summary>
        /// Saves sound file for campaign
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        Task AddSoundFileVariableAsync(AddEditCampaign model);
        
        /// <summary>
        /// Updates campaign for client
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        Task UpdateAsync(AddEditCampaign model);
        
        /// <summary>
        /// Archives campaign for client
        /// </summary>
        /// <param name="clientId"></param>
        /// <param name="campaignId"></param>
        /// <returns></returns>
        Task DeleteAsync(int clientId, int campaignId);
    }

    public class CampaignRepository : ICampaignRepository
    {
        private readonly SCdynePBXContext _pbxDbContext;

        public CampaignRepository(SCdynePBXContext pbxDbContext)
        {
            _pbxDbContext = pbxDbContext;
        }

        public async Task<List<Campaign>> GetAllAsync(int clientId)
        {
            var dialPlanCampaigns = await _pbxDbContext
                .OutboundDialPlans
                .AsNoTracking()
                .Where(ob => ob.ClientId == clientId)
                .Select(entity => FromEntity(entity))
                .ToListAsync();

            return dialPlanCampaigns;
        }

        public async Task<Campaign> GetByIdAsync(int id)
        {
            var entity = await _pbxDbContext.OutboundDialPlans
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.OutboundDialPlanId == id);

            return FromEntity(entity);
        }

        public async Task<int> GetDialPlanIdForTypeAsync(CampaignTypeType campaignType,
            AgentSelectionType agentSelectionType)
        {
            var isPostback = agentSelectionType == AgentSelectionType.Postback;

            var dpId = await _pbxDbContext.CampaignTypeDialPlans
                .AsNoTracking()
                .Where(x => x.IsPostback == isPostback && x.CampaignTypeId == (int)campaignType)
                .Select(x => x.DialPlanId)
                .FirstOrDefaultAsync();

            if (!dpId.HasValue)
            {
                throw new ArgumentNullException(
                    $"Dial Plan Not Found for Campaign type: {campaignType.ToString()}, Agent SelectionType: {agentSelectionType.ToString()}");
            }

            return dpId.Value;
        }

        public async Task<int> AddAsync(AddEditCampaignWithDialPlan model)
        {
            //create entity
            var newCampaign = new OutboundDialPlan()
            {
                ClientId = model.ClientId,
                DialPlanId = model.DialPlanId,
                Name = model.Name,
                CallerId = model.CallerId,
                StartDialDate = model.StartDateTime
            };

            var entityEntry = await _pbxDbContext.OutboundDialPlans.AddAsync(newCampaign);
            await _pbxDbContext.SaveChangesAsync();

            return entityEntry.Entity.OutboundDialPlanId;
        }

        public async Task AddSoundFileVariableAsync(AddEditCampaign model)
        {
            var campaignVariable = new OutboundDialPlanVariable
            {
                Name = "AmdSoundId",
                Value = model.SoundFile.SoundId.ToString()
            };

            await _pbxDbContext.OutboundDialPlanVariables.AddAsync(campaignVariable);
        }

        public async Task UpdateAsync(AddEditCampaign model)
        {
            var entity = await _pbxDbContext.OutboundDialPlans
                .FindAsync(model.Id);

            _pbxDbContext.Entry(entity).CurrentValues.SetValues(model);

            await _pbxDbContext.SaveChangesAsync();
        }


        public async Task DeleteAsync(int clientId, int campaignId)
        {
            var entity = await _pbxDbContext.OutboundDialPlans.FindAsync(campaignId);
            
            if (entity.Archived) return;
            
            entity.Archived = true;
            entity.ArchivedDate = DateTime.UtcNow;
            
            _pbxDbContext.Entry(entity).CurrentValues.SetValues(entity);
            await _pbxDbContext.SaveChangesAsync();
        }

        private static Campaign FromEntity(OutboundDialPlan entity)
            => new()
            {
                Id = entity.OutboundDialPlanId,
                Name = entity.Name,
                ClientId = entity.ClientId,
                DialPlanId = entity.DialPlanId,
                CallerId = entity.CallerId,
                StartDialDate = entity.StartDialDate.ToLocalTime(),
                IsComplete = entity.Complete,
                Archived = entity.Archived
            };
    }
}