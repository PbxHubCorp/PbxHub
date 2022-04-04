using System.Collections.Generic;

namespace PbxHub.Shared.Wrappers
{
    public class PagedList<T>
    {
        public List<T> Items { get; set; }
        public int TotalItems { get; set; }
    }
}