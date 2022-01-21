using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using PbxHubApi.Common.CampaignsModels;
using PbxHubApi.Common.CampaignsModels.Enums;
using PbxHubApi.Repositories;
using PbxHubApi.Wrappers;

namespace PbxHubApi.Services
{
    public interface ICampaignService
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
        /// <param name="model"></param>
        /// <returns></returns>
        Task<Response<int>> SaveAsync(AddEditCampaign model);

        /// <summary>
        /// Archives a campaign for Client
        /// </summary>
        /// <param name="clientId"></param>
        /// <param name="campaignId"></param>
        /// <returns></returns>
        Task<Response> DeleteAsync(int clientId, int campaignId);
    }

    public class CampaignService : ICampaignService
    {
        private readonly ICampaignRepository _campaignRepo;

        public CampaignService(ICampaignRepository campaignRepo)
        {
            _campaignRepo = campaignRepo;
        }

        public async Task<Response<List<Campaign>>> GetCampaignsForClientAsync(int clientId)
        {
            try
            {
                ValidateClientId(clientId);

                var dialPlanCampaigns = await _campaignRepo.GetAllAsync(clientId);
                return new Response<List<Campaign>>(dialPlanCampaigns);
            }
            catch (Exception e)
            {
                // TODO: add logging
                return Response<List<Campaign>>.Failed("An error occured on the server. Unable to get Campaigns.");
            }
        }

        public async Task<Response<int>> SaveAsync(AddEditCampaign model)
        {
            try
            {
                ValidateClientId(model.ClientId);

                //check if it is a new campaign
                if (model.Id == 0)
                {
                    var assignedDialPlanId = await _campaignRepo.GetDialPlanIdForTypeAsync(model.CampaignType, model.AgentSelectionType);

                    if (model.CampaignType == CampaignTypeType.MachineDetectionLeaveAutomatedMessage &&
                        model.AgentSelectionType == AgentSelectionType.Queue && model.SoundFile != null)
                    {
                        await _campaignRepo.AddSoundFileVariableAsync(model);
                    }

                    var addModelWithDialPlan =
                        AddEditCampaignWithDialPlan.Create(assignedDialPlanId, addEditCampaign: model);
                    var newCampaignId = await _campaignRepo.AddAsync(addModelWithDialPlan);

                    return Response<int>.Success(newCampaignId);
                }

                //Update - make sure model exists
                var dto = await _campaignRepo.GetByIdAsync(model.Id);
                if (dto == null) return Response<int>.Failed("Campaign Not Found!");

                await _campaignRepo.UpdateAsync(model);

                return Response<int>.Success(model.Id, "Campaign Updated");
            }
            catch (Exception e)
            {
                // TODO: add logging
                return Response<int>.Failed("An error occured on the server. Unable to update campaign.");
            }
        }

        public async Task<Response> DeleteAsync(int clientId, int campaignId)
        {
            try
            {
                await _campaignRepo.DeleteAsync(clientId, campaignId);
                return Response.Success("Campaign removed successfully!");
            }
            catch (Exception e)
            {
                return Response.Failed("Unable to archive campaign.");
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
    }
}