using Microsoft.AspNetCore.Components;
using MudBlazor;
using PbxHub.Common;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PbxHub.Admin.Components.Queues
{
    public partial class QueueAddUserDlg
    {
        [Parameter]
        public EventCallback<List<User>> OnAddQueueUsers { get; set; }

        [Parameter]
        public List<User> QueueEligibleUsers { get; set; }

        [CascadingParameter]
        public MudDialogInstance MudDialog { get; set; }

        private string SearchText { get; set; }
        private HashSet<User> SelectedUsers { get; set; } = new HashSet<User>();

        private void OnClickHandler(string button)
        {
            if (button == "Assign")
            {
                MudDialog.Close(DialogResult.Ok<HashSet<User>>(SelectedUsers));
            }
            if (button == "Cancel")
            {
                SelectedUsers.Clear();
                MudDialog.Cancel();
            }
        }

        private void CheckboxClicked(User item, bool checkedValue)
        {
            if (checkedValue)
            {
                if (!SelectedUsers.Contains(item))
                {
                    SelectedUsers.Add(item);
                }
            }
            else
            {
                if (SelectedUsers.Contains(item))
                {
                    SelectedUsers.Remove(item);
                }
            }
        }
    }
}