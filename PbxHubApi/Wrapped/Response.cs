using PbxHubApi.Models.PbxModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PbxHubApi.Wrapped
{
    public class Response<T>
    {
        private Client client;
        private string v;

        public T Data { get; set; }
        public bool Succeeded { get; set; }
        public string Error { get; set; }
        public string Message { get; set; }

        public Response(string error)
        {
            Succeeded = false;
            Error = error;
            Message = string.Empty;
        }

        public Response(T data, string message)
        {
            Succeeded = true;
            Message = message;
            Error = string.Empty;
            Data = data;
        }

        public Response(Client client, string v)
        {
            this.client = client;
            this.v = v;
        }
    }
}
