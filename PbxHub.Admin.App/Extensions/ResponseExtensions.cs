using PbxHub.Admin.App.Exceptions;
using PbxHub.Admin.App.Wrapped;

namespace PbxHub.Admin.App.Extensions
{
    public static class ResponseExtensions
    {
        /// <summary>
        /// Unwraps response if succeeded and returns T. Throws exception on Error
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="response"></param>
        /// <returns><see cref="T"/></returns>
        /// <exception cref="ResponseException"></exception>
        public static T UnWrap<T>(this Response<T> response)
        {
            return response.Succeeded
                ? response.Data
                : throw new ResponseException(response.Error);
        }
    }
}
