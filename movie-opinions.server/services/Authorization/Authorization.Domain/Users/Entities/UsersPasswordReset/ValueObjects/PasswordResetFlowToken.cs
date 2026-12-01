using Authorization.Domain.Common.ValueObjects;
using Authorization.Domain.Results;
using Authorization.Domain.Users.Entities.UsersPasswordReset.Errors;

namespace Authorization.Domain.Users.Entities.UsersPasswordReset.ValueObjects
{
    public sealed class PasswordResetFlowToken : FlowToken
    {
        private PasswordResetFlowToken(string value)
            : base(value) { }

        #region Creation
        internal static PasswordResetFlowToken Create()
        {
            return new PasswordResetFlowToken(GenerateValue());
        }
        #endregion

        #region Parse
        public static Result<PasswordResetFlowToken> Parse(string rawPasswordResetFlowToken)
        {
            if (string.IsNullOrWhiteSpace(rawPasswordResetFlowToken))
            {
                return Result<PasswordResetFlowToken>.Failure(
                    PasswordResetFlowTokenErrors.Empty<PasswordResetFlowToken>()
                );
            }

            if (!HasExpectedLength(rawPasswordResetFlowToken))
            {
                return Result<PasswordResetFlowToken>.Failure(
                    PasswordResetFlowTokenErrors.InvalidLength<PasswordResetFlowToken>(
                        rawPasswordResetFlowToken.Length,
                        ExpectedEncodedLength
                    )
                );
            }

            if (!HasValidFormat(rawPasswordResetFlowToken))
            {
                return Result<PasswordResetFlowToken>.Failure(
                    PasswordResetFlowTokenErrors.InvalidFormat<PasswordResetFlowToken>()
                );
            }

            return Result<PasswordResetFlowToken>.Success(
                new PasswordResetFlowToken(rawPasswordResetFlowToken)
            );
        }
        #endregion
    }
}
