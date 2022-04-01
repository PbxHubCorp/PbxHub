namespace PbxHub.Shared
{
    public class ListParameters
    {
        protected virtual int MaxPageSize { get; set; } = 100;
    
        public virtual int PageNumber { get; set; } = 1;
        
        protected virtual int PageSizeDefault { get; set; } = 10;
        
        public int PageSize
        {
            get => PageSizeDefault;
            set => PageSizeDefault = (value > MaxPageSize) ? MaxPageSize : value;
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