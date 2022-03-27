namespace PbxHubApi.Filters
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
