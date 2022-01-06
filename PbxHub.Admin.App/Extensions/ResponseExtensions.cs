using PbxHub.Admin.App.Exceptions;
using PbxHub.Admin.App.Wrapped;

namespace PbxHub.Admin.App.Extensions
{
    public static class ResponseExtensions
    {
        public static T UnWrap<T>(this Response<T> response)
        {
            return response.Succeeded
                ? response.Data
                : throw new ResponseException(response.Error);
        }
    }
}
