namespace PbxHubApi.Wrappers
{
    public class Response<T>
    {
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

        public static Response<T> Success(T data, string message = null) => new(data, message);

        public static Response<T> Failed(string error) => new()
        {
            Data = default,
            Succeeded = false,
            Error = error,
            Message = null
        };
    }
}
