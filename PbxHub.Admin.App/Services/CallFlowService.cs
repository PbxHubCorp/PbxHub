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
        Task<CallFlow> GetCallFlow(int callFlowId);
        Task<IEnumerable<Extension>> GetExtensions(int callFlowId);
        Task<IEnumerable<PbxTimeZone>> GetTimeZones();
        Task<CallFlow> GetTemplate(int clientId);
        Task<CallFlow> CreateCallFlow(int clientId, CallFlow callFlow);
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

        public async Task<CallFlow> GetCallFlow(int callFlowId)
        {
            return await HttpClient.GetJsonAsync<CallFlow>($"/api/CallFlow/GetCallFlow/{callFlowId}");
        }

        public async Task<IEnumerable<Extension>> GetExtensions(int callFlowId)
        {
            return await HttpClient.GetJsonAsync<Extension[]>($"/api/CallFlow/GetExtensions/{callFlowId}");
        }

        public async Task<IEnumerable<PbxTimeZone>> GetTimeZones()
        {
            return await HttpClient.GetJsonAsync<PbxTimeZone[]>($"/api/CallFlow/GetTimeZones");
        }

        public async Task<CallFlow> GetTemplate(int clientId)
        {
            return await HttpClient.GetJsonAsync<CallFlow>($"/api/CallFlow/GetTemplate/{clientId}");
        }

        public async Task<CallFlow> CreateCallFlow(int clientId, CallFlow callFlow)
        {
            return await HttpClient.PostJsonAsync<CallFlow>($"/api/CallFlow/{clientId}", callFlow);
        }
    }
}
