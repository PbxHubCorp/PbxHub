using FluentValidation;
using FluentValidation.TestHelper;
using System;

namespace PbxHub.Admin.App.Helpers
{
    public class UriValidator : AbstractValidator<string>
    {
        public UriValidator()
        {
            RuleFor(x => x)
                .Must(uri => Uri.TryCreate(uri, UriKind.Absolute, out _))
                .When(x => !string.IsNullOrEmpty(x));
        }

        public static bool ValidateUri(string uri)
        {
            return new UriValidator()
                .TestValidate(uri)
                .IsValid;
        }

    }

}
