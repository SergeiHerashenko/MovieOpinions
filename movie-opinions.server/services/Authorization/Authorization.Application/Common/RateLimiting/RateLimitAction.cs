namespace Authorization.Application.Common.RateLimiting
{
    public enum RateLimitAction
    {
        StartRegistration = 0,

        ResendRegistrationConfirmation = 1,

        ConfirmRegistration = 2,

        SignIn = 3,

        UpdatedRefrehToken = 4,
    }
}
