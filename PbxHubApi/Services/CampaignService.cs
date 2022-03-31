using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using PbxHub.Shared.Wrappers;
using PbxHubApi.Common.CampaignsModels;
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
        /// <param name="parameters"></param>
        /// <returns></returns>
        Task<Response<(List<Campaign> Items, int TotalRecords)>> GetCampaignsForClientAsync(int clientId, CampaignListParameters parameters);

        /// <summary>
        /// Gets campaign by id
        /// </summary>
        /// <param name="clientId"></param>
        /// <param name="campaignId"></param>
        /// <returns></returns>
        Task<Response<Campaign>> GetByIdAsync(int clientId, int campaignId);
        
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

        public async Task<Response<(List<Campaign> Items, int TotalRecords)>> GetCampaignsForClientAsync(int clientId, CampaignListParameters parameters)
        {
            try
            {
                ValidateClientId(clientId);

                var obj = await _campaignRepo.GetAllAsync(clientId, parameters);
                return new Response<(List<Campaign> Items, int TotalRecords)>((obj.Items, obj.TotalRecords));
            }
            catch (Exception e)
            {
                // TODO: add logging
                return Response<(List<Campaign> data, int totalRecords)>.Failed("An error occurred on the server. Unable to get Campaigns.");
            }
        }

        public async Task<Response<Campaign>> GetByIdAsync(int clientId, int campaignId)
        {
            try
            {
                ValidateClientId(clientId);
                var campaign = await _campaignRepo.GetByIdAsync(clientId, campaignId);
                return new Response<Campaign>(campaign);
            }
            catch (Exception e)
            {
                return Response<Campaign>.Failed("An error occurred on the server. Unable to get Campaign.");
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
                    
                    var newCampaignId = await _campaignRepo.AddAsync(model, assignedDialPlanId);

                    return Response<int>.Success(newCampaignId);
                }

                //Update - make sure model exists
                var dtoExists = await _campaignRepo.DoesItemExist(model.Id);
                if (!dtoExists) return Response<int>.Failed("Campaign Not Found!");

                await _campaignRepo.UpdateAsync(model);
                

                return Response<int>.Success(model.Id, "Campaign Updated");
            }
            catch (Exception e)
            {
                // TODO: add logging
                return Response<int>.Failed("An error occured on the server. Unable to save campaign.");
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