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
            var dialPlanCampaigns = await _pbxDbContext.OutboundDialPlans
                .AsNoTracking()
                .Where(ob => ob.ClientId == clientId)
                .GroupJoin(
                    _pbxDbContext.OutboundDialPlanVariables
                        .AsNoTracking()
                        .Where(x => x.Name == Campaign.AutomaticMachineDetectionVariableId),
                    c => c.OutboundDialPlanId,
                    dpVar => dpVar.OutboundDialPlanId,
                    (campaign, campaignVars) => new { campaign, campaignVars })
                .SelectMany(x => x.campaignVars.DefaultIfEmpty(),
                    (campaign, campaignVars) => new
                    {
                        Campaign = campaign.campaign,
                        SoundFileId = campaignVars.Value
                    })
                .GroupJoin(
                    _pbxDbContext.NumberPoolNames.AsNoTracking(),
                    x => x.Campaign.CallerIdnumberPoolId,
                    np => np.NumberPoolNameId,
                    (x, numberPoolNames) => new { x, numberPoolNames }
                )
                .SelectMany(x => x.numberPoolNames.DefaultIfEmpty(),
                    (x, numberPoolName) => new { x.x.Campaign, x.x.SoundFileId, NumberPoolName = numberPoolName })
                .ToListAsync();

            //TODO: get CampaignType
            // var campaignsWithType = from dpc in dialPlanCampaigns
            //     join ct in _pbxDbContext.CampaignTypeDialPlans
            //         on dpc.Campaign.DialPlanId equals ct.DialPlanId into grouping
            //     from g in grouping.DefaultIfEmpty()
            //     where g.IsPostback == (dpc.Campaign.AgentSelectionType == (int)AgentSelectionType.Postback)
            //     select new { dpc.Campaign, dpc.SoundFileId, dpc.NumberPoolName };


            if (dialPlanCampaigns == null) return new List<Campaign>();

            var withCallerIdPools = dialPlanCampaigns
                .GroupJoin(
                    _pbxDbContext.NumberPoolTypes.AsNoTracking(),
                    e => e.NumberPoolName?.DefaultNumberPoolTypeId ?? 0,
                    npt => npt.NumberPoolTypeId,
                    (e, npt) => new { e, npt })
                .SelectMany(x => x.npt.DefaultIfEmpty(),
                    (x, npt) => new
                    {
                        x.e.Campaign,
                        x.e.SoundFileId,
                        CallerIdPool = x.e.NumberPoolName == null
                            ? null
                            : new CallerIdPool
                            {
                                ClientId = x.e.NumberPoolName.ClientId,
                                PoolId = x.e.NumberPoolName.NumberPoolNameId,
                                PoolName = x.e.NumberPoolName.NumberPoolName1,
                                PoolType = new PoolType { Id = npt.NumberPoolTypeId, Name = npt.NumberPoolTypeName }
                            }
                    });

            var soundIdGuids = dialPlanCampaigns
                .Where(dpc => Guid.TryParse(dpc.SoundFileId, out _))
                .Select(dpc => Guid.Parse(dpc.SoundFileId))
                .ToList();

            var soundFileDtos = await _soundDbContext.SoundFiles
                .AsNoTracking()
                .Where(x => x.ClientId == clientId && soundIdGuids.Contains(x.SoundId))
                .Select(x => SoundFileDto.ToDto(x))
                .ToListAsync();

            var campaigns = withCallerIdPools
                .GroupJoin(
                    soundFileDtos,
                    dpc => dpc.SoundFileId,
                    s => s.SoundId.ToString(),
                    (dpc, soundFiles) => new { dpc, soundFiles })
                .SelectMany(x => x.soundFiles.DefaultIfEmpty(),
                    (dpc, sf) => FromEntity(dpc.dpc.Campaign, sf, dpc.dpc.CallerIdPool))
                .ToList();

            return campaigns;
        }

        public async Task<Campaign> GetByIdAsync(int id)
        {
            var entity = await _pbxDbContext.OutboundDialPlans
                .AsNoTracking()
                .FirstOrDefaultAsync(ob => ob.OutboundDialPlanId == id);

            if (entity == null) return null;

            var amdSoundVariable = await _pbxDbContext.OutboundDialPlanVariables
                .AsNoTracking()
                .FirstOrDefaultAsync(x =>
                    x.OutboundDialPlanId == entity.OutboundDialPlanId &&
                    x.Name == Campaign.AutomaticMachineDetectionVariableId);


            var callerIdPool = await _pbxDbContext.NumberPoolNames
                .AsNoTracking()
                .Join(
                    _pbxDbContext.NumberPoolTypes.AsNoTracking(),
                    numberPoolName => numberPoolName.DefaultNumberPoolTypeId,
                    npt => npt.NumberPoolTypeId,
                    (numberPoolName, npt) => new CallerIdPool()
                    {
                        ClientId = numberPoolName.ClientId, PoolId = numberPoolName.NumberPoolNameId,
                        PoolName = numberPoolName.NumberPoolName1,
                        PoolType = new PoolType() { Id = npt.NumberPoolTypeId, Name = npt.NumberPoolTypeName }
                    }
                ).FirstOrDefaultAsync(x => x.PoolId == entity.CallerIdnumberPoolId);

            if (amdSoundVariable != null && Guid.TryParse(amdSoundVariable.Value, out var soundIdGuid))
            {
                var soundFileDto = await _soundDbContext.SoundFiles
                    .AsNoTracking()
                    .Where(x => x.SoundId == soundIdGuid)
                    .Select(x => SoundFileDto.ToDto(x))
                    .FirstOrDefaultAsync();

                return FromEntity(entity, soundFileDto, callerIdPool);
            }

            return FromEntity(entity, null, callerIdPool);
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

            if (!dpId.HasValue) // TODO: Is this check needed? Or is null acceptable for certain criteria
            {
                throw new ArgumentNullException(
                    $"Dial Plan Not Found for Campaign type: {campaignType.ToString()}, Agent SelectionType: {agentSelectionType.ToString()}");
            }

            return dpId.Value;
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
                StartDialDate = model.StartDateTime
            };

            var entityEntry = await _pbxDbContext.OutboundDialPlans.AddAsync(newCampaign);
            await _pbxDbContext.SaveChangesAsync();

            return entityEntry.Entity.OutboundDialPlanId;
        }

        public async Task AddSoundFileToCampaignAsync(AddEditCampaign model, int campaignId)
        {
            var campaignVariable = new OutboundDialPlanVariable
            {
                OutboundDialPlanId = campaignId,
                Name = Campaign.AutomaticMachineDetectionVariableId,
                Value = model.SoundFile.SoundId.ToString()
            };

            await _pbxDbContext.OutboundDialPlanVariables.AddAsync(campaignVariable);
        }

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
                .Where(x => x.OutboundDialPlanId == model.Id && x.Name == Campaign.AutomaticMachineDetectionVariableId)
                .FirstOrDefaultAsync();

            var amdVariableExists = entity != null;

            if (!amdVariableExists)
            {
                if (model.HasAmdSoundFile())
                {
                    await AddSoundFileToCampaignAsync(model, model.Id);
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

        private static Campaign FromEntity(OutboundDialPlan entity, SoundFileDto soundFileDto,
            CallerIdPool callerIdPool)
            => new()
            {
                Id = entity.OutboundDialPlanId,
                Name = entity.Name,
                AgentSelectionType = entity.AgentSelectionType.HasValue
                    ? (AgentSelectionType)entity.AgentSelectionType
                    : AgentSelectionType.None,
                ClientId = entity.ClientId,
                DialPlanId = entity.DialPlanId,
                CallerId = entity.CallerId,
                CallerIdPool = callerIdPool,
                StartDialDate = entity.StartDialDate,
                IsComplete = entity.Complete,
                Archived = entity.Archived,
                SoundFile = soundFileDto
            };
    }
}