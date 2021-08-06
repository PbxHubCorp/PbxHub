using Microsoft.AspNetCore.Components;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Net.Http;
using PbxHub.Admin.App.Wrapped;
using PbxHub.Admin.App.Exceptions;
using PbxHub.Common;

namespace PbxHub.Admin.App.Services
{
    public interface ICallFlowService
    {
        Task<CallFlow> Create(int clientId, CallFlow callFlow);
        Task<CallFlow> Get(int callFlowId);
        Task<CallFlow> Update(int callFlowId, CallFlow callFlow);
        Task Delete(int callFlowId);
        Task<CallFlow> CreateExtension(int callFlowId, Extension extension);
        Task<CallFlow> UpdateExtensions(int callFlowId, List<Extension> extensions);
        Task DeleteExtension(int callFlowId, string extensionName);
        Task<CallFlow> CreateStep(int callFlowId, Step step);
        Task<CallFlow> UpdateStep(int callFlowId, Step step);
        Task DeleteStep(int callFlowId, int stepId);
        Task<CallFlow> GetTemplate(int clientId);
        Task<IEnumerable<PbxTimeZone>> GetTimeZones();
        Task<IEnumerable<DestinationType>> GetDestinationTypes(int clientId);
    }

    public class CallFlowService : ICallFlowService
    {
        private readonly HttpClient HttpClient;

        public CallFlowService(HttpClient httpClient)
        {
            HttpClient = httpClient;
        }

        public async Task<CallFlow> Create(int clientId, CallFlow callFlow)
        {
            var response = await HttpClient.PostJsonAsync<Response<CallFlow>>($"/api/CallFlows/{clientId}", callFlow);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<CallFlow> Get(int callFlowId)
        {
            var response = await HttpClient.GetJsonAsync<Response<CallFlow>>($"/api/CallFlows/{callFlowId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<CallFlow> Update(int callFlowId, CallFlow callFlow)
        {
            var response = await HttpClient.PutJsonAsync<Response<CallFlow>>($"/api/CallFlow/{callFlowId}", callFlow);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task Delete(int callFlowId)
        {
            await HttpClient.DeleteAsync($"/api/CallFlows/{callFlowId}");
        }

        public async Task<CallFlow> CreateExtension(int callFlowId, Extension extension)
        {
            var response = await HttpClient.PostJsonAsync<Response<CallFlow>>($"/api/CallFlows/Extensions/{callFlowId}", extension);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<CallFlow> UpdateExtensions(int callFlowId, List<Extension> extensions)
        {
            var response = await HttpClient.PutJsonAsync<Response<CallFlow>>($"/api/CallFlows/Extensions/{callFlowId}", extensions);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task DeleteExtension(int callFlowId, string extensionName)
        {
            await HttpClient.DeleteAsync($"/api/CallFlows/Extensions/{callFlowId}/{extensionName}");
        }

        public async Task<CallFlow> CreateStep(int callFlowId, Step step)
        {
            var response = await HttpClient.PostJsonAsync<Response<CallFlow>>($"/api/CallFlows/Steps/{callFlowId}", step);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }
            return response.Data ;
        }

        public async Task<CallFlow> UpdateStep(int callFlowId, Step step)
        {
            var response = await HttpClient.PutJsonAsync<Response<CallFlow>>($"/api/CallFlows/Steps/{callFlowId}", step);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }
            return response.Data ;
        }

        public async Task DeleteStep(int callFlowId, int stepId)
        {
            await HttpClient.DeleteAsync($"/api/CallFlows/Steps/{callFlowId}/{stepId}");
        }

        public async Task<CallFlow> GetTemplate(int clientId)
        {
            var response = await HttpClient.GetJsonAsync<Response<CallFlow>>($"/api/CallFlows/Template/{clientId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<IEnumerable<PbxTimeZone>> GetTimeZones()
        {
            var response = await HttpClient.GetJsonAsync<Response<IEnumerable<PbxTimeZone>>>($"/api/CallFlows/TimeZones");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<IEnumerable<DestinationType>> GetDestinationTypes(int clientId)
        {
            var response = await HttpClient.GetJsonAsync<Response<IEnumerable<DestinationType>>>($"/api/CallFlows/DestinationTypes/{clientId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }
    }
}