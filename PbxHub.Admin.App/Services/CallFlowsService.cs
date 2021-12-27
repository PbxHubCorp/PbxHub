using Microsoft.AspNetCore.Components;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Net.Http;
using PbxHub.Admin.App.Wrapped;
using PbxHub.Admin.App.Exceptions;
using PbxHub.Common.CallFlows;
using PbxHub.Common.Shared;

namespace PbxHub.Admin.App.Services
{
    public interface ICallFlowsService
    {
        Task<(CallFlow, string)> CreateCallFlow(int clientId, CallFlow callFlow);
        Task<CallFlow> GetCallFlow(int callFlowId);
        Task<(CallFlow, string)> UpdateCallFlow(int callFlowId, CallFlow callFlow);
        Task DeleteCallFlow(int callFlowId);
        Task<(CallFlow, string)> CreateExtension(int callFlowId, Extension extension);
        Task<(CallFlow, string)> UpdateExtensions(int callFlowId, List<Extension> extensions);
        Task DeleteExtension(int callFlowId, string extensionName);
        Task<(CallFlow, string)> CreateStep(int callFlowId, Step step);
        Task<(CallFlow, string)> UpdateStep(int callFlowId, Step step);
        Task DeleteStep(int callFlowId, int stepId);
        Task<CallFlow> GetTemplateCallFlow(int clientId);
        Task<IEnumerable<DestinationType>> GetCallFlowDestinationTypes();
    }

    public class CallFlowsService : ICallFlowsService
    {
        private readonly HttpClient _httpClient;

        public CallFlowsService(
            HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<(CallFlow, string)> CreateCallFlow(int clientId, CallFlow callFlow)
        {
            var response = await _httpClient.PostJsonAsync<Response<CallFlow>>(
                $"/api/CallFlows/{clientId}",
                callFlow);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.Message);
        }

        public async Task<CallFlow> GetCallFlow(int callFlowId)
        {
            var response = await _httpClient.GetJsonAsync<Response<CallFlow>>(
                $"/api/CallFlows/{callFlowId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<(CallFlow, string)> UpdateCallFlow(int callFlowId, CallFlow callFlow)
        {
            var response = await _httpClient.PutJsonAsync<Response<CallFlow>>(
                $"/api/CallFlows/{callFlowId}",
                callFlow);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.Message);
        }

        public async Task DeleteCallFlow(int callFlowId)
        {
            await _httpClient.DeleteAsync(
                $"/api/CallFlows/{callFlowId}");
        }

        public async Task<(CallFlow, string)> CreateExtension(int callFlowId, Extension extension)
        {
            var response = await _httpClient.PostJsonAsync<Response<CallFlow>>(
                $"/api/CallFlows/Extensions/{callFlowId}",
                extension);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.Message);
        }

        public async Task<(CallFlow, string)> UpdateExtensions(int callFlowId, List<Extension> extensions)
        {
            var response = await _httpClient.PutJsonAsync<Response<CallFlow>>(
                $"/api/CallFlows/Extensions/{callFlowId}",
                extensions);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return (response.Data, response.Message);
        }

        public async Task DeleteExtension(int callFlowId, string extensionName)
        {
            await _httpClient.DeleteAsync(
                $"/api/CallFlows/Extensions/{callFlowId}/{extensionName}");
        }

        public async Task<(CallFlow, string)> CreateStep(int callFlowId, Step step)
        {
            var response = await _httpClient.PostJsonAsync<Response<CallFlow>>(
                $"/api/CallFlows/Steps/{callFlowId}",
                step);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }
            return (response.Data, response.Message);
        }

        public async Task<(CallFlow, string)> UpdateStep(int callFlowId, Step step)
        {
            var response = await _httpClient.PutJsonAsync<Response<CallFlow>>(
                $"/api/CallFlows/Steps/{callFlowId}",
                step);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }
            return (response.Data, response.Message);
        }

        public async Task DeleteStep(int callFlowId, int stepId)
        {
            await _httpClient.DeleteAsync(
                $"/api/CallFlows/Steps/{callFlowId}/{stepId}");
        }

        public async Task<CallFlow> GetTemplateCallFlow(int clientId)
        {
            var response = await _httpClient.GetJsonAsync<Response<CallFlow>>(
                $"/api/CallFlows/Template/{clientId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<IEnumerable<DestinationType>> GetCallFlowDestinationTypes()
        {
            var response = await _httpClient.GetJsonAsync<Response<IEnumerable<DestinationType>>>(
                $"/api/CallFlows/DestinationTypes");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }
    }
}
