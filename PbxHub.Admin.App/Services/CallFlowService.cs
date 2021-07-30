using System.Collections.Generic;
using Microsoft.AspNetCore.Components;
using System.Threading.Tasks;
using System.Net.Http;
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
            return await HttpClient.PostJsonAsync<CallFlow>($"/api/CallFlows/{clientId}", callFlow);
        }

        public async Task<CallFlow> Get(int callFlowId)
        {
            return await HttpClient.GetJsonAsync<CallFlow>($"/api/CallFlows/{callFlowId}");
        }

        public async Task<CallFlow> Update(int callFlowId, CallFlow callFlow)
        {
            return await HttpClient.PutJsonAsync<CallFlow>($"/api/CallFlow/{callFlowId}", callFlow);
        }

        public async Task Delete(int callFlowId)
        {
            await HttpClient.DeleteAsync($"/api/CallFlows/{callFlowId}");
        }

        public async Task<CallFlow> CreateExtension(int callFlowId, Extension extension)
        {
            return await HttpClient.PostJsonAsync<CallFlow>($"/api/CallFlows/Extensions/{callFlowId}", extension);
        }

        public async Task<CallFlow> UpdateExtensions(int callFlowId, List<Extension> extensions)
        {
            return await HttpClient.PutJsonAsync<CallFlow>($"/api/CallFlows/Extensions/{callFlowId}", extensions);
        }

        public async Task DeleteExtension(int callFlowId, string extensionName)
        {
            await HttpClient.DeleteAsync($"/api/CallFlows/Extensions/{callFlowId}/{extensionName}");
        }

        public async Task<CallFlow> CreateStep(int callFlowId, Step step)
        {
            return await HttpClient.PostJsonAsync<CallFlow>($"/api/CallFlows/Steps/{callFlowId}", step);
        }

        public async Task<CallFlow> UpdateStep(int callFlowId, Step step)
        {
            return await HttpClient.PutJsonAsync<CallFlow>($"/api/CallFlows/Steps/{callFlowId}", step);
        }

        public async Task DeleteStep(int callFlowId, int stepId)
        {
            await HttpClient.DeleteAsync($"/api/CallFlows/Steps/{callFlowId}/{stepId}");
        }

        public async Task<CallFlow> GetTemplate(int clientId)
        {
            return await HttpClient.GetJsonAsync<CallFlow>($"/api/CallFlows/Template/{clientId}");
        }

        public async Task<IEnumerable<PbxTimeZone>> GetTimeZones()
        {
            return await HttpClient.GetJsonAsync<PbxTimeZone[]>($"/api/CallFlows/TimeZones");
        }

        public async Task<IEnumerable<DestinationType>> GetDestinationTypes(int clientId)
        {
            return await HttpClient.GetJsonAsync<DestinationType[]>($"/api/CallFlows/DestinationTypes/{clientId}");
        }
    }
}