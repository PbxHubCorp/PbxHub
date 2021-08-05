using PbxHubApi.Models.PbxModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PbxHubApi.Wrapped
{
    public class Response<T>
    {
        private string v;

        public T Data { get; set; }
        public bool Succeeded { get; set; }
        public string Error { get; set; }
        public string Message { get; set; }

        public Response()
        {
        }

        public Response(T data, string message = null)
        {
            Succeeded = true;
            Message = message;
            Error = string.Empty;
            Data = data;
        }
    }
}
