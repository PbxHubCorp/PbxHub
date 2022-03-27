using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using JsonSerializer = Newtonsoft.Json.JsonSerializer;

namespace PbxHub.Admin.App.Wrapped
{
    public class Response<T> : Response
    {
        public T Data { get; set; }
    }

    public class Response
    {
        public bool Succeeded { get; set; }
        public string Message { get; set; }
        public string Error { get; set; }
    }
}
