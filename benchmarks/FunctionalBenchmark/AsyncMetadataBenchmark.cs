using System.Diagnostics.CodeAnalysis;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Jobs;
using BenchmarkDotNet.Order;
using BenchmarkDotNet.Toolchains.InProcess.Emit;
using UnambitiousFx.Functional;

namespace UnambitiousFx.Benchmarks.FunctionalBenchmark;

/// <summary>
///     Measures the async <c>Map</c> and <c>Bind</c> with and without metadata on the source result.
///     Without metadata, they must not allocate.
/// </summary>
[MemoryDiagnoser]
[Orderer(SummaryOrderPolicy.FastestToSlowest)]
[RankColumn]
[Config(typeof(Config))]
[ExcludeFromCodeCoverage]
public class AsyncMetadataBenchmark
{
    private Result<int> _source;

    [Params(false, true)]
    public bool WithMetadata { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _source = Result.Success(42);
        if (WithMetadata) {
            _source = _source.WithMetadata("requestId", "req-001");
        }
    }

    [Benchmark(Description = "Map async")]
    public ValueTask<Result<int>> Map_Async()
    {
        return ValueTask.FromResult(_source)
                        .Map(static value => ValueTask.FromResult(value + 1));
    }

    [Benchmark(Description = "Bind async")]
    public ValueTask<Result<int>> Bind_Async()
    {
        return ValueTask.FromResult(_source)
                        .Bind(static value => ValueTask.FromResult(Result.Success(value + 1)));
    }

    private class Config : ManualConfig
    {
        public Config()
        {
            AddJob(Job.Default
                      .WithToolchain(InProcessEmitToolchain.Instance));
        }
    }
}
