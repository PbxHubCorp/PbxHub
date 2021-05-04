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
        public List<User> Users { get; set; }

        [Parameter]
        public string SearchText { get; set; }

        [Parameter]
        public EventCallback<int> OnDeleteUser { get; set; }
        
        public static Dictionary<string, string> HEADER_TABLE_USER = new Dictionary<string, string>()
        {
            { "fullName", "Name" }, 
            { "licenseType", "License Type" }, 
            { "email", "Email" }, 
            { "DidListStr", "DID" }, 
            { "extension", "Extension" }, 
            { "recordCalls", "Call Recording" }
        };

        protected int UserId { get; set; }

        protected ConfirmMessageBox DeleteConfirmation { get; set; }

        protected void OnDeleteHandler(int userId)
        {
            UserId = userId;
            DeleteConfirmation.Show();
        }

        protected async Task ConfirmDelete(bool deleteConfirmed)
        {
            if (deleteConfirmed)
            {
                await OnDeleteUser.InvokeAsync(UserId);
            }
        }
    }
}
