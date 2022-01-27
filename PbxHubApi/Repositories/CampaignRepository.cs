using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PbxHubApi.Common.CampaignsModels;
using PbxHubApi.Common.CampaignsModels.Enums;
using PbxHubApi.Common.NumberRouteModels;
using PbxHubApi.Common.SoundModels;
using PbxHubApi.Database.Contexts.Postgresql;
using PbxHubApi.Database.Contexts.SqlServer;
using PbxHubApi.Database.PbxModels;
using PbxHubApi.Services;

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
        Task<int> AddAsync(AddEditCampaign model, int dialPlanId);

        /// <summary>
        /// Saves sound file for campaign
        /// </summary>
        /// <param name="model"></param>
        /// <param name="campaignId"></param>
        /// <returns></returns>
        Task AddSoundFileToCampaignAsync(AddEditCampaign model, int campaignId);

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

        /// <summary>
        /// Update Campaign's variable for AMDSoundID
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        Task UpsertSoundFileForCampaignAsync(AddEditCampaign model);
    }

    public class CampaignRepository : ICampaignRepository
    {
        private readonly SCdynePBXContext _pbxDbContext;
        private readonly PCdynePBXSoundContext _soundDbContext;
        private readonly ISoundFileService _soundFileService;

        public CampaignRepository(SCdynePBXContext pbxDbContext, PCdynePBXSoundContext soundDbContext,
            ISoundFileService soundFileService)
        {
            _pbxDbContext = pbxDbContext;
            _soundDbContext = soundDbContext;
            _soundFileService = soundFileService;
        }

        public async Task<List<Campaign>> GetAllAsync(int clientId)
        {
            var dialPlanCampaigns = (from c in _pbxDbContext.OutboundDialPlans
                    join np in _pbxDbContext.NumberPoolNames.AsNoTracking()
                        on c.CallerIdnumberPoolId ?? 0 equals np.NumberPoolNameId into numberPools
                    from numberPoolName in numberPools.DefaultIfEmpty()
                    join vars in _pbxDbContext.OutboundDialPlanVariables.AsNoTracking()
                        on c.OutboundDialPlanId equals vars.OutboundDialPlanId into campaignVars
                    from v in campaignVars.DefaultIfEmpty()
                    join type in _pbxDbContext.CampaignTypeDialPlans.AsNoTracking()
                        on new { c.DialPlanId, AgentSelectionType = (c.AgentSelectionType ?? 0) }
                        equals new
                        {
                            type.DialPlanId, 
                            AgentSelectionType = type.IsPostback ? (int)AgentSelectionType.Postback : (int)AgentSelectionType.Queue
                        } into campaignTypes
                    from campaignType in campaignTypes.DefaultIfEmpty()
                    join poolTypes in _pbxDbContext.NumberPoolTypes.AsNoTracking()
                        on (numberPoolName == null ? 0 : numberPoolName.DefaultNumberPoolTypeId) equals poolTypes
                            .NumberPoolTypeId into poolTypesTmp
                    from poolType in poolTypesTmp.DefaultIfEmpty()
                    where c.ClientId == clientId
                    select new
                    {
                        Campaign = c,
                        CampaignTypeId = campaignType == null ? (int) CampaignTypeType.None : campaignType.CampaignTypeId,
                        SoundFileId = v != null && v.Name == CampaignVariable.AmdSound ? v.Value : null,
                        PostbackUrl = v != null && v.Name == CampaignVariable.PostbackUrl ? v.Value : null,
                        // QueueId = v?.N
                        CallerIdPool = numberPoolName == null
                            ? null
                            : new CallerIdPool()
                            {
                                ClientId = c.ClientId,
                                PoolId = numberPoolName.NumberPoolNameId,
                                PoolName = numberPoolName.NumberPoolName1,
                                PoolType = new PoolType
                                    { Id = poolType.NumberPoolTypeId, Name = poolType.NumberPoolTypeName }
                            }
                    })
                .ToList();

            var soundIdGuids = dialPlanCampaigns
                .Where(dpc => Guid.TryParse(dpc.SoundFileId, out _))
                .Select(dpc => Guid.Parse(dpc.SoundFileId))
                .ToList();

            var soundFileDtos = await _soundDbContext.SoundFiles
                .AsNoTracking()
                .Where(x => x.ClientId == clientId && soundIdGuids.Contains(x.SoundId))
                .Select(x => SoundFileDto.ToDto(x))
                .ToListAsync();

            var campaigns = dialPlanCampaigns
                .GroupJoin(
                    soundFileDtos,
                    dpc => dpc.SoundFileId,
                    s => s.SoundId.ToString(),
                    (dpc, soundFiles) => new { dpc, soundFiles })
                .SelectMany(x => x.soundFiles.DefaultIfEmpty(),
                    (dpc, sf) => FromEntity(dpc.dpc.Campaign, dpc.dpc.CampaignTypeId, sf, dpc.dpc.CallerIdPool, dpc.dpc.PostbackUrl))
                .ToList();

            return campaigns;
        }

        public async Task<Campaign> GetByIdAsync(int id)
        {
            var obj = (from c in _pbxDbContext.OutboundDialPlans
                join np in _pbxDbContext.NumberPoolNames.AsNoTracking()
                    on c.CallerIdnumberPoolId ?? 0 equals np.NumberPoolNameId into numberPools
                from numberPoolName in numberPools.DefaultIfEmpty()
                join vars in _pbxDbContext.OutboundDialPlanVariables.AsNoTracking()
                    on c.OutboundDialPlanId equals vars.OutboundDialPlanId into campaignVars
                from v in campaignVars.DefaultIfEmpty()
                join type in _pbxDbContext.CampaignTypeDialPlans.AsNoTracking()
                    on new { c.DialPlanId, AgentSelectionType = (c.AgentSelectionType ?? 0) }
                    equals new
                    {
                        type.DialPlanId,
                        AgentSelectionType = type.IsPostback
                            ? (int)AgentSelectionType.Postback
                            : (int)AgentSelectionType.Queue
                    } into campaignTypes
                from campaignType in campaignTypes.DefaultIfEmpty()
                join poolTypes in _pbxDbContext.NumberPoolTypes.AsNoTracking()
                    on (numberPoolName == null ? 0 : numberPoolName.DefaultNumberPoolTypeId) equals poolTypes
                        .NumberPoolTypeId into poolTypesTmp
                from poolType in poolTypesTmp.DefaultIfEmpty()
                where c.OutboundDialPlanId == id
                select new
                {
                    Campaign = c,
                    CampaignTypeId = campaignType == null ? (int)CampaignTypeType.None : campaignType.CampaignTypeId,
                    SoundFileId = v != null && v.Name == CampaignVariable.AmdSound ? v.Value : null,
                    PostbackUrl = v != null && v.Name == CampaignVariable.PostbackUrl ? v.Value : null,
                    // QueueId = v?.N
                    CallerIdPool = numberPoolName == null
                        ? null
                        : new CallerIdPool()
                        {
                            ClientId = c.ClientId,
                            PoolId = numberPoolName.NumberPoolNameId,
                            PoolName = numberPoolName.NumberPoolName1,
                            PoolType = new PoolType
                                { Id = poolType.NumberPoolTypeId, Name = poolType.NumberPoolTypeName }
                        }
                }).First();

            if (obj.SoundFileId != null && Guid.TryParse(obj.SoundFileId, out var soundIdGuid))
            {
                var soundFileDto = await _soundDbContext.SoundFiles
                    .AsNoTracking()
                    .Where(x => x.SoundId == soundIdGuid)
                    .Select(x => SoundFileDto.ToDto(x))
                    .FirstOrDefaultAsync();

                return FromEntity(obj.Campaign, obj.CampaignTypeId, soundFileDto, obj.CallerIdPool, obj.PostbackUrl);
            }

            return FromEntity(obj.Campaign, obj.CampaignTypeId, null, obj.CallerIdPool, obj.PostbackUrl);
        }

        public async Task<int> GetDialPlanIdForTypeAsync(CampaignTypeType campaignType,
            AgentSelectionType agentSelectionType)
        {
            var isPostback = agentSelectionType is AgentSelectionType.Postback;

            var dpId = await _pbxDbContext.CampaignTypeDialPlans
                .AsNoTracking()
                .Where(x => x.IsPostback == isPostback && x.CampaignTypeId == (int)campaignType)
                .Select(x => x.DialPlanId)
                .FirstOrDefaultAsync();

            // if (!dpId.HasValue) // TODO: Is this check needed? Or is null acceptable for certain criteria
            // {
            //     throw new ArgumentNullException(
            //         $"Dial Plan Not Found for Campaign type: {campaignType.ToString()}, Agent SelectionType: {agentSelectionType.ToString()}");
            // }

            // return dpId.Value;
            return dpId;
        }

        public async Task<int> AddAsync(AddEditCampaign model, int dialPlanId)
        {
            //create entity
            var newCampaign = new OutboundDialPlan()
            {
                ClientId = model.ClientId,
                DialPlanId = dialPlanId,
                Name = model.Name,
                CallerId = model.CallerId,
                StartDialDate = model.StartDateTime,
                AgentSelectionType = (int)model.AgentSelectionType,
                CallerIdnumberPoolId = model.CallerIdPool.PoolId,
                CallerIdnumberPoolTypeId = (byte)model.CallerIdPool.PoolType.Id
            };

            var entityEntry = await _pbxDbContext.OutboundDialPlans.AddAsync(newCampaign);
            await _pbxDbContext.SaveChangesAsync();

            var newCampaignId = entityEntry.Entity.OutboundDialPlanId;

            //add variables
            await AddCampaignVariables(newCampaignId, model);

            return newCampaignId;
        }

        public async Task AddSoundFileToCampaignAsync(AddEditCampaign model, int campaignId)
            => await AddCampaignVariable(campaignId, CampaignVariable.AmdSound, model.SoundFile.SoundId.ToString());

        public async Task UpdateAsync(AddEditCampaign model)
        {
            var entity = await _pbxDbContext.OutboundDialPlans
                .FindAsync(model.Id);

            if (model.HasAmdSoundFile())
            {
                await UpsertSoundFileForCampaignAsync(model);
            }

            _pbxDbContext.Entry(entity).CurrentValues.SetValues(model);
            await _pbxDbContext.SaveChangesAsync();
        }

        public async Task UpsertSoundFileForCampaignAsync(AddEditCampaign model)
        {
            var entity = await _pbxDbContext.OutboundDialPlanVariables
                .Where(x => x.OutboundDialPlanId == model.Id && x.Name == CampaignVariable.AmdSound)
                .FirstOrDefaultAsync();

            var amdVariableExists = entity != null;

            if (!amdVariableExists)
            {
                if (model.HasAmdSoundFile())
                {
                    await AddCampaignVariable(model.Id, CampaignVariable.AmdSound, model.SoundFile.SoundId.ToString());
                }

                return;
            }

            //else update the sound file if it's different
            if (Guid.TryParse(entity.Value, out var soundFileGuid) && soundFileGuid != model.SoundFile.SoundId)
            {
                entity.Value = model.SoundFile.SoundId.ToString();
                _pbxDbContext.Entry(entity).State = EntityState.Modified;
                await _pbxDbContext.SaveChangesAsync();
            }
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

        private async Task AddCampaignVariables(int campaignId, AddEditCampaign model)
            // Dictionary<string, string> variables)
        {
            var campaignVariables = new List<OutboundDialPlanVariable>();

            OutboundDialPlanVariable CreateVariable(string key, string value) => new()
            {
                OutboundDialPlanId = campaignId,
                Name = key,
                Value = value
            };

            //add soundid
            if (model.HasAmdSoundFile())
            {
                campaignVariables.Add(CreateVariable(CampaignVariable.AmdSound, model.SoundFile.SoundId.ToString()));
            }

            //add postback
            if (model.AgentSelectionType == AgentSelectionType.Postback
                && !string.IsNullOrEmpty(model.PostbackUrl))
            {
                campaignVariables.Add(CreateVariable(CampaignVariable.PostbackUrl, model.PostbackUrl));
            }

            //add queue
            // if (model.AgentSelectionType == AgentSelectionType.Queue)
            // {
            //     campaignVariables.Add(Create(CampaignVariable.Queue, model.Queue));
            // }

            if (campaignVariables.Any())
            {
                await _pbxDbContext.OutboundDialPlanVariables.AddRangeAsync(campaignVariables);
                await _pbxDbContext.SaveChangesAsync();
            }
        }

        private async Task AddCampaignVariable(int campaignId, string variableName, string value)
        {
            var campaignVariable = new OutboundDialPlanVariable
            {
                OutboundDialPlanId = campaignId,
                Name = variableName,
                Value = value
            };

            await _pbxDbContext.OutboundDialPlanVariables.AddAsync(campaignVariable);
        }

        private static Campaign FromEntity(OutboundDialPlan entity, int campaignTypeId, SoundFileDto soundFileDto,
            CallerIdPool callerIdPool, string postbackUrl = null)
            => new()
            {
                Id = entity.OutboundDialPlanId,
                Name = entity.Name,
                CampaignType = (CampaignTypeType)campaignTypeId,
                AgentSelectionType = (AgentSelectionType)(entity.AgentSelectionType ?? 0),
                ClientId = entity.ClientId,
                DialPlanId = entity.DialPlanId,
                CallerId = entity.CallerId,
                CallerIdPool = callerIdPool,
                StartDialDate = entity.StartDialDate,
                IsComplete = entity.Complete,
                Archived = entity.Archived,
                SoundFile = soundFileDto,
                PostbackUrl = postbackUrl
            };
    }
}