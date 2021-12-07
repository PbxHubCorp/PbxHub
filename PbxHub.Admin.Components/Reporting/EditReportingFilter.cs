using Microsoft.AspNetCore.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MudBlazor;
using PbxHub.Common.Reporting;
using PbxHub.Common.ToolTip;

namespace PbxHub.Admin.Components.Reporting
{
    public partial class EditReportingFilter
    {
        [Parameter]
        public Filter Filter { get; set; }

        [Parameter]
        public List<ToolTip> ToolTips { get; set; } = new List<ToolTip>();

        private MudForm form { get; set; }
        private bool ValidSuccess { get; set; }
        private string FilterName { get; set; }
        private string TypeValue { get; set; }

        protected override void OnParametersSet()
        {
            if (Filter != null)
            {
                FilterName = Filter.filterName;
                TypeValue = Filter.typeStr;
            }            
        }

        public bool Validate()
        {
            form.Validate();
            return ValidSuccess;
        }

        public Filter OnSubmit()
        {
            if (Filter == null)
            {
                Filter = new Filter();
            }

            Filter.filterName = FilterName;
            Filter.typeStr = TypeValue;

            return Filter;
        }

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
    }
}
