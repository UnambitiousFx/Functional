using UnambitiousFx.Functional.Failures;
using UnambitiousFx.Functional.xunit;

namespace UnambitiousFx.Functional.Tests;

/// <summary>
///     Checks that the async operators return the same metadata as their synchronous counterpart.
/// </summary>
public sealed class ResultAsyncExtensionsMetadataTests
{
    private static readonly Failure Error = new("boom");

    // Each entry runs the synchronous operator and its async counterpart on the same source.
    private static readonly Dictionary<string, (Func<Result<int>, Result> Sync, Func<Result<int>, Task<Result>> Async)> Operators = new()
    {
        ["Result.Map"]                 = (r => Untyped(r).Map(() => 1).ToResult(), async r => (await Async(Untyped(r)).Map(() => 1)).ToResult()),
        ["Result.Map async"]           = (r => Untyped(r).Map(() => 1).ToResult(), async r => (await Async(Untyped(r)).Map(() => Async(1))).ToResult()),
        ["Result.Map Task"]            = (r => Untyped(r).Map(() => 1).ToResult(), async r => (await Async(Untyped(r)).Map(() => Task.CompletedTask)).ToResult()),
        ["Result.Bind Result"]         = (r => Untyped(r).Bind(Inner), async r => await Async(Untyped(r)).Bind(() => Async(Inner()))),
        ["Result.Bind Result<TOut>"]   = (r => Untyped(r).Bind(() => Inner(1)).ToResult(), async r => (await Async(Untyped(r)).Bind(() => Async(Inner(1)))).ToResult()),
        ["Result<T>.Map"]              = (r => r.Map(v => v).ToResult(), async r => (await Async(r).Map(v => Async(v))).ToResult()),
        ["Result<T>.Bind Result"]      = (r => r.Bind(_ => Inner()), async r => await Async(r).Bind(_ => Async(Inner()))),
        ["Result<T>.Bind Result<TOut>"] = (r => r.Bind(Inner).ToResult(), async r => (await Async(r).Bind(v => Async(Inner(v)))).ToResult()),
        ["Result<T>.Bind to failure"]  = (r => r.Bind(_ => InnerFailure()).ToResult(), async r => (await Async(r).Bind(_ => Async(InnerFailure()))).ToResult()),
        ["Select"]                     = (r => r.Select(v => v).ToResult(), async r => (await Async(r).Select(v => Async(v))).ToResult()),
        ["SelectMany"]                 = (r => r.SelectMany(Inner).ToResult(), async r => (await Async(r).SelectMany(v => Async(Inner(v)))).ToResult()),
        ["SelectMany async binder"]    = (r => r.SelectMany(Inner, (_, v) => v).ToResult(), async r => (await Async(r).SelectMany(v => Async(Inner(v)), (_, v) => v)).ToResult()),
        ["SelectMany async projector"] = (r => r.SelectMany(Inner, (_, v) => v).ToResult(), async r => (await Async(r).SelectMany(Inner, (_, v) => Async(v))).ToResult()),
        ["SelectMany async binder and projector"] = (r => r.SelectMany(Inner, (_, v) => v).ToResult(),
                                                     async r => (await Async(r).SelectMany(v => Async(Inner(v)), (_, v) => Async(v))).ToResult()),
        ["Where true"]                 = (r => r.Where(_ => true).ToResult(), async r => (await Async(r).Where(_ => Async(true))).ToResult()),
        ["Where false"]                = (r => r.Where(_ => false).ToResult(), async r => (await Async(r).Where(_ => Async(false))).ToResult()),
        ["Ensure true"]                = (r => r.Ensure(_ => true, _ => Error).ToResult(), async r => (await Async(r).Ensure(_ => Async(true), _ => Error)).ToResult()),
        ["Ensure false"]               = (r => r.Ensure(_ => false, _ => Error).ToResult(), async r => (await Async(r).Ensure(_ => Async(false), _ => Error)).ToResult()),
        ["Ensure false async error"]   = (r => r.Ensure(_ => false, _ => Error).ToResult(), async r => (await Async(r).Ensure(_ => Async(false), _ => Async(Error))).ToResult()),
        ["Flatten"]                    = (r => Nest(r, Inner(1)).Flatten().ToResult(), async r => (await Async(Nest(r, Async(Inner(1)))).Flatten()).ToResult())
    };

    public static TheoryData<string, bool> Cases()
    {
        var data = new TheoryData<string, bool>();
        foreach (var name in Operators.Keys) {
            data.Add(name, true);
            data.Add(name, false);
        }

        return data;
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public async Task AsyncOperator_WithMetadata_ReturnsSameMetadataAsSyncOperator(string name,
                                                                                   bool   success)
    {
        // Arrange (Given)
        var source = (success ? Result.Success(1) : Result.Failure<int>(Error))
           .WithMetadata(("source", 1), ("shared", "source"));
        var (sync, async) = Operators[name];

        // Act (When)
        var expected = sync(source);
        var actual   = await async(source);

        // Assert (Then)
        Assert.Equal(expected.IsSuccess, actual.IsSuccess);
        Assert.Equal(1,                  actual.Metadata["source"]);
        Assert.Equal("source",           actual.Metadata["shared"]);
        Assert.Equal(expected.Metadata.OrderBy(kv => kv.Key), actual.Metadata.OrderBy(kv => kv.Key));
    }

    [Fact]
    public async Task Bind_WithoutSourceMetadata_KeepsInnerMetadata()
    {
        // Arrange (Given)
        var source = Async(Result.Success(1));

        // Act (When)
        var result = await source.Bind(v => Async(Inner(v)));

        // Assert (Then)
        result.ShouldBe()
              .Success();
        Assert.Equal(1,       result.Metadata["inner"]);
        Assert.Equal("inner", result.Metadata["shared"]);
    }

    [Fact]
    public void WithMetadata_WithEmptyMetadata_KeepsStateAndMetadata()
    {
        // Arrange (Given)
        var typed   = Inner(1);
        var untyped = Inner();

        // Act (When)
        var typedResult   = typed.WithMetadata(Metadata.Empty);
        var untypedResult = untyped.WithMetadata(Metadata.Empty);

        // Assert (Then)
        typedResult.ShouldBe()
                   .Success()
                   .And(value => Assert.Equal(1, value));
        untypedResult.ShouldBe()
                     .Success();
        Assert.Equal(1, typedResult.Metadata["inner"]);
        Assert.Equal(1, untypedResult.Metadata["inner"]);
    }

    private static ValueTask<T> Async<T>(T value)
    {
        return ValueTask.FromResult(value);
    }

    private static Result Untyped(Result<int> source)
    {
        return source.ToResult();
    }

    private static Result Inner()
    {
        return Result.Success()
                     .WithMetadata(("inner", 1), ("shared", "inner"));
    }

    private static Result<int> Inner(int value)
    {
        return Result.Success(value)
                     .WithMetadata(("inner", 1), ("shared", "inner"));
    }

    private static Result<int> InnerFailure()
    {
        return Result.Failure<int>(Error)
                     .WithMetadata(("inner", 1), ("shared", "inner"));
    }

    private static Result<T> Nest<T>(Result<int> source,
                                     T           inner)
        where T : notnull
    {
        return source.Map(_ => inner);
    }
}
