using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using PbxHub.Common;

namespace PbxHub.Admin.Components.Users
{
    public partial class UserEdit : ComponentBase
    {
        [Parameter]
        public User UserModel { get; set; }

        protected override Task OnInitializedAsync()
        {
            return base.OnInitializedAsync();
        }


        private void OnClickHandler(string button)
        {
        }
    }
}
