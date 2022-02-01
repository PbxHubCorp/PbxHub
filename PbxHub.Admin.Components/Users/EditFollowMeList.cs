using Microsoft.AspNetCore.Components;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PbxHub.Common.Users;
using PbxHub.Common.ToolTip;

namespace PbxHub.Admin.Components.Users
{
    public partial class EditFollowMeList
    {
        [Parameter]
        public List<FollowMe> FollowMes { get; set; }

        [Parameter]
        public EventCallback<FollowMe> OnAddFollowMe { get; set; }

        [Parameter]
        public EventCallback<FollowMe> OnDeleteFollowMe { get; set; }

        [Parameter]
        public List<ToolTip> ToolTips { get; set; }

        private List<FollowMe> FilteredFollowMes { get; set; }
        private string DialString { get; set; }

        private string GetToolTip(string name)
        {
            if (ToolTips == null)
            {
                return string.Empty;
            }

            var tooltip = ToolTips.Find(x => x.name.ToLower() == name.ToLower());

            if (tooltip == null)
            {
                return string.Empty;
            }
            else
            {
                return tooltip.description;
            }
        }

        protected override void OnParametersSet()
        {
            FilteredFollowMes = FollowMes;
            base.OnParametersSet();
        }

        private async Task OnAddHandler()
        {
            if (DialString != null && string.IsNullOrEmpty(DialString) == false)
            {
                var followMe = new FollowMe
                {
                    dialString = DialString
                };
                await OnAddFollowMe.InvokeAsync(followMe);
            }
        }

        private async Task OnDeleteHandler(FollowMe followMe)
        {
            await OnDeleteFollowMe.InvokeAsync(followMe);
        }

        private void OnSearchHandler(string searchText)
        {
            if (searchText != null && searchText.Length > 0)
            {
                FilteredFollowMes = FollowMes.Where(fm => fm.dialString.ToLower().Contains(searchText.ToLower())).ToList();
            }
            else
            {
                FilteredFollowMes = FollowMes;
            }
        }
    }
}
