using System.Collections.Generic;
using Microsoft.AspNetCore.Components;
using System.Threading.Tasks;
using System.Net.Http;
using PbxHub.Common;

namespace PbxHub.Admin.App.Services
{
    public interface ICallFlowService
    {
        Task<IEnumerable<CallFlow>> GetCallFlows(int clientId);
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

        public async Task<IEnumerable<CallFlow>> GetCallFlows(int clientId)
        {
            return await HttpClient.GetJsonAsync<CallFlow[]>($"/api/CallFlow/GetCallFlows/{clientId}");
        }

        public async Task<CallFlow> EditCallFlow(CallFlow callFlow)
        {
            return await HttpClient.PutJsonAsync<CallFlow>($"/api/CallFlow/EditCallFlow", callFlow);
        }

        public async Task<CallFlow> GetCallFlow(int callFlowId)
        {
            return await HttpClient.GetJsonAsync<CallFlow>($"/api/CallFlow/GetCallFlow/{callFlowId}");
        }
        
        public async Task<CallFlow> GetTemplate(int clientId)
        {
            return await HttpClient.GetJsonAsync<CallFlow>($"/api/CallFlow/GetTemplate/{clientId}");
        }

        public async Task<CallFlow> CreateCallFlow(int clientId, CallFlow callFlow)
        {
            return await HttpClient.PostJsonAsync<CallFlow>($"/api/CallFlow/{clientId}", callFlow);
        }

        public async Task DeleteCallFlow(int callFlowId)
        {
            await HttpClient.DeleteAsync($"/api/CallFlow/DeleteCallFlow/{callFlowId}");
        }

        public async Task<IEnumerable<Extension>> GetExtensions(int callFlowId)
        {
            return await HttpClient.GetJsonAsync<Extension[]>($"/api/CallFlow/GetExtensions/{callFlowId}");
        }

        public async Task<CallFlow> AddExtension(int callFlowId, Extension extension)
        {
            return await HttpClient.PostJsonAsync<CallFlow>($"/api/CallFlow/AddExtension/{callFlowId}", extension);
        }

        public async Task<CallFlow> ChangeExtension(int callFlowId, List<Extension> extensions)
        {
            return await HttpClient.PutJsonAsync<CallFlow>($"/api/CallFlow/ChangeExtension/{callFlowId}", extensions);
        }

        public async Task DeleteExtension(int callFlowId, string extensionName)
        {
            await HttpClient.DeleteAsync($"/api/CallFlow/DeleteExtension/{callFlowId}/{extensionName}");
        }

        public async Task<CallFlow> AddStep(int callFlowId, Step step)
        {
            return await HttpClient.PostJsonAsync<CallFlow>($"/api/CallFlow/AddStep/{callFlowId}", step);
        }

        public async Task<CallFlow> EditStep(int callFlowId, Step step)
        {
            return await HttpClient.PutJsonAsync<CallFlow>($"/api/CallFlow/EditStep/{callFlowId}", step);
        }

        public async Task DeleteStep(int callFlowId, int stepId)
        {
            await HttpClient.DeleteAsync($"/api/CallFlow/DeleteStep/{callFlowId}/{stepId}");
        }

        public async Task<IEnumerable<PbxTimeZone>> GetTimeZones()
        {
            return await HttpClient.GetJsonAsync<PbxTimeZone[]>($"/api/CallFlow/GetTimeZones");
        }

        public async Task<IEnumerable<DestinationType>> GetDestinationTypes(int clientId)
        {
            return await HttpClient.GetJsonAsync<DestinationType[]>($"/api/CallFlow/GetDestinationTypes/{clientId}");
        }
    }
}
