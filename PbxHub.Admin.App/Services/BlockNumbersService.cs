using Microsoft.AspNetCore.Components;
using System.Threading.Tasks;
using System.Net.Http;
using PbxHub.Admin.App.Wrapped;
using PbxHub.Admin.App.Routes;
using PbxHub.Common.BlockNumber;

namespace PbxHub.Admin.App.Services
{
    public interface IBlockNumbersService
    {
        public Task<Response<BlockNumber>> CreateBlockNumberAsync(
            int clientId, BlockNumber blockNumber);

        public Task<Response<BlockNumber>> GetBlockNumberAsync(
            int blockNumberId);

        public Task<Response<BlockNumber>> UpdateBlockNumberAsync(
            int blockNumberId, BlockNumber blockNumber);

        public Task DeleteBlockNumberAsync(
            int blockNumberId);
    }

    public class BlockNumbersService : IBlockNumbersService
    {
        private readonly HttpClient _httpClient;

        public BlockNumbersService(
            HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<Response<BlockNumber>> CreateBlockNumberAsync(
            int clientId, BlockNumber blockNumber)
            => await _httpClient.PostJsonAsync<Response<BlockNumber>>(
                BlockNumbersEndpoints.Create(clientId), blockNumber);

        public async Task<Response<BlockNumber>> GetBlockNumberAsync(
            int blockNumberId)
            => await _httpClient.GetJsonAsync<Response<BlockNumber>>(
                BlockNumbersEndpoints.Get(blockNumberId));

        public async Task<Response<BlockNumber>> UpdateBlockNumberAsync(
            int blockNumberId, BlockNumber blockNumber)
            => await _httpClient.PutJsonAsync<Response<BlockNumber>>(
                BlockNumbersEndpoints.Update(blockNumberId), blockNumber);

        public async Task DeleteBlockNumberAsync(
            int blockNumberId)
            => await _httpClient.DeleteAsync(
                BlockNumbersEndpoints.Delete(blockNumberId));
    }
}
