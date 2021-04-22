using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using PbxHub.Common;
using PbxHub.Admin.Components.PopUpBoxes;

namespace PbxHub.Admin.Components.Users
{
    public partial class UserList
    {
        [Parameter]
        public IEnumerable<User> Users { get; set; } = new List<User>();

        [Parameter]
        public EventCallback<int> OnDeleteUser { get; set; }

        protected User SelectedUser { get; set; }

        protected ConfirmMessageBox DeleteConfirmation { get; set; }

        protected async Task OnDeleteHandler(User user)
        {
            SelectedUser = user;
            DeleteConfirmation.Show();            
        }

        protected async Task ConfirmDelete(bool deleteConfirmed)
        {
            if (deleteConfirmed)
            {
                await OnDeleteUser.InvokeAsync(SelectedUser.userId);
            }
        }
    }
}
