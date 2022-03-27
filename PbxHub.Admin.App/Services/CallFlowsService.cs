using Microsoft.AspNetCore.Components;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Net.Http;
using PbxHub.Admin.App.Routes;
using PbxHub.Admin.App.Wrapped;
using PbxHub.Common.CallFlows;
using PbxHub.Common.Shared;

namespace PbxHub.Admin.App.Services
{
    public interface ICallFlowsService
    {
        public Task<Response<CallFlow>> CreateCallFlowAsync(
            int clientId, CallFlow callFlow);

        public Task<Response<CallFlow>> GetCallFlowAsync(
            int callFlowId);

        public Task<Response<CallFlow>> UpdateCallFlowAsync(
            int callFlowId, CallFlow callFlow);

        public Task DeleteCallFlowAsync(
            int callFlowId);

        public Task<Response<CallFlow>> CreateExtensionAsync(
            int callFlowId, Extension extension);

        public Task<Response<CallFlow>> UpdateExtensionsAsync(
            int callFlowId, List<Extension> extensions);

        public Task DeleteExtensionAsync(
            int callFlowId, string extensionName);

        public Task<Response<CallFlow>> CreateStepAsync(
            int callFlowId, Step step);

        public Task<Response<CallFlow>> UpdateStepAsync(
            int callFlowId, Step step);

        public Task DeleteStepAsync(
            int callFlowId, int stepId);

        public Task<Response<CallFlow>> GetTemplateCallFlowAsync(
            int clientId);

        public Task<Response<List<DestinationType>>> GetDestinationTypesAsync();
    }

    public class CallFlowsService : ICallFlowsService
    {
        private readonly HttpClient _httpClient;

        public CallFlowsService(
            HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<Response<CallFlow>> CreateCallFlowAsync(
            int clientId, CallFlow callFlow)
            => await _httpClient.PostJsonAsync<Response<CallFlow>>(
                CallFlowsEndpoints.Create(clientId), callFlow);

        public async Task<Response<CallFlow>> GetCallFlowAsync(
            int callFlowId)
            => await _httpClient.GetJsonAsync<Response<CallFlow>>(
                CallFlowsEndpoints.Get(callFlowId));

        public async Task<Response<CallFlow>> UpdateCallFlowAsync(
            int callFlowId, CallFlow callFlow)
            => await _httpClient.PutJsonAsync<Response<CallFlow>>(
                CallFlowsEndpoints.Update(callFlowId), callFlow);

        public async Task DeleteCallFlowAsync(
            int callFlowId)
            => await _httpClient.DeleteAsync(
                CallFlowsEndpoints.Delete(callFlowId));

        public async Task<Response<CallFlow>> CreateExtensionAsync(
            int callFlowId, Extension extension)
            => await _httpClient.PostJsonAsync<Response<CallFlow>>(
                CallFlowsEndpoints.CreateExtension(callFlowId), extension);

        public async Task<Response<CallFlow>> UpdateExtensionsAsync(
            int callFlowId, List<Extension> extensions)
            => await _httpClient.PutJsonAsync<Response<CallFlow>>(
                CallFlowsEndpoints.UpdateExtensions(callFlowId), extensions);

        public async Task DeleteExtensionAsync(
            int callFlowId, string extensionName)
            => await _httpClient.DeleteAsync(
                CallFlowsEndpoints.DeleteExtension(callFlowId, extensionName));

        public async Task<Response<CallFlow>> CreateStepAsync(
            int callFlowId, Step step)
            => await _httpClient.PostJsonAsync<Response<CallFlow>>(
                CallFlowsEndpoints.CreateStep(callFlowId), step);

        public async Task<Response<CallFlow>> UpdateStepAsync(
            int callFlowId, Step step)
            => await _httpClient.PutJsonAsync<Response<CallFlow>>(
                CallFlowsEndpoints.UpdateStep(callFlowId), step);

        public async Task DeleteStepAsync(
            int callFlowId, int stepId)
            => await _httpClient.DeleteAsync(
                CallFlowsEndpoints.DeleteStep(callFlowId, stepId));

        public async Task<Response<CallFlow>> GetTemplateCallFlowAsync(
            int clientId)
            => await _httpClient.GetJsonAsync<Response<CallFlow>>(
                CallFlowsEndpoints.GetTemplate(clientId));

        public async Task<Response<List<DestinationType>>> GetDestinationTypesAsync()
            => await _httpClient.GetJsonAsync<Response<List<DestinationType>>>(
                CallFlowsEndpoints.GetDestinationTypes());
    }
}
