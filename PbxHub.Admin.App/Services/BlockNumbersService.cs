using Microsoft.AspNetCore.Components;
using System.Threading.Tasks;
using System.Net.Http;
using PbxHub.Admin.App.Wrapped;
using PbxHub.Admin.App.Exceptions;
using PbxHub.Common.BlockNumber;


namespace PbxHub.Admin.App.Services
{
    public interface IBlockNumbersService
    {
        Task<(BlockNumber, string)> CreateBlockNumber(int clientId, BlockNumber blockNumber);
        Task<BlockNumber> GetBlockNumber(int blockNumberId);
        Task<(BlockNumber, string)> UpdateBlockNumber(int blockNumberId, BlockNumber blockNumber);
        Task DeleteBlockNumber(int blockNumberId);
    }

    public class BlockNumbersService : IBlockNumbersService
    {
        private readonly HttpClient _httpClient;

        public BlockNumbersService(
            HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<(BlockNumber, string)> CreateBlockNumber(int clientId, BlockNumber blockNumber)
        {
            var response = await _httpClient.PostJsonAsync<Response<BlockNumber>>(
                $"/api/BlockNumbers/{clientId}",
                blockNumber);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.Message);
        }

        public async Task<BlockNumber> GetBlockNumber(int blockNumberId)
        {
            var response = await _httpClient.GetJsonAsync<Response<BlockNumber>>(
                $"/api/BlockNumbers/{blockNumberId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<(BlockNumber, string)> UpdateBlockNumber(int blockNumberId, BlockNumber blockNumber)
        {
            var response = await _httpClient.PutJsonAsync<Response<BlockNumber>>(
                $"/api/BlockNumbers/{blockNumberId}",
                blockNumber);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.Message);
        }

        public async Task DeleteBlockNumber(int blockNumberId)
        {
            await _httpClient.DeleteAsync(
                $"/api/BlockNumbers/{blockNumberId}");
        }
    }
}
