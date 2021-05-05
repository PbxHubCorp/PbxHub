using Microsoft.AspNetCore.Components;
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

        private static Dictionary<string, string> HEADER_TABLE_USER = new Dictionary<string, string>()
        {
            { "fullName", "Name" },
            { "extension", "Extension" }
        };

        private bool ShowDialog { get; set; }
        private string SearchText { get; set; }
        private List<User> AddUsers { get; set; } = new List<User>();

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
                await OnAddQueueUsers.InvokeAsync(AddUsers);
                AddUsers.Clear();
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
                if (!AddUsers.Contains(item))
                {
                    AddUsers.Add(item);
                }
            }
            else
            {
                if (AddUsers.Contains(item))
                {
                    AddUsers.Remove(item);
                }
            }
        }
    }
}