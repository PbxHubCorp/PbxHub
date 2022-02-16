using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PbxHubApi.Common.CampaignsModels;
using PbxHubApi.Common.CampaignsModels.Enums;
using PbxHubApi.Common.NumberRouteModels;
using PbxHubApi.Common.QueueModels;
using PbxHubApi.Common.SoundModels;
using PbxHubApi.Database.Contexts.Postgresql;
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
        /// <param name="parameters"></param>
        /// <returns></returns>
        Task<(List<Campaign> Items, int TotalRecords)> GetAllAsync(int clientId, CampaignListParameters parameters);

        Task<Campaign> GetByIdAsync(int clientId, int campaignId);

        /// <summary>
        /// Returns true or false of entity exists in the db
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<bool> DoesItemExist(int id);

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

        public CampaignRepository(SCdynePBXContext pbxDbContext, PCdynePBXSoundContext soundDbContext)
        {
            _pbxDbContext = pbxDbContext;
            _soundDbContext = soundDbContext;
        }

        public async Task<(List<Campaign> Items, int TotalRecords)> GetAllAsync(int clientId, CampaignListParameters parameters)
        {
            var dialPlanCampaigns = (from c in _pbxDbContext.OutboundDialPlans
                    join np in _pbxDbContext.NumberPoolNames.AsNoTracking()
                        on c.CallerIdnumberPoolId ?? 0 equals np.NumberPoolNameId into numberPools
                    from numberPoolName in numberPools.DefaultIfEmpty()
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
                    where c.ClientId == clientId
                        && (string.IsNullOrEmpty(parameters.SearchText)
                            || c.Name.ToLower().Contains(parameters.SearchText.ToLower()))
                        && (!parameters.ShowCompleted.HasValue || c.Complete == parameters.ShowCompleted)
                        && (!parameters.ShowArchived.HasValue || c.Archived == parameters.ShowArchived)
                    select new
                    {
                        Campaign = c,
                        CampaignTypeId =
                            campaignType == null ? (int)CampaignTypeType.None : campaignType.CampaignTypeId,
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
                    }
                )
                .ToList();

            #region GetVariables

            var campaignVariables = (from dc in dialPlanCampaigns
                    join variable in _pbxDbContext.OutboundDialPlanVariables.AsNoTracking()
                        on dc.Campaign.OutboundDialPlanId equals variable.OutboundDialPlanId
                    select new { campaignId = dc.Campaign.OutboundDialPlanId, variable }
                )
                .Where(item => item.variable.Name is
                    CampaignVariable.Queue or
                    CampaignVariable.AmdSound or
                    CampaignVariable.PostbackUrl)
                .ToList();

            var withVariables = campaignVariables
                .GroupBy(x => x.campaignId)
                .Select(group => new { CampaignId = group.Key, Variables = group.ToList() })
                .Select(obj => new
                {
                    obj.CampaignId,
                    PostbackUrl = obj.Variables.FirstOrDefault(x => x.variable.Name == CampaignVariable.PostbackUrl)
                        ?.variable.Value,
                    SoundIdString = obj.Variables.FirstOrDefault(x => x.variable.Name == CampaignVariable.AmdSound)
                        ?.variable.Value,
                    QueueKey = obj.Variables.FirstOrDefault(x => x.variable.Name == CampaignVariable.Queue)
                        ?.variable.Value,
                })
                .ToList();

            #endregion

            var queues = (from dc in dialPlanCampaigns
                join v in withVariables on dc.Campaign.OutboundDialPlanId equals v.CampaignId into variablesTmp
                from variable in variablesTmp.DefaultIfEmpty()
                join q in _pbxDbContext.Pbxqueues.AsNoTracking()
                    on new
                    {
                        QueueGuid = variable != null && variable.QueueKey != null &&
                                    Guid.TryParse(variable.QueueKey, out var key)
                            ? key
                            : Guid.Empty
                    } equals new { QueueGuid = q.QueueKey } into campaignQueues
                from qk in campaignQueues.DefaultIfEmpty()
                select new
                {
                    dc.Campaign,
                    dc.CampaignTypeId,
                    dc.CallerIdPool,
                    PostbackUrl = variable != null ? variable.PostbackUrl : null,
                    SoundIdString = variable != null ? variable.SoundIdString : null,
                    Queue = qk != null ? QueueDto.ToDto(qk) : null
                });

            // left joins cause cartesian product - eliminate the dupes!
            var withQueues = queues
                .Where(x => x.Campaign != null)
                .GroupBy(x => x.Campaign.OutboundDialPlanId)
                .Select(x => x.First())
                .ToList();

            var soundIdGuids = withQueues
                .Where(dpc => Guid.TryParse(dpc.SoundIdString, out _))
                .Select(dpc => Guid.Parse(dpc.SoundIdString))
                .ToList();

            var soundFileDtos = await _soundDbContext.SoundFiles
                .AsNoTracking()
                .Where(x => x.ClientId == clientId && soundIdGuids.Contains(x.SoundId))
                .Select(x => SoundFileDto.ToDto(x))
                .ToListAsync();

            var campaigns = (from dc in withQueues
                    join sf in soundFileDtos
                        on new
                        {
                            dc.Campaign.ClientId,
                            SoundId = dc.SoundIdString != null && Guid.TryParse(dc.SoundIdString, out var soundGuid)
                                ? soundGuid
                                : Guid.Empty,
                        }
                        equals new { ClientId = sf.ClientId ?? 0, sf.SoundId } into soundFilesTmp
                    from soundFile in soundFilesTmp.DefaultIfEmpty()
                    select FromEntity(dc.Campaign, dc.CampaignTypeId, soundFile, dc.CallerIdPool, dc.Queue,
                        dc.PostbackUrl)
                ).ToList();

            var totalRecords = campaigns.Count;
            
            if (parameters.PageSize > 0)
            {
                campaigns = campaigns
                    .Skip((parameters.PageNumber - 1) * parameters.PageSize)
                    .Take(parameters.PageSize)
                    .ToList();
            }

            return (campaigns, TotalRecords: totalRecords);
        }


        public async Task<Campaign> GetByIdAsync(int clientId, int campaignId)
        {
            var dialPlanCampaigns = (from c in _pbxDbContext.OutboundDialPlans
                    join np in _pbxDbContext.NumberPoolNames.AsNoTracking()
                        on c.CallerIdnumberPoolId ?? 0 equals np.NumberPoolNameId into numberPools
                    from numberPoolName in numberPools.DefaultIfEmpty()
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
                    where c.ClientId == clientId && c.OutboundDialPlanId == campaignId
                    select new
                    {
                        Campaign = c,
                        CampaignTypeId =
                            campaignType == null ? (int)CampaignTypeType.None : campaignType.CampaignTypeId,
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
                    }
                )
                .ToList();

            #region GetVariables

            var campaignVariables = (from dc in dialPlanCampaigns
                    join variable in _pbxDbContext.OutboundDialPlanVariables.AsNoTracking()
                        on dc.Campaign.OutboundDialPlanId equals variable.OutboundDialPlanId
                    select new { campaignId = dc.Campaign.OutboundDialPlanId, variable }
                )
                .Where(item => item.variable.Name is
                    CampaignVariable.Queue or
                    CampaignVariable.AmdSound or
                    CampaignVariable.PostbackUrl)
                .ToList();

            var withVariables = campaignVariables
                .GroupBy(x => x.campaignId)
                .Select(group => new { CampaignId = group.Key, Variables = group.ToList() })
                .Select(obj => new
                {
                    obj.CampaignId,
                    PostbackUrl = obj.Variables.FirstOrDefault(x => x.variable.Name == CampaignVariable.PostbackUrl)
                        ?.variable.Value,
                    SoundIdString = obj.Variables.FirstOrDefault(x => x.variable.Name == CampaignVariable.AmdSound)
                        ?.variable.Value,
                    QueueKey = obj.Variables.FirstOrDefault(x => x.variable.Name == CampaignVariable.Queue)
                        ?.variable.Value,
                })
                .ToList();

            #endregion

            var queues = (from dc in dialPlanCampaigns
                join v in withVariables on dc.Campaign.OutboundDialPlanId equals v.CampaignId into variablesTmp
                from variable in variablesTmp.DefaultIfEmpty()
                join q in _pbxDbContext.Pbxqueues.AsNoTracking()
                    on new
                    {
                        QueueGuid = variable != null && variable.QueueKey != null &&
                                    Guid.TryParse(variable.QueueKey, out var key)
                            ? key
                            : Guid.Empty
                    } equals new { QueueGuid = q.QueueKey } into campaignQueues
                from qk in campaignQueues.DefaultIfEmpty()
                select new
                {
                    dc.Campaign,
                    dc.CampaignTypeId,
                    dc.CallerIdPool,
                    PostbackUrl = variable != null ? variable.PostbackUrl : null,
                    SoundIdString = variable != null ? variable.SoundIdString : null,
                    Queue = qk != null ? QueueDto.ToDto(qk) : null
                });

            // left joins cause cartesian product - eliminate the dupes!
            var withQueues = queues
                .Where(x => x.Campaign != null)
                .GroupBy(x => x.Campaign.OutboundDialPlanId)
                .Select(x => x.First())
                .ToList();

            var soundIdGuids = withQueues
                .Where(dpc => Guid.TryParse(dpc.SoundIdString, out _))
                .Select(dpc => Guid.Parse(dpc.SoundIdString))
                .ToList();

            var soundFileDtos = await _soundDbContext.SoundFiles
                .AsNoTracking()
                .Where(x => x.ClientId == clientId && soundIdGuids.Contains(x.SoundId))
                .Select(x => SoundFileDto.ToDto(x))
                .ToListAsync();

            var campaigns = (from dc in withQueues
                    join sf in soundFileDtos
                        on new
                        {
                            dc.Campaign.ClientId,
                            SoundId = dc.SoundIdString != null && Guid.TryParse(dc.SoundIdString, out var soundGuid)
                                ? soundGuid
                                : Guid.Empty,
                        }
                        equals new { ClientId = sf.ClientId ?? 0, sf.SoundId } into soundFilesTmp
                    from soundFile in soundFilesTmp.DefaultIfEmpty()
                    select FromEntity(dc.Campaign, dc.CampaignTypeId, soundFile, dc.CallerIdPool, dc.Queue,
                        dc.PostbackUrl)
                ).ToList();
            
            return campaigns.First();
        }
        public async Task<bool> DoesItemExist(int id)
        {
            var entity = await _pbxDbContext.OutboundDialPlans
                .AsNoTracking()
                .Where(x => x.OutboundDialPlanId == id)
                .FirstOrDefaultAsync();

            return entity != null;
        }

        public async Task<int> GetDialPlanIdForTypeAsync(CampaignTypeType campaignType,
            AgentSelectionType agentSelectionType)
        {
            var isPostback = agentSelectionType is AgentSelectionType.Postback;

            var dpId = await _pbxDbContext.CampaignTypeDialPlans
                .AsNoTracking()
                .Where(x => x.IsPostback == isPostback && x.CampaignTypeId == (int)campaignType)
                .Select(x => x.DialPlanId)
                .FirstAsync();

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
                StartDialDate = model.StartDialDate,
                AgentSelectionType = (int)model.AgentSelectionType,
                CallerIdnumberPoolId = model.CallerIdPool?.PoolId,
                CallerIdnumberPoolTypeId = model.CallerIdPool != null ? (byte)model.CallerIdPool.PoolType.Id : null,
                RingTime = model.RingTime,
                WrapEnabled = model.WrapEnabled,
                WrapLength = model.WrapLength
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

            var dialPlanId = await GetDialPlanIdForTypeAsync(model.CampaignType, model.AgentSelectionType);

            entity.ClientId = model.ClientId;
            entity.Name = model.Name;
            entity.DialPlanId = dialPlanId;
            entity.CallerId = model.CallerId;
            entity.StartDialDate = model.StartDialDate;
            entity.AgentSelectionType = (int)model.AgentSelectionType;
            entity.CallerIdnumberPoolId = model.CallerIdPool?.PoolId;
            entity.CallerIdnumberPoolTypeId = model.CallerIdPool != null ? (byte)model.CallerIdPool.PoolType.Id : null;
            entity.RingTime = model.RingTime;
            entity.WrapEnabled = model.WrapEnabled;
            entity.WrapLength = model.WrapLength;
            
            _pbxDbContext.Entry(entity).State = EntityState.Modified;
            
            //need to update the variables (soundfile, postback, queue)
            await UpsertSoundFileForCampaignAsync(model);
            
            //need to upsert postback
            await UpsertPostbackUrl(model);

            //need to upsert queue
            await UpsertQueue(model);

            //persist the context changes!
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
            if (model.AgentSelectionType == AgentSelectionType.Queue && model.Queue != null)
            {
                campaignVariables.Add(CreateVariable(CampaignVariable.Queue, model.Queue.QueueKey.ToString()));
            }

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
            await _pbxDbContext.SaveChangesAsync();
        }

        private async Task UpsertPostbackUrl(AddEditCampaign model)
        {
            var postbackRecord = await _pbxDbContext.OutboundDialPlanVariables
                .Where(x => x.OutboundDialPlanId == model.Id && x.Name == CampaignVariable.PostbackUrl)
                .FirstOrDefaultAsync();

            var postbackUrlExists = postbackRecord != null;

            if (!postbackUrlExists)
            {
                //need to insert if nothing persisted
                if (!string.IsNullOrEmpty(model.PostbackUrl))
                {
                    await AddCampaignVariable(model.Id, CampaignVariable.PostbackUrl, model.PostbackUrl);
                }

                return;
            }

            //update it because it exists
            if (postbackRecord.Value != model.PostbackUrl)
            {
                postbackRecord.Value = model.PostbackUrl;
                _pbxDbContext.Entry(postbackRecord).State = EntityState.Modified;
                await _pbxDbContext.SaveChangesAsync();
            }
        }

        private async Task UpsertQueue(AddEditCampaign model)
        {
            var queueRecord = await _pbxDbContext.OutboundDialPlanVariables
                .Where(x => x.OutboundDialPlanId == model.Id && x.Name == CampaignVariable.Queue)
                .FirstOrDefaultAsync();

            var queueExists = queueRecord != null;

            var queueKeyString = model.Queue?.QueueKey.ToString();
            if (!queueExists)
            {
                //need to insert if nothing persisted
                if (!string.IsNullOrEmpty(queueKeyString))
                {
                    await AddCampaignVariable(model.Id, CampaignVariable.Queue, queueKeyString);
                }

                return;
            }

            //update it because it exists
            if (!queueRecord.Value.Equals(queueKeyString, StringComparison.OrdinalIgnoreCase))
            {
                queueRecord.Value = queueKeyString;
                _pbxDbContext.Entry(queueRecord).State = EntityState.Modified;
                await _pbxDbContext.SaveChangesAsync();
            }
        }

        private static Campaign FromEntity(OutboundDialPlan entity, int campaignTypeId, SoundFileDto soundFileDto,
            CallerIdPool callerIdPool, QueueDto queueDto, string postbackUrl = null)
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
                PostbackUrl = postbackUrl,
                RingTime = entity.RingTime ?? 0,
                SoundFile = soundFileDto,
                Queue = queueDto,
                WrapEnabled = entity.WrapEnabled,
                WrapLength = entity.WrapLength
            };
    }
}