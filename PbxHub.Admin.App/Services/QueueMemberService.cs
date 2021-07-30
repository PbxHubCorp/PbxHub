using Microsoft.AspNetCore.Components;
using System.Threading.Tasks;
using System.Net.Http;
using PbxHub.Common;

namespace PbxHub.Admin.App.Services
{
    public interface IQueueMemberService
    {
        Task<QueueMember> Create(QueueMember queueMember);
        Task<QueueMember> Get(int memberId);
        Task Update(int memberId, QueueMember queueMember);
        Task Delete(int memberId);
    }

    public class QueueMemberService : IQueueMemberService
    {
        private readonly HttpClient HttpClient;

        public QueueMemberService(HttpClient httpClient)
        {
            HttpClient = httpClient;
        }

        public async Task<QueueMember> Create(QueueMember queueMember)
        {
            return await HttpClient.PostJsonAsync<QueueMember>($"/api/QueueMembers", queueMember);
        }

        public async Task<QueueMember> Get(int memberId)
        {
            return await HttpClient.GetJsonAsync<QueueMember>($"/api/QueueMembers/{memberId}");
        }

        public async Task Update(int memberId, QueueMember queueMember)
        {
            await HttpClient.PutJsonAsync($"/api/QueueMembers/{memberId}", queueMember);
        }

        public async Task Delete(int memberId)
        {
            await HttpClient.DeleteAsync($"/api/QueueMembers/{memberId}");
        }
    }
}