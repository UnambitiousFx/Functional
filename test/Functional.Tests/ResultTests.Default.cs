using System.Reflection;
using UnambitiousFx.Functional.Failures;
using UnambitiousFx.Functional.xunit;

namespace UnambitiousFx.Functional.Tests;

public sealed class ResultDefaultTests
{
    private const string UninitializedMessage = "Result was used uninitialized (default value).";

    #region Result

    [Fact]
    public void TryGetFailure_WithDefaultResult_ReturnsUninitializedFailure()
    {
        // Arrange (Given)
        var result = default(Result);

        // Act (When)
        var isFailure = result.TryGetFailure(out var failure);

        // Assert (Then)
        Assert.True(isFailure);
        AssertUninitialized(failure);
        result.ShouldBe()
              .Failure()
              .AndMessage(UninitializedMessage);
    }

    [Fact]
    public void Deconstruct_WithDefaultResult_ReturnsUninitializedFailure()
    {
        // Arrange (Given)
        var result = default(Result);

        // Act (When)
        result.Deconstruct(out var failure);

        // Assert (Then)
        AssertUninitialized(failure);
    }

    [Fact]
    public void FailureCallbacks_WithDefaultResult_ReceiveUninitializedFailure()
    {
        // Arrange (Given)
        var result   = default(Result);
        var received = new List<Failure>();

        // Act (When)
        result.Match(() => { }, received.Add);
        result.Switch(() => { }, received.Add);
        result.IfFailure(received.Add);
        received.Add(result.Match(() => new Failure("success"), f => f));

        // Assert (Then)
        Assert.Equal(4, received.Count);
        Assert.All(received, AssertUninitialized);
    }

    [Fact]
    public void TextViews_WithDefaultResult_NameTheProblem()
    {
        // Arrange (Given)
        var result = default(Result);

        // Act (When) & Assert (Then)
        Assert.Contains(UninitializedMessage, result.ToString());
        Assert.Contains(UninitializedMessage, GetDebuggerDisplay(result));
    }

    [Fact]
    public void WithMetadata_WithDefaultResult_KeepsUninitializedFailure()
    {
        // Arrange (Given)
        var result = default(Result);

        // Act (When)
        var withMetadata = result.WithMetadata("key", "value");

        // Assert (Then)
        Assert.Empty(result.Metadata);
        Assert.Equal("value", withMetadata.Metadata["key"]);
        withMetadata.ShouldBe()
                    .Failure()
                    .AndMessage(UninitializedMessage);
    }

    [Fact]
    public void FailureAccessors_WithSuccessResult_ReturnNull()
    {
        // Arrange (Given)
        var result = Result.Success();

        // Act (When)
        var isFailure = result.TryGetFailure(out var failure);
        result.Deconstruct(out var deconstructed);

        // Assert (Then)
        Assert.False(isFailure);
        Assert.Null(failure);
        Assert.Null(deconstructed);
    }

    #endregion

    #region Result<TValue>

    [Fact]
    public void TryGetFailure_WithDefaultGenericResult_ReturnsUninitializedFailure()
    {
        // Arrange (Given)
        var result = default(Result<int>);

        // Act (When)
        var isFailure = result.TryGetFailure(out var failure);

        // Assert (Then)
        Assert.True(isFailure);
        AssertUninitialized(failure);
        result.ShouldBe()
              .Failure()
              .AndMessage(UninitializedMessage);
    }

    [Fact]
    public void TryGet_WithDefaultGenericResult_ReturnsUninitializedFailure()
    {
        // Arrange (Given)
        var result = default(Result<int>);

        // Act (When)
        var isSuccess = result.TryGet(out _, out var failure);

        // Assert (Then)
        Assert.False(isSuccess);
        AssertUninitialized(failure);
    }

    [Fact]
    public void Deconstruct_WithDefaultGenericResult_ReturnsUninitializedFailure()
    {
        // Arrange (Given)
        var result = default(Result<int>);

        // Act (When)
        var (_, failure) = result;

        // Assert (Then)
        AssertUninitialized(failure);
    }

    [Fact]
    public void FailureCallbacks_WithDefaultGenericResult_ReceiveUninitializedFailure()
    {
        // Arrange (Given)
        var result   = default(Result<int>);
        var received = new List<Failure>();

        // Act (When)
        result.Match(() => { }, received.Add);
        result.Match(_ => { }, received.Add);
        result.Switch(() => { }, received.Add);
        result.Switch(_ => { }, received.Add);
        result.IfFailure(received.Add);
        received.Add(result.Match(() => new Failure("success"), f => f));
        received.Add(result.Match(_ => new Failure("success"), f => f));

        // Assert (Then)
        Assert.Equal(7, received.Count);
        Assert.All(received, AssertUninitialized);
    }

    [Fact]
    public void TextViews_WithDefaultGenericResult_NameTheProblem()
    {
        // Arrange (Given)
        var result = default(Result<int>);

        // Act (When) & Assert (Then)
        Assert.Contains(UninitializedMessage, result.ToString());
        Assert.Contains(UninitializedMessage, GetDebuggerDisplay(result));
    }

    [Fact]
    public void WithMetadata_WithDefaultGenericResult_KeepsUninitializedFailure()
    {
        // Arrange (Given)
        var result = default(Result<int>);

        // Act (When)
        var withMetadata = result.WithMetadata("key", "value");

        // Assert (Then)
        Assert.Empty(result.Metadata);
        Assert.Equal("value", withMetadata.Metadata["key"]);
        withMetadata.ShouldBe()
                    .Failure()
                    .AndMessage(UninitializedMessage);
    }

    [Fact]
    public void ToResult_WithDefaultGenericResult_CarriesUninitializedFailure()
    {
        // Arrange (Given)
        var result = default(Result<int>);

        // Act (When)
        var untyped = result.ToResult();

        // Assert (Then)
        untyped.ShouldBe()
               .Failure()
               .AndMessage(UninitializedMessage);
    }

    [Fact]
    public void Bind_WithDefaultGenericResult_PropagatesUninitializedFailure()
    {
        // Arrange (Given)
        var result = default(Result<int>);

        // Act (When)
        var bound = result.Bind(v => Result.Success(v.ToString()));

        // Assert (Then)
        bound.ShouldBe()
             .Failure()
             .AndMessage(UninitializedMessage);
    }

    [Fact]
    public async Task MatchAsync_WithDefaultGenericResult_PassesUninitializedFailure()
    {
        // Arrange (Given)
        var resultTask = ValueTask.FromResult(default(Result<int>));

        // Act (When)
        var message = await resultTask.Match(_ => "success", f => f.Message);

        // Assert (Then)
        Assert.Equal(UninitializedMessage, message);
    }

    [Fact]
    public void FailureAccessors_WithSuccessGenericResult_ReturnNull()
    {
        // Arrange (Given)
        var result = Result.Success(42);

        // Act (When)
        var isFailure = result.TryGetFailure(out var failure);
        var isSuccess = result.TryGet(out _, out var tryGetFailure);
        var (_, deconstructed) = result;

        // Assert (Then)
        Assert.False(isFailure);
        Assert.True(isSuccess);
        Assert.Null(failure);
        Assert.Null(tryGetFailure);
        Assert.Null(deconstructed);
    }

    #endregion

    private static void AssertUninitialized(Failure? failure)
    {
        Assert.NotNull(failure);
        Assert.Equal(FailureCodes.Failure,  failure.Code);
        Assert.Equal(UninitializedMessage, failure.Message);
    }

    private static string GetDebuggerDisplay<T>(T result)
        where T : struct
    {
        var property = typeof(T).GetProperty("DebuggerDisplay", BindingFlags.NonPublic | BindingFlags.Instance);
        return (string)property!.GetValue(result)!;
    }
}
