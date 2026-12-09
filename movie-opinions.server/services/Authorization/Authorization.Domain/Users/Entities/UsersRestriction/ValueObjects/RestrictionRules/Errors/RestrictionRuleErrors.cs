using Authorization.Domain.Common.Errors;
using Authorization.Domain.Common.Errors.Enums;

namespace Authorization.Domain.Users.Entities.UsersRestriction.ValueObjects.RestrictionRules.Errors
{
    public static class RestrictionRuleErrors
    {
        public static Error EmptyRestrictionName<TType>()
            => new(
                DomainErrorCodes.RestrictionRule.EmptyNameRestriction,
                $"Restriction rule validation failed for type '{typeof(TType).Name}': " +
                "the rule name is empty or missing.",
                ErrorType.Validation
            );

        public static Error InvalidDuration<TType>(int actualDurationMinutes)
            => new(
                DomainErrorCodes.RestrictionRule.InvalidNumberMinutes,
                $"Restriction rule validation failed for type '{typeof(TType).Name}': " +
                "duration must be greater than zero minutes, but the actual value is " +
                $"{actualDurationMinutes}.",
                ErrorType.Validation
            );
    }
}
