using System.Threading.Tasks;
using System.Net.Http;
using Microsoft.AspNetCore.Components;
using PbxHub.Admin.App.Wrapped;
using PbxHub.Admin.App.Exceptions;
using PbxHub.Common;

namespace PbxHub.Admin.App.Services
{
    public interface IQueueMemberService
    {
        Task<QueueMember> Create(QueueMember queueMember);
        Task<QueueMember> Get(int memberId);
        Task<QueueMember> Update(int memberId, QueueMember queueMember);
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
            var response = await HttpClient.PostJsonAsync<Response<QueueMember>>($"/api/QueueMembers", queueMember);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<QueueMember> Get(int memberId)
        {
            var response = await HttpClient.GetJsonAsync<Response<QueueMember>>($"/api/QueueMembers/{memberId}");

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task<QueueMember> Update(int memberId, QueueMember queueMember)
        {
            var response = await HttpClient.PutJsonAsync<Response<QueueMember>>($"/api/QueueMembers/{memberId}", queueMember);

            if (!response.Succeeded)
            {
                throw new ResponseException(response.Error);
            }

            return response.Data;
        }

        public async Task Delete(int memberId)
        {
            await HttpClient.DeleteAsync($"/api/QueueMembers/{memberId}");
        }
    }
}