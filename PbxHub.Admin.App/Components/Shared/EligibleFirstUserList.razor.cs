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
    public partial class EligibleFirstUserList
    {
        [Parameter] public int ClientId { get; set; }

        [Parameter] public bool IsMultiple { get; set; }

        [Parameter] public List<int> SelectedIds { get; set; }

        [Parameter] public EventCallback<HashSet<UserLite>> OnSelectedUserLites { get; set; }

        [Inject] private INumberRoutesService NumberRoutesService { get; set; }

        private bool _isLoading = true;
        private MudTable<UserLite> _table;
        private string _searchText = null;
        private HashSet<UserLite> _selectedUsers = new();

        private void OnSearchHandler(string text)
        {
            _searchText = text;
            _table.ReloadServerData();
        }

        private async Task<TableData<UserLite>> Reload(TableState state)
        {
            _isLoading = true;
            var users = new List<UserLite>();
            var totalItems = 0;

            ListParameters param = new ListParameters
            {
                PageNumber = state.Page + 1,
                PageSize = state.PageSize,
                SearchText = _searchText
            };

            try
            {
                var response = await NumberRoutesService.GetFirstUsersAsync(ClientId, param);
                users = response.Data;
                totalItems = response.TotalRecords;

                users = state.SortLabel switch
                {
                    "user_name" => (users.OrderByDirection(state.SortDirection, o => o.fullName)).ToList(),
                    _ => users
                };

                foreach (var id in SelectedIds)
                {
                    _selectedUsers.Add(users.Find(x => x.id == id));
                }
            }
            catch (Exception)
            {
            }

            _isLoading = false;
            return new TableData<UserLite> { TotalItems = totalItems, Items = users };
        }

        private async Task OnSelectedItemsChanged(HashSet<UserLite> selectedUserLites)
        {
            if (IsMultiple == false)
            {
                if (selectedUserLites.Count > 0)
                {
                    var user = selectedUserLites.Last();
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
                _selectedUsers = selectedUserLites;
            }


            await OnSelectedUserLites.InvokeAsync(_selectedUsers);
        }
    }
}
