using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using PbxHub.Admin.App.Wrapped;

namespace PbxHub.Admin.App.Extensions
{
    public static class ResponseExtensions
    {
        public static Task<Response> ToResponse(this Task<HttpResponseMessage> taskHttpResponseMessage)
            => Deserialize<Response>(taskHttpResponseMessage);

        public static Task<Response<T>> ToResponse<T>(this Task<HttpResponseMessage> taskHttpResponseMessage)
            => Deserialize<Response<T>>(taskHttpResponseMessage);

        private static async Task<T> Deserialize<T>(this Task<HttpResponseMessage> taskHttpResponseMessage)
        {
            var httpResponseMessage = await taskHttpResponseMessage;
            var responseString = await httpResponseMessage.Content.ReadAsStringAsync();
            var obj = JsonSerializer.Deserialize<T>(responseString, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                ReferenceHandler = ReferenceHandler.Preserve
            });
            return obj;
        }
    }
}