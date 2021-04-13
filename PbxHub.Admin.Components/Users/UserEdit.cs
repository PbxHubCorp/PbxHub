using System.Collections.Generic;
using Microsoft.AspNetCore.Components;
using PbxHub.Common;

namespace PbxHub.Admin.Components.Users
{
    public partial class UserEdit : ComponentBase
    {
        [Parameter]
        public User UserModel { get; set; }

        private void OnClickHandler(string button)
        {
        }
    }
}
