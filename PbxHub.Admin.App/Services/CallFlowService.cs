using System.Collections.Generic;
using Microsoft.AspNetCore.Components;
using System.Threading.Tasks;
using System.Net.Http;
using PbxHub.Admin.App.Wrapped;
using PbxHub.Common;

namespace PbxHub.Admin.App.Services
{
    public interface ICallFlowService
    {
        Task<Response<CallFlow>> Create(int clientId, CallFlow callFlow);
        Task<Response<CallFlow>> Get(int callFlowId);
        Task<Response<CallFlow>> Update(int callFlowId, CallFlow callFlow);
        Task Delete(int callFlowId);
        Task<Response<CallFlow>> CreateExtension(int callFlowId, Extension extension);
        Task<Response<CallFlow>> UpdateExtensions(int callFlowId, List<Extension> extensions);
        Task DeleteExtension(int callFlowId, string extensionName);
        Task<Response<CallFlow>> CreateStep(int callFlowId, Step step);
        Task<Response<CallFlow>> UpdateStep(int callFlowId, Step step);
        Task DeleteStep(int callFlowId, int stepId);
        Task<Response<CallFlow>> GetTemplate(int clientId);
        Task<Response<IEnumerable<PbxTimeZone>>> GetTimeZones();
        Task<Response<IEnumerable<DestinationType>>> GetDestinationTypes(int clientId);
    }

    public class CallFlowService : ICallFlowService
    {
        private readonly HttpClient HttpClient;

        public CallFlowService(HttpClient httpClient)
        {
            HttpClient = httpClient;
        }

        public async Task<Response<CallFlow>> Create(int clientId, CallFlow callFlow)
        {
            return await HttpClient.PostJsonAsync<Response<CallFlow>>($"/api/CallFlows/{clientId}", callFlow);
        }

        public async Task<Response<CallFlow>> Get(int callFlowId)
        {
            return await HttpClient.GetJsonAsync<Response<CallFlow>>($"/api/CallFlows/{callFlowId}");
        }

        public async Task<Response<CallFlow>> Update(int callFlowId, CallFlow callFlow)
        {
            return await HttpClient.PutJsonAsync<Response<CallFlow>>($"/api/CallFlow/{callFlowId}", callFlow);
        }

        public async Task Delete(int callFlowId)
        {
            await HttpClient.DeleteAsync($"/api/CallFlows/{callFlowId}");
        }

        public async Task<Response<CallFlow>> CreateExtension(int callFlowId, Extension extension)
        {
            return await HttpClient.PostJsonAsync<Response<CallFlow>>($"/api/CallFlows/Extensions/{callFlowId}", extension);
        }

        public async Task<Response<CallFlow>> UpdateExtensions(int callFlowId, List<Extension> extensions)
        {
            return await HttpClient.PutJsonAsync<Response<CallFlow>>($"/api/CallFlows/Extensions/{callFlowId}", extensions);
        }

        public async Task DeleteExtension(int callFlowId, string extensionName)
        {
            await HttpClient.DeleteAsync($"/api/CallFlows/Extensions/{callFlowId}/{extensionName}");
        }

        public async Task<Response<CallFlow>> CreateStep(int callFlowId, Step step)
        {
            return await HttpClient.PostJsonAsync<Response<CallFlow>>($"/api/CallFlows/Steps/{callFlowId}", step);
        }

        public async Task<Response<CallFlow>> UpdateStep(int callFlowId, Step step)
        {
            return await HttpClient.PutJsonAsync<Response<CallFlow>>($"/api/CallFlows/Steps/{callFlowId}", step);
        }

        public async Task DeleteStep(int callFlowId, int stepId)
        {
            await HttpClient.DeleteAsync($"/api/CallFlows/Steps/{callFlowId}/{stepId}");
        }

        public async Task<Response<CallFlow>> GetTemplate(int clientId)
        {
            return await HttpClient.GetJsonAsync<Response<CallFlow>>($"/api/CallFlows/Template/{clientId}");
        }

        public async Task<Response<IEnumerable<PbxTimeZone>>> GetTimeZones()
        {
            return await HttpClient.GetJsonAsync<Response<IEnumerable<PbxTimeZone>>>($"/api/CallFlows/TimeZones");
        }

        public async Task<Response<IEnumerable<DestinationType>>> GetDestinationTypes(int clientId)
        {
            return await HttpClient.GetJsonAsync<Response<IEnumerable<DestinationType>>>($"/api/CallFlows/DestinationTypes/{clientId}");
        }
    }
}