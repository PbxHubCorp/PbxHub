using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.AspNetCore.Components;
using System.Threading.Tasks;
using PbxHub.Admin.App.Models;
using System.Net.Http;
using PbxHub.Common;

namespace PbxHub.Admin.App.Services
{
    public interface IQueueMemberService
    {
        Task<QueueMember> GetMemberById(int memberId);
        Task UpdateMember(int memberId, QueueMember model);
        Task DeleteMember(int memberId);

        Task<QueueMember> AddMember(QueueMember model);
    }

    public class QueueMemberService : IQueueMemberService
    {
        private readonly HttpClient _httpClient;

        public QueueMemberService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<QueueMember> GetMemberById(int memberId)
        {
            return await _httpClient.GetJsonAsync<QueueMember>($"/api/QueueMember/{memberId}");
        }

        public async Task UpdateMember(int memberId, QueueMember model)
        {
            await _httpClient.PutJsonAsync($"/api/QueueMember/{memberId}", model);
        }

        public async Task DeleteMember(int memberId)
        {
            await _httpClient.DeleteAsync($"/api/QueueMember/{memberId}");
        }

        public async Task<QueueMember> AddMember(QueueMember model)
        {
            return await _httpClient.PostJsonAsync<QueueMember>($"/api/QueueMember", model);
        }
    }
}
