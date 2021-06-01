using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Components;
using MudBlazor;
using PbxHub.Common;

namespace PbxHub.Admin.Components.Queues
{
    public partial class QueueAddUserDlg
    {
        [Parameter]
        public List<User> QueueEligibleUsers { get; set; }

        [CascadingParameter]
        public MudDialogInstance MudDialog { get; set; }

        private List<User> FilteredUsers { get; set; }
        private string SearchText { get; set; }
        private HashSet<User> SelectedUsers { get; set; } = new HashSet<User>();

        protected override void OnParametersSet()
        {
            if (SearchText != null && SearchText.Length > 0)
            {
                FilteredUsers = QueueEligibleUsers.Where(user => user.fullName.ToLower().Contains(SearchText.ToLower())).ToList();
            }
            else
            {
                FilteredUsers = QueueEligibleUsers;
            }
            base.OnParametersSet();
        }

        private void OnSearchHandler()
        {
            if (SearchText != null && SearchText.Length > 0)
            {
                FilteredUsers = QueueEligibleUsers.Where(user => user.fullName.ToLower().Contains(SearchText.ToLower())).ToList();
            }
            else
            {
                FilteredUsers = QueueEligibleUsers;
            }
        }

        private void OnAssignHandler()
        {
            MudDialog.Close(DialogResult.Ok<HashSet<User>>(SelectedUsers));
        }

        private void OnCancelHandler()
        {
            SelectedUsers.Clear();
            MudDialog.Cancel();
        }
    }
}