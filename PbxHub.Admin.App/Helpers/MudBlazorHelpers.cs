using MudBlazor;
using PbxHub.Common.Shared;

namespace PbxHub.Admin.App.Helpers
{
    public static class MudBlazorHelpers
    {
        public static ListParameters ToBaseListParameters(this TableState state, string searchText)
            => new()
            {
                PageNumber = state.Page + 1,
                PageSize = state.PageSize,
                SearchTerm = searchText
            };
    }
}