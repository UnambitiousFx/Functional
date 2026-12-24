namespace UnambitiousFx.Functional;

/// <summary>
///     Awaits values that are themselves tasks, which happens when a delegate returning a <see cref="Task" /> binds to
///     an operator expecting a plain value.
/// </summary>
internal static class TaskOutput {
    /// <summary>
    ///     Completes once <paramref name="output" /> has completed if it is a task, or synchronously otherwise.
    /// </summary>
    /// <returns>The output, which can still be awaited when it is a task.</returns>
    internal static ValueTask<TOut> AwaitAsync<TOut>(TOut output) {
        return output switch {
            Task task           => AwaitTask(task, output),
            ValueTask valueTask => AwaitValueTask<TOut>(valueTask),
            _                   => new ValueTask<TOut>(output)
        };
    }

    /// <summary>
    ///     Awaits the value of a successful result if it is a task. The metadata is kept.
    /// </summary>
    internal static ValueTask<Result<TOut>> AwaitValueAsync<TOut>(this Result<TOut> result)
        where TOut : notnull {
        return result.TryGetValue(out var output) && output is Task or ValueTask
                   ? AwaitValue(result, output)
                   : new ValueTask<Result<TOut>>(result);
    }

    private static async ValueTask<Result<TOut>> AwaitValue<TOut>(Result<TOut> result,
                                                                  TOut         output)
        where TOut : notnull {
        return Result.Success(await AwaitAsync(output))
                     .WithMetadata(result.Metadata);
    }

    private static async ValueTask<TOut> AwaitTask<TOut>(Task task,
                                                         TOut output) {
        await task;
        return output;
    }

    private static async ValueTask<TOut> AwaitValueTask<TOut>(ValueTask valueTask) {
        // A ValueTask can only be consumed once, so the caller gets a new one over the completed task.
        var task = valueTask.AsTask();
        await task;
        return (TOut)(object)new ValueTask(task);
    }
}
