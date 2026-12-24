using UnambitiousFx.Functional.Failures;
using UnambitiousFx.Functional.xunit;

namespace UnambitiousFx.Functional.Tests;

public sealed class MaybeAsyncExtensionsMatchTests {
    [Fact]
    public async Task ValueTaskMaybe_Match_WithSome_ReturnsSomeResult() {
        // Arrange (Given)
        var maybe = ValueTask.FromResult(Maybe.Some(42));

        // Act (When)
        var result = await maybe.Match(
                         x => x * 2,
                         () => 0);

        // Assert (Then)
        Assert.Equal(84, result);
    }

    [Fact]
    public async Task ValueTaskMaybe_Match_WithNone_ReturnsNoneResult() {
        // Arrange (Given)
        var maybe = ValueTask.FromResult(Maybe.None<int>());

        // Act (When)
        var result = await maybe.Match(
                         x => x * 2,
                         () => 0);

        // Assert (Then)
        Assert.Equal(0, result);
    }

    [Fact]
    public async Task ValueTaskMaybe_Match_WithAsyncFunctions_ReturnsSomeResult() {
        // Arrange (Given)
        var maybe = ValueTask.FromResult(Maybe.Some(42));

        // Act (When)
        var result = await maybe.Match(
                         async x => {
                             await Task.Delay(1);
                             return x * 2;
                         },
                         async () => {
                             await Task.Delay(1);
                             return 0;
                         });

        // Assert (Then)
        Assert.Equal(84, result);
    }

    [Fact]
    public async Task TaskMaybe_Match_WithSyncFunctions_MatchesSome() {
        // Arrange (Given)
        var maybe = ValueTask.FromResult(Maybe.Some(42));

        // Act (When)
        var result = await maybe.Match(
                         some: x => x * 2,
                         none: () => 0
                     );

        // Assert (Then)
        Assert.Equal(84, result);
    }

    [Fact]
    public async Task TaskMaybe_Match_WithSyncFunctions_MatchesNone() {
        // Arrange (Given)
        var maybe = ValueTask.FromResult(Maybe.None<int>());

        // Act (When)
        var result = await maybe.Match(
                         some: x => x * 2,
                         none: () => -1
                     );

        // Assert (Then)
        Assert.Equal(-1, result);
    }

    [Fact]
    public async Task TaskMaybe_Match_WithAsyncFunctions_MatchesSome() {
        // Arrange (Given)
        var maybe = ValueTask.FromResult(Maybe.Some(42));

        // Act (When)
        var result = await maybe.Match(
                         some: async x => {
                             await Task.Delay(1);
                             return x * 2;
                         },
                         none: async () => {
                             await Task.Delay(1);
                             return 0;
                         }
                     );

        // Assert (Then)
        Assert.Equal(84, result);
    }

    [Fact]
    public async Task TaskMaybe_Match_WithAsyncFunctions_MatchesNone() {
        // Arrange (Given)
        var maybe = ValueTask.FromResult(Maybe.None<int>());

        // Act (When)
        var result = await maybe.Match(
                         some: async x => {
                             await Task.Delay(1);
                             return x * 2;
                         },
                         none: async () => {
                             await Task.Delay(1);
                             return -1;
                         }
                     );

        // Assert (Then)
        Assert.Equal(-1, result);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task ValueTaskMaybe_Match_WithTaskBranches_CompletesAfterBranch(bool isSome) {
        // Arrange (Given)
        var gate     = new TaskCompletionSource();
        var finished = false;
        var maybe    = ValueTask.FromResult(isSome ? Maybe.Some(42) : Maybe.None<int>());

        // Act (When)
        var match = maybe.Match(
                              some: async _ => {
                                  await gate.Task;
                                  finished = true;
                              },
                              none: async () => {
                                  await gate.Task;
                                  finished = true;
                              })
                         .AsTask();
        var completedBeforeBranch = match.IsCompleted;
        gate.SetResult();
        await match;

        // Assert (Then)
        Assert.False(completedBeforeBranch);
        Assert.True(finished);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task ValueTaskMaybe_Match_WithTaskMethodGroupThrowingAfterAwait_PropagatesException(bool isSome) {
        // Arrange (Given)
        var maybe = ValueTask.FromResult(isSome ? Maybe.Some(42) : Maybe.None<int>());

        // Act (When)
        var exception = await Record.ExceptionAsync(async () => await maybe.Match(ThrowAfterYield, ThrowAfterYield));

        // Assert (Then)
        Assert.IsType<InvalidOperationException>(exception);
    }

    [Fact]
    public async Task ValueTaskMaybe_Match_WithTaskOfTBranches_ReturnsCompletedTask() {
        // Arrange (Given)
        var gate  = new TaskCompletionSource<int>();
        var maybe = ValueTask.FromResult(Maybe.Some(42));

        // Act (When)
        var match                 = maybe.Match(_ => gate.Task, () => Task.FromResult(0)).AsTask();
        var completedBeforeBranch = match.IsCompleted;
        gate.SetResult(84);
        var branch = await match;

        // Assert (Then)
        Assert.False(completedBeforeBranch);
        Assert.Equal(84, await branch);
    }

    private static async Task ThrowAfterYield() {
        await Task.Yield();
        throw new InvalidOperationException();
    }

    private static Task ThrowAfterYield(int value) {
        return ThrowAfterYield();
    }
}
