using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
