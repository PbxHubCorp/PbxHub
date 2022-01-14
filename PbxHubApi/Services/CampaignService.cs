using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PbxHubApi.Common.CampaignsModels;
using PbxHubApi.Common.CampaignsModels.Enums;
using PbxHubApi.Database.Contexts.SqlServer;
using PbxHubApi.Database.PbxModels;
using PbxHubApi.Wrappers;

namespace PbxHubApi.Services
{
    public interface ICampaignsService
    {
        /// <summary>
        /// Gets all campaigns for given Client
        /// </summary>
        /// <param name="clientId"></param>
        /// <returns></returns>
        Task<Response<List<Campaign>>> GetCampaignsForClientAsync(int clientId);
        
        /// <summary>
        /// Adds or Updates New Campaign for Client
        /// </summary>
        /// <param name="clientId"></param>
        /// <param name="model"></param>
        /// <returns></returns>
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
                ValidateClientId(clientId);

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
                ValidateClientId(clientId);

                //check if it is a new campaign
                if (model.Id == 0)
                {
                    var assignedDialPlanId = await GetDialPlanIdForType(model.CampaignType, model.AgentSelectionType);

                    if (model.CampaignType == CampaignTypeType.MachineDetectionLeaveAutomatedMessage &&
                        model.AgentSelectionType == AgentSelectionType.Queue && model.SoundFile != null)
                    {
                        await AddSoundFileVariableAsync(model);
                    }

                    var addModelWithDialPlan = AddEditCampaignWithDialPlan.Create(assignedDialPlanId, addEditCampaign: model);
                    var newCampaignId = await AddToContextAsync(addModelWithDialPlan);
                    
                    return Response<int>.Success(newCampaignId);
                }

                //Update - make sure model exists
                var dto = await GetCampaignByIdAsync(model.Id);
                if (dto == null) return Response<int>.Failed("Campaign Not Found!");

                await UpdateContextAsync(model);

                return Response<int>.Success(model.Id);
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
        private static void ValidateClientId(int clientId)
        {
            if (clientId == default)
            {
                throw new ArgumentOutOfRangeException(nameof(clientId), clientId, $"Client cannot be default");
            }
        }

        #region Persistence

        private static Campaign FromEntity(OutboundDialPlan entity)
            => new(entity.OutboundDialPlanId, entity.ClientId, entity.RestrictionCheckUrl, entity.DialPlanId,
                entity.CallerId, entity.StartDialDate, entity.Complete, false, false);

        private async Task<List<Campaign>> GetCampaignsFromContextAsync(int clientId)
        {
            var dialPlanCampaigns = await _pbxDbContext
                .OutboundDialPlans
                .AsNoTracking()
                .Where(ob => ob.ClientId == clientId)
                .Select(entity => FromEntity(entity))
                .ToListAsync();

            return dialPlanCampaigns;
        }

        private async Task<int> AddToContextAsync(AddEditCampaignWithDialPlan model)
        {
            //create entity
            var newCampaign = new OutboundDialPlan()
            {
                ClientId = model.ClientId,
                DialPlanId = model.DialPlanId,
                CallerId = model.CallerId,
                // RemoteIp = 
                StartDialDate = model.StartDateTime, // todo: check if this needs to be converted to UTC
            };

            var entityEntry = await _pbxDbContext.OutboundDialPlans.AddAsync(newCampaign);
            await _pbxDbContext.SaveChangesAsync();

            return entityEntry.Entity.OutboundDialPlanId;
        }

        private Task<int> UpdateContextAsync(AddEditCampaign model)
        {
            throw new NotImplementedException();
        }

        private async Task<Campaign> GetCampaignByIdAsync(int id)
        {
            var entity = await _pbxDbContext.OutboundDialPlans
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.OutboundDialPlanId == id);

            return FromEntity(entity);
        }

        private async Task AddSoundFileVariableAsync(AddEditCampaign model)
        {
            var campaignVariable = new OutboundDialPlanVariable
            {
                Name = "AmdSoundId",
                Value = model.SoundFile.SoundId.ToString()
            };

            await _pbxDbContext.OutboundDialPlanVariables.AddAsync(campaignVariable);
        }

        private async Task<int> GetDialPlanIdForType(CampaignTypeType campaignType,
            AgentSelectionType agentSelectionType)
        {
            var isPostback = agentSelectionType == AgentSelectionType.Postback;
            int? dpId;
            
            dpId = await _pbxDbContext.CampaignTypeDialPlans
                .AsNoTracking()
                .Where(x => x.IsPostback == isPostback && x.CampaignTypeId == (int)campaignType)
                .Select(x => x.DialPlanId)
                .FirstOrDefaultAsync();

            if (!dpId.HasValue)
            {
                throw new DialPlanNotFoundException(
                    $"Dial Plan Not Found for Campaign type: {campaignType.ToString()}, Agent SelectionType: {agentSelectionType.ToString()}");
            }

            return dpId.Value;
        }

        #endregion
    }


    public class DialPlanNotFoundException : Exception
    {
        public DialPlanNotFoundException()
        {
        }

        public DialPlanNotFoundException(string error)
            : base(error)
        {
        }
    }
}