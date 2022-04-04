using System.Collections.Generic;
using PbxHub.Shared;

namespace PbxHub.Admin.App.Extensions
{
    public static class ListParameterExtensions
    {
        public static Dictionary<string, string> ToQueryParameters(this ListParameters listParameters)
            => new()
            {
                ["pageNumber"] = listParameters.PageNumber.ToString(),
                ["pageSize"] = listParameters.PageSize.ToString(),
                ["searchText"] = listParameters.SearchText
            };
    }
}