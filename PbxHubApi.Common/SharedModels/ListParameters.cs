namespace PbxHubApi.Common.SharedModels
{
    public class ListParameters
    {
        protected virtual int _maxPageSize { get; set; } = 100;
    
        public virtual int PageNumber { get; set; } = 1;
        
        protected virtual int _pageSize { get; set; } = 10;
        
        public int PageSize
        {
            get => _pageSize;
            set => _pageSize = (value > _maxPageSize) ? _maxPageSize : value;
        }
        
        public string SearchText { get; set; }

        private const int IndeterminatePageSize = 0;

        public static ListParameters Indeterminate()
            => new ListParameters
            {
                PageSize = IndeterminatePageSize
            };
    }
}