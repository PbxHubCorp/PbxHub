using System;
using System.Collections.Generic;
using System.Linq;
using FluentValidation;

namespace PbxHub.Common.Shared.Validation
{
    public class FluentValueValidator<T> : AbstractValidator<T>
    {
        public bool IsValid { get; private set; }

        public FluentValueValidator(Action<IRuleBuilderInitial<T, T>> rule)
        {
            rule(RuleFor(x => x));
        }

        private IEnumerable<string> ValidateValue(T arg)
        {
            var result = Validate(arg);
            IsValid = result.IsValid;
            return result.IsValid ? Array.Empty<string>() : result.Errors.Select(e => e.ErrorMessage);
        }

        protected override void EnsureInstanceNotNull(object instanceToValidate)
        {
            if (instanceToValidate == null) return;
            base.EnsureInstanceNotNull(instanceToValidate);
        }

        public Func<T, IEnumerable<string>> Validation => ValidateValue;
    }
}