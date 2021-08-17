namespace PbxHub.Admin.App.Wrapped
{
    public class Response<T>
    {
        public T Data { get; set; }
        public bool Succeeded { get; set; }
        public string Message { get; set; }
        public string Error { get; set; }
    }
}
