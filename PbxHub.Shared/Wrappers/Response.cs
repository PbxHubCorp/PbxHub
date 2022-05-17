namespace PbxHub.Shared.Wrappers
{
    public class Response
    {
        public bool Succeeded { get; set; }
        public string Message { get; set; }
        public string Error { get; set; }
        

        public Response(string message = null)
        {
            Succeeded = true;
            Message = message;
            Error = string.Empty;
        }
        public static Response Success(string message = null) => new(message);

        public static Response Failed(string error) => new()
        {
            Succeeded = false,
            Error = error,
            Message = null
        };
    }

    public class Response<T> : Response
    {
        public T Data { get; set; }
        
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

        public static Response<T> Success(T data, string message = null) => new(data, message);

        public new static Response<T> Failed(string error) => new()
        {
            Data = default,
            Succeeded = false,
            Error = error,
            Message = null
        };

        public static Response<T> Failed(T data, string error) => new (data, error)
        {
            Data = data,
            Succeeded = false,
            Error = error,
            Message = null
        };
    }
}