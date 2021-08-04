using Microsoft.AspNetCore.Components;
using System.Threading.Tasks;
using System.Net.Http;
using PbxHub.Admin.App.Wrapped;
using PbxHub.Common;

namespace PbxHub.Admin.App.Services
{
    public interface IQueueMemberService
    {
        Task<Response<QueueMember>> Create(QueueMember queueMember);
        Task<Response<QueueMember>> Get(int memberId);
        Task<Response<QueueMember>> Update(int memberId, QueueMember queueMember);
        Task Delete(int memberId);
    }

    public class QueueMemberService : IQueueMemberService
    {
        private readonly HttpClient HttpClient;

        public QueueMemberService(HttpClient httpClient)
        {
            HttpClient = httpClient;
        }

        public async Task<Response<QueueMember>> Create(QueueMember queueMember)
        {
            return await HttpClient.PostJsonAsync<Response<QueueMember>>($"/api/QueueMembers", queueMember);
        }

        public async Task<Response<QueueMember>> Get(int memberId)
        {
            return await HttpClient.GetJsonAsync<Response<QueueMember>>($"/api/QueueMembers/{memberId}");
        }

        public async Task<Response<QueueMember>> Update(int memberId, QueueMember queueMember)
        {
            return await HttpClient.PutJsonAsync<Response<QueueMember>>($"/api/QueueMembers/{memberId}", queueMember);
        }

        public async Task Delete(int memberId)
        {
            await HttpClient.DeleteAsync($"/api/QueueMembers/{memberId}");
        }
    }
}