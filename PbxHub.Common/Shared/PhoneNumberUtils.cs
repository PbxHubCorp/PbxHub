using System.Text.RegularExpressions;

namespace PbxHub.Common.Shared
{
    public static class PhoneNumberUtils
    {
        private const string _countryCode = @"(?:[\+]?\s?)1"; //US and Canada currently
        private const string _separator = @"(?:\s?[-\.]?\s?)";
        private const string _areaCode = @"(?:\(?)(?<AreaCode>\d{3})(?:\)?)";
        private const string _prefix = @"(?<Prefix>\d{3})";
        private const string _lineNumber = @"(?<LineNumber>\d{4})";

        public static string PhoneNumberPattern => $"^{_countryCode}{_separator}{_areaCode}{_separator}{_prefix}{_separator}{_lineNumber}$";

        public static bool IsValid(string phoneNumber)
            => Regex.IsMatch(phoneNumber.Trim(), PhoneNumberPattern);
    }
}