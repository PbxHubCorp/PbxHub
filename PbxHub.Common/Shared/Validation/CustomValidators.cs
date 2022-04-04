using FluentValidation;
using PbxHub.Shared;

namespace PbxHub.Common.Shared.Validation
{
    public static class CustomValidators
    {
        #region PhoneNumbers
    
        public static IRuleBuilderOptions<T, long> PhoneNumber<T>(this IRuleBuilder<T, long> ruleBuilder)
            => ruleBuilder
                .Must(arg => PhoneNumberUtils.IsValid(arg.ToString()))
                .WithMessage("Not a valid phone number.");

        public static IRuleBuilderOptions<T, long?> PhoneNumber<T>(this IRuleBuilder<T, long?> ruleBuilder)
            => ruleBuilder
                .Must(arg => PhoneNumberUtils.IsValid(arg.HasValue ? arg.ToString() : string.Empty))
                .WithMessage("Not a valid phone number.");

        public static IRuleBuilderOptions<T, string> PhoneNumber<T>(this IRuleBuilder<T, string> ruleBuilder)
            => ruleBuilder
                .Must(PhoneNumberUtils.IsValid)
                .WithMessage("Not a valid phone number.");

        #endregion
    }
}