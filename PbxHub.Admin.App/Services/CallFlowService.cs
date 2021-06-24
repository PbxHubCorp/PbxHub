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
        Task<IEnumerable<Sale>> GetSales(int callFlowId);
        Task<IEnumerable<Extension>> GetExtensions(int callFlowId);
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
            string json = System.IO.File.ReadAllText("wwwroot/mockups/callflows.json");
            return Newtonsoft.Json.JsonConvert.DeserializeObject<CallFlow[]>(json);
        }

        public async Task<IEnumerable<Sale>> GetSales(int callFlowId)
        {
            string json = System.IO.File.ReadAllText("wwwroot/mockups/sales.json");
            return Newtonsoft.Json.JsonConvert.DeserializeObject<Sale[]>(json);
        }

        public async Task<IEnumerable<Extension>> GetExtensions(int callFlowId)
        {
            string json = System.IO.File.ReadAllText("wwwroot/mockups/extensions.json");
            return Newtonsoft.Json.JsonConvert.DeserializeObject<Extension[]>(json);
        }
    }
}
