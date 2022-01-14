using Microsoft.AspNetCore.Components;
using System.Collections.Generic;
using System.Linq;
using PbxHub.Common.Shared;

namespace PbxHub.Admin.Components.Shared
{
    public partial class DidList
    {
        [Parameter]
        public List<Did> Dids { get; set; }

        private List<Did> FilteredDids { get; set; }

        protected override void OnParametersSet()
        {
            FilteredDids = Dids;
            base.OnParametersSet();
        }

        private void OnSearchHandler(string searchText)
        {
            if (searchText != null && searchText.Length > 0)
            {
                FilteredDids = Dids.Where(did => did.phoneNumber.ToString().ToLower().Contains(searchText.ToLower())).ToList();
            }
            else
            {
                FilteredDids = Dids;
            }
        }
    }
}
