using FluentAssertions;
using TaskTracker.Domain.Common;
using Xunit;

namespace TaskTracker.UnitTests.Domain;

public class ResultTests
{
    [Fact]
    public void Success_ExposesValue_AndIsSuccessTrue()
    {
        var r = Result<int>.Success(42);

        r.IsSuccess.Should().BeTrue();
        r.IsFailure.Should().BeFalse();
        r.Value.Should().Be(42);
        r.Error.Should().BeNull();
    }

    [Fact]
    public void Failure_AccessingValue_Throws()
    {
        var r = Result<int>.Failure(Error.NotFound("X", "missing"));

        r.IsFailure.Should().BeTrue();
        var act = () => _ = r.Value;
        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void ImplicitConversion_FromValue_ProducesSuccess()
    {
        Result<string> r = "hello";

        r.IsSuccess.Should().BeTrue();
        r.Value.Should().Be("hello");
    }

    [Fact]
    public void ImplicitConversion_FromError_ProducesFailure()
    {
        Result<string> r = Error.Conflict("C", "conflict");

        r.IsFailure.Should().BeTrue();
        r.Error!.Value.Type.Should().Be(ErrorType.Conflict);
    }

    [Fact]
    public void NonGeneric_Success_AndFailure_BehaveAsExpected()
    {
        Result.Success().IsSuccess.Should().BeTrue();
        var fail = Result.Failure(Error.Validation("V", "v"));
        fail.IsFailure.Should().BeTrue();

        Result implicitFail = Error.Validation("V", "v");
        implicitFail.IsFailure.Should().BeTrue();
    }
}
