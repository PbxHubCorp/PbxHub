using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using PbxHub.Common;

namespace PbxHub.Admin.Components.Clients
{
    public partial class ClientList
    {
        [Parameter]
        public List<Client> Clients { get; set; }

        [Parameter]
        public EventCallback<int> OnClientDeleted { get; set; }        

        [Parameter]
        public string SearchText { get; set; }

        public static Dictionary<string, string> HEADER_TABLE_CLIENT = new Dictionary<string, string>()
        {
            { "clientName", "Name" }, 
            { "keyEnabled", "Key Status" }, 
            { "administratorEmail", "Admin Email" }, 
            { "dedicatedPbx", "Dedicated PBX" }, 
            { "callRecordingHistory", "Call History" }, 
            { "callRecording", "Call Recording" }
        };

        protected async Task DeleteClient(int clientId)
        {
            await OnClientDeleted.InvokeAsync(clientId);
        }
    }
}
