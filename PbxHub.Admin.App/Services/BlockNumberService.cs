using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using PbxHub.Admin.App.Exceptions;
using PbxHub.Admin.App.Wrapped;
using PbxHub.Common;

namespace PbxHub.Admin.App.Services
{
    public interface IBlockNumberService
    {
        Task<BlockNumber> Create(int clientId, BlockNumber blockNumber);
        Task<BlockNumber> Get(int blockNumberId);
        Task<BlockNumber> Update(int blockNumberId, BlockNumber blockNumber);
        Task Delete(int blockNumberId);
    }

    public class BlockNumberService : IBlockNumberService
    {
        private readonly HttpClient HttpClient;

        public BlockNumberService(HttpClient _httpClient)
        {
            HttpClient = _httpClient;
        }

        public async Task<BlockNumber> Create(int clientId, BlockNumber blockNumber)
        {
            var response = await HttpClient.PostJsonAsync<Response<BlockNumber>>($"/api/BlockNumbers/{clientId}", blockNumber);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }
        
        public async Task<BlockNumber> Get(int blockNumberId)
        {
            var response = await HttpClient.GetJsonAsync<Response<BlockNumber>>($"/api/BlockNumbers/{blockNumberId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<BlockNumber> Update(int blockNumberId, BlockNumber blockNumber)
        {
            var response = await HttpClient.PostJsonAsync<Response<BlockNumber>>($"/api/BlockNumbers/{blockNumberId}", blockNumber);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task Delete(int blockNumberId)
        {
            await HttpClient.DeleteAsync($"/api/BlockNumbers/{blockNumberId}");
        }
    }
}
