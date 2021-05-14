using Microsoft.AspNetCore.Components;

namespace PbxHub.Admin.Components.Dashboard
{
    public partial class DashboardItem
    {
        [Parameter]
        public string ItemText { get; set; }

        [Parameter]
        public string ItemValue { get; set; }

        [Parameter]
        public string ItemColor { get; set; }
    }
}
