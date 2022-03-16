using System.Collections.Generic;

namespace PbxHub.Admin.App.Wrapped
{
    public class PagedList<T>
    {
        public List<T> Items { get; set; }
        public int TotalItems { get; set; }
    }
}