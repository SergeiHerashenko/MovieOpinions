using Authorization.Domain.UnitTests.TestSupport;
using Authorization.Domain.Users.DomainEvents.ResetPassword;

namespace Authorization.Domain.UnitTests.Users.DomainEvents.ResetPassword
{
    /// <summary>
    /// Перевіряє дані повідомлення та збереження часу операції.
    ///
    /// (Checks the message payload and preservation of the operation timestamp.)
    /// </summary>
    public class UserResetPasswordRequestEventTests
    {
        [Theory]
        [InlineData(-5)]
        [InlineData(0)]
        [InlineData(2)]
        public void Constructor_ValidPayload_PreservesEveryArgumentAndTimestampOffset(int offset)
        {
            var data = new EventTestData();
            var occurredOn = DomainTestData.Time.AddMinutes(5).ToOffset(TimeSpan.FromHours(offset));
            var argument0 = data.PasswordReset.Id;
            var argument1 = data.User.Id;
            var argument2 = data.User.Login;
            var argument3 = occurredOn;

            var message = new UserResetPasswordRequestEvent(argument0, argument1, argument2, argument3);

            Assert.Same(argument0, message.UserPasswordResetId);
            Assert.Same(argument1, message.UserId);
            Assert.Same(argument2, message.Login);
            Assert.Equal(occurredOn, message.OccurredOn);
            Assert.Equal(occurredOn.Offset, message.OccurredOn.Offset);
        }
    }
}
