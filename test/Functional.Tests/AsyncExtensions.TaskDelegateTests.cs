using System.Threading.Channels;
using UnambitiousFx.Functional.xunit;

namespace UnambitiousFx.Functional.Tests;

/// <summary>
///     Checks that the async operators await the task returned by a delegate that is not an <c>async</c> lambda
///     bound to the <see cref="ValueTask" /> overloads.
/// </summary>
public sealed class AsyncExtensionsTaskDelegateTests
{
    private static readonly Task<int> Done = Task.FromResult(0);

    // Each entry runs one operator with a delegate that returns the given pending task.
    private static readonly Dictionary<string, Func<Task<int>, Task>> Operators = new()
    {
        ["Result.Tap Task"]            = t => Ok().Tap(() => Work(t)).AsTask(),
        ["Result.Tap ValueTask<T>"]    = t => Ok().Tap(() => ValueWork(t)).AsTask(),
        ["Result.TapFailure Task"]     = t => Ko().TapFailure(_ => Work(t)).AsTask(),
        ["Result.TapFailure ValueTask<T>"] = t => Ko().TapFailure(_ => ValueWork(t)).AsTask(),
        ["Result.Map Task"]            = t => Ok().Map(() => Work(t)).AsTask(),
        ["Result.Map ValueTask"]       = t => Ok().Map(() => VoidValueWork(t)).AsTask(),

        ["Result<T>.Tap Task"]                 = t => Ok(1).Tap(_ => Work(t)).AsTask(),
        ["Result<T>.Tap ValueTask<T>"]         = t => Ok(1).Tap(_ => ValueWork(t)).AsTask(),
        ["Result<T>.Tap() Task"]               = t => Ok(1).Tap(() => Work(t)).AsTask(),
        ["Result<T>.Tap() ValueTask<T>"]       = t => Ok(1).Tap(() => ValueWork(t)).AsTask(),
        ["Result<T>.TapIf Task"]               = t => Ok(1).TapIf(_ => true, _ => Work(t)).AsTask(),
        ["Result<T>.TapIf ValueTask<T>"]       = t => Ok(1).TapIf(_ => true, _ => ValueWork(t)).AsTask(),
        ["Result<T>.TapIf() Task"]             = t => Ok(1).TapIf(_ => true, () => Work(t)).AsTask(),
        ["Result<T>.TapIf() ValueTask<T>"]     = t => Ok(1).TapIf(_ => true, () => ValueWork(t)).AsTask(),
        ["Result<T>.TapFailure Task"]          = t => Ko(1).TapFailure(_ => Work(t)).AsTask(),
        ["Result<T>.TapFailure ValueTask<T>"]  = t => Ko(1).TapFailure(_ => ValueWork(t)).AsTask(),
        ["Result<T>.Switch success Task"]      = t => Ok(1).Switch(_ => Work(t), _ => Work(Done)).AsTask(),
        ["Result<T>.Switch failure Task"]      = t => Ko(1).Switch(_ => Work(Done), _ => Work(t)).AsTask(),
        ["Result<T>.Switch success ValueTask<T>"] = t => Ok(1).Switch(_ => ValueWork(t), _ => ValueWork(Done)).AsTask(),
        ["Result<T>.Switch failure ValueTask<T>"] = t => Ko(1).Switch(_ => ValueWork(Done), _ => ValueWork(t)).AsTask(),
        ["Result<T>.Match success ValueTask"]  = t => Ok(1).Match(_ => VoidValueWork(t), _ => VoidValueWork(Done)).AsTask(),
        ["Result<T>.Match failure ValueTask"]  = t => Ko(1).Match(_ => VoidValueWork(Done), _ => VoidValueWork(t)).AsTask(),
        ["Result<T>.Map Task"]                 = t => Ok(1).Map(_ => Work(t)).AsTask(),
        ["Result<T>.Map async lambda"]         = t => Ok(1).Map(async _ => { await t; }).AsTask(),
        ["Result<T>.Map ValueTask"]            = t => Ok(1).Map(_ => VoidValueWork(t)).AsTask(),
        ["Result<T>.Select Task"]              = t => Ok(1).Select(_ => Work(t)).AsTask(),
        ["Result<T>.Select ValueTask"]         = t => Ok(1).Select(_ => VoidValueWork(t)).AsTask(),
        ["Result<T>.SelectMany Task"]          = t => Ok(1).SelectMany(Result.Success, (_, _) => Work(t)).AsTask(),
        ["Result<T>.SelectMany ValueTask"]     = t => Ok(1).SelectMany(Result.Success, (_, _) => VoidValueWork(t)).AsTask(),
        ["Result<T>.SelectMany ValueTask<T>"]  = t => Ok(1).SelectMany(Result.Success, (_, _) => ValueWork(t)).AsTask(),
        ["Result<T>.SelectMany async binder Task"]         = t => Ok(1).SelectMany(_ => Ok(2), (_, _) => Work(t)).AsTask(),
        ["Result<T>.SelectMany async binder ValueTask"]    = t => Ok(1).SelectMany(_ => Ok(2), (_, _) => VoidValueWork(t)).AsTask(),
        ["Result<T>.SelectMany async binder ValueTask<T>"] = t => Ok(1).SelectMany(_ => Ok(2), (_, _) => ValueWork(t)).AsTask(),

        ["Maybe<T>.TapSome Task"]          = t => Some().TapSome(_ => Work(t)).AsTask(),
        ["Maybe<T>.TapSome ValueTask<T>"]  = t => Some().TapSome(_ => ValueWork(t)).AsTask(),
        ["Maybe<T>.TapNone Task"]          = t => None().TapNone(() => Work(t)).AsTask(),
        ["Maybe<T>.TapNone ValueTask<T>"]  = t => None().TapNone(() => ValueWork(t)).AsTask(),
        ["Maybe<T>.Switch some Task"]      = t => Some().Switch(_ => Work(t), () => Work(Done)).AsTask(),
        ["Maybe<T>.Switch none Task"]      = t => None().Switch(_ => Work(Done), () => Work(t)).AsTask(),
        ["Maybe<T>.Switch some ValueTask<T>"] = t => Some().Switch(_ => ValueWork(t), () => ValueWork(Done)).AsTask(),
        ["Maybe<T>.Switch none ValueTask<T>"] = t => None().Switch(_ => ValueWork(Done), () => ValueWork(t)).AsTask(),
        ["Maybe<T>.Match some ValueTask"]  = t => Some().Match(_ => VoidValueWork(t), () => VoidValueWork(Done)).AsTask(),
        ["Maybe<T>.Match none ValueTask"]  = t => None().Match(_ => VoidValueWork(Done), () => VoidValueWork(t)).AsTask(),
        ["Maybe<T>.Map Task"]              = t => Some().Map(_ => Work(t)).AsTask(),
        ["Maybe<T>.Map ValueTask"]         = t => Some().Map(_ => VoidValueWork(t)).AsTask()
    };

    // Same as above for Try, which captures the exception; the result tells whether it is a success.
    private static readonly Dictionary<string, Func<Task<int>, Task<bool>>> TryOperators = new()
    {
        ["Result Task"]         = async t => (await Ok().Try(() => Work(t))).IsSuccess,
        ["Result ValueTask<T>"] = async t => (await Ok().Try(() => ValueWork(t))).IsSuccess,
        ["Result<T> Task"]      = async t => (await Ok(1).Try(_ => Work(t))).IsSuccess,
        ["Result<T> async lambda"] = async t => (await Ok(1).Try(async _ => { await t; })).IsSuccess,
        ["Result<T> ValueTask"] = async t => (await Ok(1).Try(_ => VoidValueWork(t))).IsSuccess
    };

    public static TheoryData<string> OperatorNames => new(Operators.Keys);

    public static TheoryData<string> TryOperatorNames => new(TryOperators.Keys);

    [Theory]
    [MemberData(nameof(OperatorNames))]
    public async Task Operator_DelegateReturningTask_CompletesAfterTask(string name)
    {
        // Arrange (Given)
        var gate = new TaskCompletionSource<int>();

        // Act (When)
        var call                = Operators[name](gate.Task);
        var completedBeforeTask = call.IsCompleted;
        gate.SetResult(1);
        await call;

        // Assert (Then)
        Assert.False(completedBeforeTask);
    }

    [Theory]
    [MemberData(nameof(OperatorNames))]
    public async Task Operator_DelegateReturningFaultedTask_PropagatesException(string name)
    {
        // Arrange (Given)
        var failed = Task.FromException<int>(new InvalidOperationException("boom"));

        // Act (When)
        var exception = await Record.ExceptionAsync(() => Operators[name](failed));

        // Assert (Then)
        Assert.IsType<InvalidOperationException>(exception);
    }

    [Theory]
    [MemberData(nameof(TryOperatorNames))]
    public async Task Try_DelegateReturningTask_CompletesAfterTask(string name)
    {
        // Arrange (Given)
        var gate = new TaskCompletionSource<int>();

        // Act (When)
        var call                = TryOperators[name](gate.Task);
        var completedBeforeTask = call.IsCompleted;
        gate.SetResult(1);
        var isSuccess = await call;

        // Assert (Then)
        Assert.False(completedBeforeTask);
        Assert.True(isSuccess);
    }

    [Theory]
    [MemberData(nameof(TryOperatorNames))]
    public async Task Try_DelegateReturningFaultedTask_ReturnsFailure(string name)
    {
        // Arrange (Given)
        var failed = Task.FromException<int>(new InvalidOperationException("boom"));

        // Act (When)
        var isSuccess = await TryOperators[name](failed);

        // Assert (Then)
        Assert.False(isSuccess);
    }

    [Fact]
    public async Task Map_DelegateReturningSingleUseValueTask_ReturnsValueTaskThatCanBeAwaited()
    {
        // Arrange (Given)
        // A blocked bounded channel write returns a ValueTask that throws when it is awaited twice.
        var channel = Channel.CreateBounded<int>(1);
        await channel.Writer.WriteAsync(1, TestContext.Current.CancellationToken);

        // Act (When)
        var call = Ok(1).Map(value => channel.Writer.WriteAsync(value));
        await channel.Reader.ReadAsync(TestContext.Current.CancellationToken);
        var mapped = await call;

        // Assert (Then)
        Assert.True(mapped.TryGetValue(out var output));
        await output;
    }

    [Fact]
    public async Task Tap_MethodGroupReturningTask_AwaitsTask()
    {
        // Arrange (Given)
        var saved = 0;

        // Act (When)
        await Ok(42).Tap(SaveAsync);

        // Assert (Then)
        Assert.Equal(42, saved);
        return;

        async Task SaveAsync(int value)
        {
            await Task.Yield();
            saved = value;
        }
    }

    [Fact]
    public async Task Select_QuerySyntaxWithAsyncProjection_ReturnsUnwrappedValue()
    {
        // Arrange (Given)
        var gate = new TaskCompletionSource<int>();

        // Act (When)
        var call = from left in Ok(1)
                   from right in Ok(2)
                   select ValueWork(gate.Task);
        gate.SetResult(3);
        var result = await call;

        // Assert (Then)
        result.ShouldBe().Success().And(value => Assert.Equal(3, value));
    }

    [Fact]
    public async Task SelectMany_AsyncProjector_KeepsMetadata()
    {
        // Arrange (Given)
        var start = ValueTask.FromResult(Result.Success(1).WithMetadata("key", "value"));

        // Act (When)
        var result = await start.SelectMany(Result.Success, (left, right) => ValueTask.FromResult(left + right));

        // Assert (Then)
        result.ShouldBe().Success().And(value => Assert.Equal(2, value));
        Assert.Equal("value", result.Metadata["key"]);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task SelectMany_AsyncBinderAndProjector_KeepsMetadata(bool fails)
    {
        // Arrange (Given)
        var start = ValueTask.FromResult((fails ? Result.Failure<int>("ko") : Result.Success(1)).WithMetadata("key", "value"));

        // Act (When)
        var result = await start.SelectMany(_ => Ok(2), (left, right) => ValueTask.FromResult(left + right));

        // Assert (Then)
        Assert.Equal(fails, result.IsFailure);
        Assert.Equal("value", result.Metadata["key"]);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Try_DelegateReturningTask_KeepsMetadata(bool fails)
    {
        // Arrange (Given)
        var start = ValueTask.FromResult(Result.Success(1).WithMetadata("key", "value"));
        var task  = fails ? Task.FromException(new InvalidOperationException("boom")) : Task.CompletedTask;

        // Act (When)
        var result = await start.Try(_ => Work(task));

        // Assert (Then)
        Assert.Equal(fails, result.IsFailure);
        Assert.Equal("value", result.Metadata["key"]);
    }

    [Fact]
    public async Task Tap_ExpressionReturningNonTaskValue_ExecutesAction()
    {
        // Arrange (Given)
        var set = new HashSet<int>();

        // Act (When)
        var result = await Ok(42).Tap(value => set.Add(value));

        // Assert (Then)
        result.ShouldBe().Success().And(value => Assert.Equal(42, value));
        Assert.Equal([42], set);
    }

    [Fact]
    public async Task Tap_DelegateReturningTaskOnFailure_DoesNotCallDelegate()
    {
        // Arrange (Given)
        var called = false;

        // Act (When)
        var result = await Ko(1).Tap(_ => Record());

        // Assert (Then)
        result.ShouldBe().Failure().AndMessage("ko");
        Assert.False(called);
        return;

        Task Record()
        {
            called = true;
            return Task.CompletedTask;
        }
    }

    private static ValueTask<Result> Ok() => ValueTask.FromResult(Result.Success());

    private static ValueTask<Result> Ko() => ValueTask.FromResult(Result.Failure("ko"));

    private static ValueTask<Result<int>> Ok(int value) => ValueTask.FromResult(Result.Success(value));

    private static ValueTask<Result<int>> Ko(int _) => ValueTask.FromResult(Result.Failure<int>("ko"));

    private static ValueTask<Maybe<int>> Some() => ValueTask.FromResult(Maybe.Some(1));

    private static ValueTask<Maybe<int>> None() => ValueTask.FromResult(Maybe.None<int>());

    private static Task Work(Task task) => task;

    private static ValueTask VoidValueWork(Task task) => new(task);

    private static ValueTask<int> ValueWork(Task<int> task) => new(task);
}
