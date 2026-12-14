using Authorization.Domain.Common.Exceptions;
using Authorization.Domain.Common.Exceptions.Enums;
using Authorization.Domain.Common.Exceptions.Interfaces;

namespace Authorization.Domain.UnitTests.Common.Exceptions
{
    /// <summary>
    /// Перевіряє аргументи базового винятку та ізоляцію діагностичного контексту.
    ///
    /// (Checks base exception arguments and diagnostic context isolation.)
    /// </summary>
    public class BaseExceptionTests
    {
        #region Test doubles
        private sealed record TestCode(string Code) : IExceptionCode;

        private sealed class TestException : BaseException<TestCode>
        {
            public TestException(
                TestCode code,
                ExceptionType type = ExceptionType.DataInconsistency,
                string message = "Diagnostic message",
                IReadOnlyDictionary<string, object>? context = null,
                Exception? inner = null)
                : base(code, type, message, context, inner)
            {
            }
        }
        #endregion

        #region Constructor
        [Theory]
        [InlineData(ExceptionType.DataInconsistency)]
        [InlineData(ExceptionType.InvalidOperation)]
        [InlineData(ExceptionType.InvariantViolation)]
        public void Constructor_ValidArguments_PreservesCodeCategoryAndMessage(ExceptionType type)
        {
            var code = new TestCode("TEST.CODE");
            var inner = new InvalidOperationException("Cause");

            var exception = new TestException(code, type, "Message", inner: inner);

            Assert.Same(code, exception.ExceptionCode);

            Assert.Equal(type, exception.ExceptionType);
            Assert.Equal("Message", exception.Message);

            Assert.Same(inner, exception.InnerException);
        }

        [Fact]
        public void Constructor_NullCode_ThrowsArgumentNullException()
        {
            var exception = Assert.Throws<ArgumentNullException>(() => new TestException(null!));

            Assert.Equal("exceptionCode", exception.ParamName);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData("\t\r\n")]
        public void Constructor_BlankCodeValue_ThrowsArgumentException(string? value)
        {
            var exception = Assert.Throws<ArgumentException>(() => new TestException(new TestCode(value!)));

            Assert.Equal("exceptionCode", exception.ParamName);
        }

        [Fact]
        public void Constructor_NullMessage_ThrowsArgumentNullException()
        {
            var exception = Assert.Throws<ArgumentNullException>(() =>
                new TestException(new TestCode("TEST.CODE"), message: null!));

            Assert.Equal("message", exception.ParamName);
        }

        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData("\t\r\n")]
        public void Constructor_BlankMessage_ThrowsArgumentException(string message)
        {
            var exception = Assert.Throws<ArgumentException>(() =>
                new TestException(new TestCode("TEST.CODE"), message: message));

            Assert.Equal("message", exception.ParamName);
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(999)]
        [InlineData(int.MaxValue)]
        public void Constructor_UndefinedCategory_ThrowsArgumentOutOfRangeException(int value)
        {
            var exception = Assert.Throws<ArgumentOutOfRangeException>(() =>
                new TestException(new TestCode("TEST.CODE"), (ExceptionType)value));

            Assert.Equal("exceptionType", exception.ParamName);
            Assert.Equal((ExceptionType)value, exception.ActualValue);
        }
        #endregion

        #region Context isolation
        [Fact]
        public void Constructor_NullContext_CreatesIndependentEmptyContexts()
        {
            var first = new TestException(new TestCode("FIRST"));
            var second = new TestException(new TestCode("SECOND"));

            Assert.Empty(first.Context);
            Assert.Empty(second.Context);

            Assert.NotSame(first.Context, second.Context);

            Assert.Null(first.InnerException);
        }

        [Fact]
        public void Constructor_MutableSource_CopiesDictionaryEntries()
        {
            var source = new Dictionary<string, object> { ["Id"] = 1 };
            var exception = new TestException(new TestCode("TEST"), context: source);
            source["Id"] = 2;
            source["Other"] = 3;

            Assert.NotSame(source, exception.Context);

            Assert.Equal(1, exception.Context["Id"]);

            Assert.False(exception.Context.ContainsKey("Other"));
        }

        [Fact]
        public void Context_DictionaryInterface_RejectsMutation()
        {
            var source = new Dictionary<string, object> { ["Id"] = 1 };
            var exception = new TestException(new TestCode("TEST"), context: source);
            var dictionary = Assert.IsAssignableFrom<IDictionary<string, object>>(exception.Context);

            Assert.Throws<NotSupportedException>(() => dictionary.Add("Other", 2));
            Assert.Throws<NotSupportedException>(() => dictionary["Id"] = 2);
            Assert.Throws<NotSupportedException>(() => dictionary.Remove("Id"));
            Assert.Throws<NotSupportedException>(() => dictionary.Clear());

            Assert.Equal(1, exception.Context["Id"]);
        }

        [Fact]
        public void Constructor_MutableContextValue_PreservesShallowCopyContract()
        {
            // Копіюються записи словника; вкладені об'єкти залишаються спільними.
            // Dictionary entries are copied; nested objects remain shared.
            var value = new List<int> { 1 };
            var source = new Dictionary<string, object> { ["Items"] = value };
            var exception = new TestException(new TestCode("TEST"), context: source);

            value.Add(2);

            Assert.Same(value, exception.Context["Items"]);
            Assert.Equal(new[] { 1, 2 }, Assert.IsType<List<int>>(exception.Context["Items"]));
        }
        #endregion
    }
}
