using Microsoft.AspNetCore.Components;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using MudBlazor;
using PbxHub.Admin.App.Services;
using PbxHub.Common.Users;
using PbxHub.Common.Shared;
using PbxHub.Shared;

namespace PbxHub.Admin.App.Components.Shared
{
    public partial class EligibleQueueUserList
    {
        [Parameter] public int QueueId { get; set; }

        [Parameter] public bool IsMultiple { get; set; }

        [Parameter] public bool MemberOrSupervisor { get; set; }

        [Parameter] public EventCallback<HashSet<User>> OnSelectedUsers { get; set; }

        [Inject] private IQueuesService QueuesService { get; set; }

        private bool _isLoading = true;
        private MudTable<User> _table;
        private string _searchText = null;
        private HashSet<User> _selectedUsers = new();

        private async Task<TableData<User>> Reload(TableState state)
        {
            _isLoading = true;
            var queueUsers = new List<User>();
            var totalItems = 0;

            ListParameters param = new ListParameters
            {
                PageNumber = state.Page + 1,
                PageSize = state.PageSize,
                SearchText = _searchText
            };

            try
            {
                var response = MemberOrSupervisor
                    ? await QueuesService.GetEligibleQueueMembersAsync(QueueId, param)
                    : await QueuesService.GetEligibleQueueSupervisorsAsync(QueueId, param);
                queueUsers = response.Data;
                totalItems = response.TotalRecords;

                queueUsers = state.SortLabel switch
                {
                    "name" => (queueUsers.OrderByDirection(state.SortDirection, o => o.fullName)).ToList(),
                    "extension" => (queueUsers.OrderByDirection(state.SortDirection, o => o.extension)).ToList(),
                    _ => queueUsers
                };
            }
            catch (Exception)
            {
            }

            _isLoading = false;
            return new TableData<User> { TotalItems = totalItems, Items = queueUsers };
        }

        private void OnSearchHandler(string text)
        {
            _searchText = text;
            _table.ReloadServerData();
        }

        private async Task OnSelectedItemsChanged(HashSet<User> selectedUsers)
        {
            if (IsMultiple == false)
            {
                if (selectedUsers.Count > 0)
                {
                    var user = selectedUsers.Last();
                    _selectedUsers.Clear();
                    _selectedUsers.Add(user);
                }
                else
                {
                    _selectedUsers.Clear();
                }
            }
            else
            {
                _selectedUsers = selectedUsers;
            }

            await OnSelectedUsers.InvokeAsync(_selectedUsers);
        }
    }
}
