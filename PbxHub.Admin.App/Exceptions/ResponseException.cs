using System;

namespace PbxHub.Admin.App.Exceptions
{
    public class ResponseException : Exception
    {
        public ResponseException(string message) : base(message)
        {
        }
    }
}
