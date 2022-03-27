using System.Collections.Generic;
using System.Linq;
using PbxHubApi.Common.SharedModels;

namespace PbxHubApi.Helpers
{
    public static class ListUtilities
    {
        public static List<T> SlicePage<T>(this List<T> listItems, ListParameters listParameters)
            => listParameters.PageSize > 0
                ? listItems
                    .Skip((listParameters.PageNumber - 1) * listParameters.PageSize)
                    .Take(listParameters.PageSize)
                    .ToList()
                : listItems;
    }
}