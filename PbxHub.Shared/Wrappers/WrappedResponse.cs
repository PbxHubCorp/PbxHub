using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PbxHub.Shared.Wrappers
{
    public class WrappedResponse
    {
        public int StatusCode { get; set; }
        public string Message { get; set; }

        public WrappedResponse(int statusCode, string message = null)
        {
            StatusCode = statusCode;
            Message = message;
        }

        public static WrappedResponse Success(string message = null)
            => new(HttpStatusCode.Status200OK, message);

        public static WrappedResponse Failed(int errorCode, string error = null)
            => new(errorCode, error);
    }

    public class WrappedResponse<T> : WrappedResponse
    {
        public T Data { get; set; }

        public WrappedResponse(T data, int statusCode, string message = null) : base(statusCode, message)
        {
            Data = data;
            StatusCode = statusCode;            
            Message = message;
        }

        public static WrappedResponse<T> Success(T data, string message = null)
            => new(data, HttpStatusCode.Status200OK, message);

        public static WrappedResponse<T> Failed(T data, int errorCode, string error)
            => new(data, errorCode, error);
    }
}
