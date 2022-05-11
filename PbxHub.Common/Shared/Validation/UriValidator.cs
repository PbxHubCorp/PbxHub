using System;
using FluentValidation;

namespace PbxHub.Common.Shared.Validation;

public class UriValidator : AbstractValidator<string>
{
    public UriValidator()
    {
        RuleFor(x => x)
            .Must(uri => Uri.TryCreate(uri, UriKind.Absolute, out _))
            .When(x => !string.IsNullOrEmpty(x))
            .WithMessage("Not a valid Uri");
    }
}