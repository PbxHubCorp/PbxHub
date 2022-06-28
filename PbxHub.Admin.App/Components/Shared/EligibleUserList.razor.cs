using Microsoft.AspNetCore.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MudBlazor;
using PbxHub.Admin.App.Services;
using PbxHub.Common.Users;
using PbxHub.Common.Shared;
using PbxHub.Shared;

namespace PbxHub.Admin.App.Components.Shared
{
    public partial class EligibleUserList
    {
        [Parameter] public int ClientId { get; set; }

        [Parameter] public bool IsMultiple { get; set; }

        [Parameter] public List<int> SelectedIds { get; set; }

        [Parameter] public EventCallback<HashSet<User>> OnSelectedUsers { get; set; }

        [Inject] private IClientsService ClientsService { get; set; }

        private bool _isLoading = true;
        private MudTable<User> _table;
        private string _searchText = null;
        private HashSet<User> _selectedUsers = new();

        private void OnSearchHandler(string text)
        {
            _searchText = text;
            _table.ReloadServerData();
        }

        private async Task<TableData<User>> Reload(TableState state)
        {
            _isLoading = true;
            var users = new List<User>();
            var totalItems = 0;

            ListParameters param = new ListParameters
            {
                PageNumber = state.Page + 1,
                PageSize = state.PageSize,
                SearchText = _searchText
            };

            try
            {
                var response = await ClientsService.GetUsersAsync(ClientId, param);
                users = response.Data;
                totalItems = response.TotalRecords;

                users = state.SortLabel switch
                {
                    "user_name" => (users.OrderByDirection(state.SortDirection, o => o.fullName)).ToList(),
                    _ => users
                };

                foreach (var id in SelectedIds)
                {
                    var selectedUser = users.Find(x => x.userId == id);

                    if (selectedUser != null)
                        _selectedUsers.Add(selectedUser);
                }
            }
            catch (Exception)
            {
            }

            _isLoading = false;
            return new TableData<User> { TotalItems = totalItems, Items = users };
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
