using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PbxHubApi.Filter
{
    public class SearchFilter
    {
        public string SearchText { get; set; }

        public SearchFilter()
        {
            SearchText = string.Empty;
        }

        public SearchFilter(string searchText)
        {
            SearchText = searchText != null ? searchText : string.Empty;
        }
    }
}
