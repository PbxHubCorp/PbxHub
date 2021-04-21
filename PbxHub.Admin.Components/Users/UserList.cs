using System.Collections.Generic;
using Microsoft.AspNetCore.Components;
using PbxHub.Common;

namespace PbxHub.Admin.Components.Users
{
    public partial class UserList
    {
        [Parameter]
        public IEnumerable<User> Users { get; set; } = new List<User>();
    }
}
