using System.Collections.Generic;

namespace PbxHubApi.Wrappers
{
    public class PagedList<T>
    {
        public List<T> Items { get; set; }
        public int TotalItems { get; set; }
    }
}