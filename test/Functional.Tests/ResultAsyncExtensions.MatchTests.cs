using UnambitiousFx.Functional.Failures;

namespace UnambitiousFx.Functional.Tests;

public sealed partial class ResultAsyncExtensionsTests
{
    [Fact]
    public async Task Match_ValueTask_WithSuccess_ExecutesSuccessFunction()
    {
        // Arrange (Given)
        var resultTask = ValueTask.FromResult(Result.Success(42));

        // Act (When)
        var output = await resultTask.Match(
                         v => $"success:{v}",
                         _ => "failure");

        // Assert (Then)
        Assert.Equal("success:42", output);
    }

    [Fact]
    public async Task Match_ValueTask_WithFailure_ExecutesFailureFunction()
    {
        // Arrange (Given)
        var error      = new Failure("Test error");
        var resultTask = ValueTask.FromResult(Result.Failure<int>(error));

        // Act (When)
        var output = await resultTask.Match(
                         v => $"success:{v}",
                         e => $"failure:{e.Message}");

        // Assert (Then)
        Assert.Equal("failure:Test error", output);
    }

    [Fact]
    public async Task Match_ValueTask_WithAsyncFunctions_AndSuccess_ExecutesSuccessFunction()
    {
        // Arrange (Given)
        var resultTask = ValueTask.FromResult(Result.Success(42));

        // Act (When)
        var output = await resultTask.Match(
                         v => ValueTask.FromResult($"success:{v}"),
                         _ => ValueTask.FromResult("failure"));

        // Assert (Then)
        Assert.Equal("success:42", output);
    }

    [Fact]
    public async Task Match_ValueTask_WithAsyncFunctions_AndFailure_ExecutesFailureFunction()
    {
        // Arrange (Given)
        var error      = new Failure("Test error");
        var resultTask = ValueTask.FromResult(Result.Failure<int>(error));

        // Act (When)
        var output = await resultTask.Match(
                         v => ValueTask.FromResult($"success:{v}"),
                         e => ValueTask.FromResult($"failure:{e.Message}"));

        // Assert (Then)
        Assert.Equal("failure:Test error", output);
    }

    [Fact]
    public async Task Match_Task_WithSuccess_ExecutesSuccessFunction()
    {
        // Arrange (Given)
        var resultTask = ValueTask.FromResult(Result.Success(42));

        // Act (When)
        var output = await resultTask.Match(
                         v => $"success:{v}",
                         _ => "failure");

        // Assert (Then)
        Assert.Equal("success:42", output);
    }

    [Fact]
    public async Task Match_Task_WithFailure_ExecutesFailureFunction()
    {
        // Arrange (Given)
        var error      = new Failure("Test error");
        var resultTask = ValueTask.FromResult(Result.Failure<int>(error));

        // Act (When)
        var output = await resultTask.Match(
                         v => $"success:{v}",
                         e => $"failure:{e.Message}");

        // Assert (Then)
        Assert.Equal("failure:Test error", output);
    }

    [Fact]
    public async Task Match_Task_WithAsyncFunctions_AndSuccess_ExecutesSuccessFunction()
    {
        // Arrange (Given)
        var resultTask = ValueTask.FromResult(Result.Success(42));

        // Act (When)
        var output = await resultTask.Match(
                         v => ValueTask.FromResult($"success:{v}"),
                         _ => ValueTask.FromResult("failure"));

        // Assert (Then)
        Assert.Equal("success:42", output);
    }

    [Fact]
    public async Task Match_Task_WithAsyncFunctions_AndFailure_ExecutesFailureFunction()
    {
        // Arrange (Given)
        var error      = new Failure("Test error");
        var resultTask = ValueTask.FromResult(Result.Failure<int>(error));

        // Act (When)
        var output = await resultTask.Match(
                         v => ValueTask.FromResult($"success:{v}"),
                         e => ValueTask.FromResult($"failure:{e.Message}"));

        // Assert (Then)
        Assert.Equal("failure:Test error", output);
    }

    [Fact]
    public async Task Match_NonGenericFunc_WithSuccess_ExecutesSuccessFunction()
    {
        // Arrange (Given)
        var resultTask = ValueTask.FromResult(Result.Success());

        // Act (When)
        var output = await resultTask.Match(
                         () => "success",
                         _ => "failure");

        // Assert (Then)
        Assert.Equal("success", output);
    }

    [Fact]
    public async Task Match_NonGenericFunc_WithFailure_ExecutesFailureFunction()
    {
        // Arrange (Given)
        var error      = new Failure("Test error");
        var resultTask = ValueTask.FromResult(Result.Failure(error));

        // Act (When)
        var output = await resultTask.Match(
                         () => "success",
                         e => $"failure:{e.Message}");

        // Assert (Then)
        Assert.Equal("failure:Test error", output);
    }

    [Fact]
    public async Task Match_NonGenericAction_WithSuccess_ExecutesSuccessAction()
    {
        // Arrange (Given)
        var resultTask    = ValueTask.FromResult(Result.Success());
        var successCalled = false;
        var failureCalled = false;

        // Act (When)
        await resultTask.Match(
            () => { successCalled = true; },
            _ => { failureCalled  = true; });

        // Assert (Then)
        Assert.True(successCalled);
        Assert.False(failureCalled);
    }

    [Fact]
    public async Task Match_NonGenericAction_WithFailure_ExecutesFailureAction()
    {
        // Arrange (Given)
        var error         = new Failure("Test error");
        var resultTask    = ValueTask.FromResult(Result.Failure(error));
        var successCalled = false;
        var failureCalled = false;

        // Act (When)
        await resultTask.Match(
            () => { successCalled = true; },
            _ => { failureCalled  = true; });

        // Assert (Then)
        Assert.False(successCalled);
        Assert.True(failureCalled);
    }

    [Fact]
    public async Task Match_NonGenericAsyncFunc_WithSuccess_ExecutesSuccessFunction()
    {
        // Arrange (Given)
        var resultTask = ValueTask.FromResult(Result.Success());

        // Act (When)
        var output = await resultTask.Match(
                         () => ValueTask.FromResult("success"),
                         _ => ValueTask.FromResult("failure"));

        // Assert (Then)
        Assert.Equal("success", output);
    }

    [Fact]
    public async Task Match_NonGenericAsyncFunc_WithFailure_ExecutesFailureFunction()
    {
        // Arrange (Given)
        var error      = new Failure("Test error");
        var resultTask = ValueTask.FromResult(Result.Failure(error));

        // Act (When)
        var output = await resultTask.Match(
                         () => ValueTask.FromResult("success"),
                         e => ValueTask.FromResult($"failure:{e.Message}"));

        // Assert (Then)
        Assert.Equal("failure:Test error", output);
    }

    [Fact]
    public async Task Match_NonGenericAsyncAction_WithSuccess_ExecutesSuccessAction()
    {
        // Arrange (Given)
        var resultTask    = ValueTask.FromResult(Result.Success());
        var successCalled = false;
        var failureCalled = false;

        // Act (When)
        await resultTask.Match(
            () =>
            {
                successCalled = true;
                return ValueTask.CompletedTask;
            },
            _ =>
            {
                failureCalled = true;
                return ValueTask.CompletedTask;
            });

        // Assert (Then)
        Assert.True(successCalled);
        Assert.False(failureCalled);
    }

    [Fact]
    public async Task Match_NonGenericAsyncAction_WithFailure_ExecutesFailureAction()
    {
        // Arrange (Given)
        var error         = new Failure("Test error");
        var resultTask    = ValueTask.FromResult(Result.Failure(error));
        var successCalled = false;
        var failureCalled = false;

        // Act (When)
        await resultTask.Match(
            () =>
            {
                successCalled = true;
                return ValueTask.CompletedTask;
            },
            _ =>
            {
                failureCalled = true;
                return ValueTask.CompletedTask;
            });

        // Assert (Then)
        Assert.False(successCalled);
        Assert.True(failureCalled);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Match_TaskBranches_CompletesAfterBranch(bool isSuccess)
    {
        // Arrange (Given)
        var gate       = new TaskCompletionSource();
        var finished   = false;
        var resultTask = ValueTask.FromResult(isSuccess ? Result.Success(42) : Result.Failure<int>("Test error"));

        // Act (When)
        var match = resultTask.Match(
                                   async _ =>
                                   {
                                       await gate.Task;
                                       finished = true;
                                   },
                                   async _ =>
                                   {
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
    public async Task Match_NonGenericTaskBranches_CompletesAfterBranch(bool isSuccess)
    {
        // Arrange (Given)
        var gate       = new TaskCompletionSource();
        var resultTask = ValueTask.FromResult(isSuccess ? Result.Success() : Result.Failure("Test error"));

        // Act (When)
        var match = resultTask.Match(
                                   () => gate.Task,
                                   _ => gate.Task)
                              .AsTask();
        var completedBeforeBranch = match.IsCompleted;
        gate.SetResult();
        await match;

        // Assert (Then)
        Assert.False(completedBeforeBranch);
    }

    [Fact]
    public async Task Match_AsyncLambdaWithCompletedTaskBranch_AwaitsBranch()
    {
        // Arrange (Given)
        var saved = false;

        // Act (When)
        await ValueTask.FromResult(Result.Success(42)).Match(
            async _ =>
            {
                await Task.Yield();
                saved = true;
            },
            _ => Task.CompletedTask);

        // Assert (Then)
        Assert.True(saved);
    }

    [Fact]
    public async Task Match_NonGenericAsyncLambdaWithCompletedTaskBranch_AwaitsBranch()
    {
        // Arrange (Given)
        var saved = false;

        // Act (When)
        await ValueTask.FromResult(Result.Success()).Match(
            async () =>
            {
                await Task.Yield();
                saved = true;
            },
            _ => Task.CompletedTask);

        // Assert (Then)
        Assert.True(saved);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Match_TaskMethodGroupThrowingAfterAwait_PropagatesException(bool isSuccess)
    {
        // Arrange (Given)
        var resultTask = ValueTask.FromResult(isSuccess ? Result.Success(42) : Result.Failure<int>("Test error"));

        // Act (When)
        var exception = await Record.ExceptionAsync(async () => await resultTask.Match(ThrowAfterYield, ThrowAfterYield));

        // Assert (Then)
        Assert.IsType<InvalidOperationException>(exception);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Match_NonGenericTaskMethodGroupThrowingAfterAwait_PropagatesException(bool isSuccess)
    {
        // Arrange (Given)
        var resultTask = ValueTask.FromResult(isSuccess ? Result.Success() : Result.Failure("Test error"));

        // Act (When)
        var exception = await Record.ExceptionAsync(async () => await resultTask.Match(ThrowAfterYield, ThrowAfterYield));

        // Assert (Then)
        Assert.IsType<InvalidOperationException>(exception);
    }

    [Fact]
    public async Task Match_TaskBranchWithThrowingFailureBranch_AwaitsBranch()
    {
        // Arrange (Given)
        var saved = false;

        // Act (When)
        await ValueTask.FromResult(Result.Success(42)).Match(
            async _ =>
            {
                await Task.Yield();
                saved = true;
            },
            _ => throw new InvalidOperationException());

        // Assert (Then)
        Assert.True(saved);
    }

    [Fact]
    public async Task Match_TaskOfTBranches_ReturnsCompletedTask()
    {
        // Arrange (Given)
        var resultTask = ValueTask.FromResult(Result.Success(42));

        // Act (When)
        var branch = await resultTask.Match(DoubleAfterYield, _ => Task.FromResult(0));

        // Assert (Then)
        Assert.True(branch.IsCompletedSuccessfully);
        Assert.Equal(84, await branch);
    }

    [Fact]
    public async Task Match_AsyncLambdasReturningValue_ReturnsUnwrappedValue()
    {
        // Arrange (Given)
        var resultTask = ValueTask.FromResult(Result.Success(42));

        // Act (When)
        int output = await resultTask.Match(
                         async v =>
                         {
                             await Task.Yield();
                             return v * 2;
                         },
                         async _ =>
                         {
                             await Task.Yield();
                             return 0;
                         });

        // Assert (Then)
        Assert.Equal(84, output);
    }

    [Fact]
    public async Task Match_NonGenericAsyncLambdasReturningValue_ReturnsUnwrappedValue()
    {
        // Arrange (Given)
        var resultTask = ValueTask.FromResult(Result.Success());

        // Act (When)
        int output = await resultTask.Match(
                         async () =>
                         {
                             await Task.Yield();
                             return 1;
                         },
                         async _ =>
                         {
                             await Task.Yield();
                             return 0;
                         });

        // Assert (Then)
        Assert.Equal(1, output);
    }

    private static async Task ThrowAfterYield()
    {
        await Task.Yield();
        throw new InvalidOperationException();
    }

    private static Task ThrowAfterYield(int value)
    {
        return ThrowAfterYield();
    }

    private static Task ThrowAfterYield(Failure failure)
    {
        return ThrowAfterYield();
    }

    private static async Task<int> DoubleAfterYield(int value)
    {
        await Task.Yield();
        return value * 2;
    }
}
