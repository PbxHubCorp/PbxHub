using Microsoft.AspNetCore.Components;
using PbxHub.Common;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PbxHub.Admin.Components.Queues
{
    public partial class QueueMemberAddDlg
    {
        [Parameter]
        public EventCallback<List<User>> OnAddQueueMembers { get; set; }

        [Parameter]
        public List<User> QueueEligibleMembers { get; set; }

        private bool ShowDialog { get; set; }
        private string SearchText { get; set; }
        private List<User> AddMembers { get; set; } = new List<User>();
        private static Dictionary<string, string> HEADER_TABLE_USER = new Dictionary<string, string>()
        {
            { "fullName", "Name" },
            { "extension", "Extension" }
        };

        public void Show()
        {
            ShowDialog = true;
            StateHasChanged();
        }

        public void Close()
        {
            ShowDialog = false;
            StateHasChanged();
        }

        private async Task OnClickHandler(string button)
        {
            if (button == "Assign")
            {
                ShowDialog = false;
                await OnAddQueueMembers.InvokeAsync(AddMembers);
                AddMembers.Clear();
            }

            if (button == "Cancel")
            {
                ShowDialog = false;
            }
        }

        private void CheckboxClicked(User item, bool checkedValue)
        {
            if (checkedValue)
            {
                if (!AddMembers.Contains(item))
                {
                    AddMembers.Add(item);
                }
            }
            else
            {
                if (AddMembers.Contains(item))
                {
                    AddMembers.Remove(item);
                }
            }
        }
    }
}
