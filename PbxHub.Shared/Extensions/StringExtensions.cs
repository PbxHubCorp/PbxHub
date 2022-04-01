using System;

namespace PbxHub.Shared.Extensions
{
    public static class StringExtensions
    {
        public static string WithMaxLength(this string strValue, int maxLength) 
            => strValue?.Substring(0, Math.Min(strValue.Length, maxLength));
    }
}
