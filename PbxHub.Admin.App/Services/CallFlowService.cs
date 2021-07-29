using System.Collections.Generic;
using Microsoft.AspNetCore.Components;
using System.Threading.Tasks;
using System.Net.Http;
using PbxHub.Common;

namespace PbxHub.Admin.App.Services
{
    public interface ICallFlowService
    {
        Task<CallFlow> EditCallFlow(CallFlow callFlow);
        Task<CallFlow> GetCallFlow(int callFlowId);
        Task<CallFlow> GetTemplate(int clientId);
        Task<CallFlow> CreateCallFlow(int clientId, CallFlow callFlow);
        Task DeleteCallFlow(int callFlowId);
        Task<IEnumerable<Extension>> GetExtensions(int callFlowId);
        Task<CallFlow> AddExtension(int callFlowId, Extension extension);
        Task<CallFlow> ChangeExtension(int callFlowId, List<Extension> extensions);
        Task DeleteExtension(int callFlowId, string extensionName);
        Task<CallFlow> AddStep(int callFlowId, Step step);
        Task<CallFlow> EditStep(int callFlowId, Step step);
        Task DeleteStep(int callFlowId, int stepId);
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

        public async Task<CallFlow> EditCallFlow(CallFlow callFlow)
        {
            return await HttpClient.PutJsonAsync<CallFlow>($"/api/CallFlow/EditCallFlow", callFlow);
        }

        public async Task<CallFlow> GetCallFlow(int callFlowId)
        {
            return await HttpClient.GetJsonAsync<CallFlow>($"/api/CallFlows/{callFlowId}");
        }
        
        public async Task<CallFlow> GetTemplate(int clientId)
        {
            return await HttpClient.GetJsonAsync<CallFlow>($"/api/CallFlows/GetTemplate/{clientId}");
        }

        public async Task<CallFlow> CreateCallFlow(int clientId, CallFlow callFlow)
        {
            return await HttpClient.PostJsonAsync<CallFlow>($"/api/CallFlows/{clientId}", callFlow);
        }

        public async Task DeleteCallFlow(int callFlowId)
        {
            await HttpClient.DeleteAsync($"/api/CallFlows/{callFlowId}");
        }

        public async Task<IEnumerable<Extension>> GetExtensions(int callFlowId)
        {
            return await HttpClient.GetJsonAsync<Extension[]>($"/api/CallFlows/GetExtensions/{callFlowId}");
        }

        public async Task<CallFlow> AddExtension(int callFlowId, Extension extension)
        {
            return await HttpClient.PostJsonAsync<CallFlow>($"/api/CallFlows/AddExtension/{callFlowId}", extension);
        }

        public async Task<CallFlow> ChangeExtension(int callFlowId, List<Extension> extensions)
        {
            return await HttpClient.PutJsonAsync<CallFlow>($"/api/CallFlows/ChangeExtension/{callFlowId}", extensions);
        }

        public async Task DeleteExtension(int callFlowId, string extensionName)
        {
            await HttpClient.DeleteAsync($"/api/CallFlows/DeleteExtension/{callFlowId}/{extensionName}");
        }

        public async Task<CallFlow> AddStep(int callFlowId, Step step)
        {
            return await HttpClient.PostJsonAsync<CallFlow>($"/api/CallFlows/AddStep/{callFlowId}", step);
        }

        public async Task<CallFlow> EditStep(int callFlowId, Step step)
        {
            return await HttpClient.PutJsonAsync<CallFlow>($"/api/CallFlows/EditStep/{callFlowId}", step);
        }

        public async Task DeleteStep(int callFlowId, int stepId)
        {
            await HttpClient.DeleteAsync($"/api/CallFlows/DeleteStep/{callFlowId}/{stepId}");
        }

        public async Task<IEnumerable<PbxTimeZone>> GetTimeZones()
        {
            return await HttpClient.GetJsonAsync<PbxTimeZone[]>($"/api/CallFlows/GetTimeZones");
        }

        public async Task<IEnumerable<DestinationType>> GetDestinationTypes(int clientId)
        {
            return await HttpClient.GetJsonAsync<DestinationType[]>($"/api/CallFlows/GetDestinationTypes/{clientId}");
        }
    }
}