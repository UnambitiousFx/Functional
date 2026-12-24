using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using UnambitiousFx.Functional.Failures;

namespace UnambitiousFx.Functional;

/// <summary>
///     Represents the result of an operation that can either succeed or fail with an error.
/// </summary>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
[DebuggerTypeProxy(typeof(ResultDebugView))]
public readonly partial record struct Result : IResult
{
    /// <summary>
    ///     The failure carried by a <c>default</c> result, shared by <see cref="Result" /> and
    ///     <see cref="Result{TValue}" />: <c>default</c> runs no constructor, so it is supplied on read.
    /// </summary>
    internal static readonly Failure UninitializedFailure =
        new("Result was used uninitialized (default value).");

    private readonly Failure?  _error;
    private readonly Metadata? _metadata;

    private Result(bool      isSuccess,
                   Failure?  error,
                   Metadata? metadata)
    {
        IsSuccess = isSuccess;
        _error    = error;
        _metadata = metadata;
    }

    private Failure Error => _error ?? UninitializedFailure;

    private string DebuggerDisplay => BuildDebuggerDisplay();

    /// <summary>
    ///     Gets the metadata associated with this result.
    /// </summary>
    public IReadOnlyMetadata Metadata => (IReadOnlyMetadata?)_metadata ?? Functional.Metadata.Empty;

    /// <summary>
    ///     Gets a value indicating whether the operation failed.
    /// </summary>
    public bool IsFailure => !IsSuccess;

    /// <summary>
    ///     Gets a value indicating whether the operation succeeded.
    /// </summary>
    public bool IsSuccess { get; }

    /// <summary>
    ///     Attempts to extract the error if the operation failed.
    /// </summary>
    /// <param name="error">The error if the operation failed, otherwise null.</param>
    /// <returns>True if the operation failed, false otherwise.</returns>
    public bool TryGetFailure([NotNullWhen(true)] out Failure? error)
    {
        error = IsSuccess ? null : Error;
        return IsFailure;
    }

    private string BuildDebuggerDisplay()
    {
        var type = IsSuccess
                       ? "Success"
                       : "Failure";
        var reasons = 0;
        var message = string.Empty;
        var code    = string.Empty;

        if (TryGetFailure(out var error)) {
            message = $"({error.Message})";
            reasons = error is IAggregateFailure aggregate
                          ? aggregate.Errors.Count()
                          : 1;
            if (error.Code != FailureCodes.Failure &&
                error.Code != FailureCodes.Exception) {
                code = $" code={error.Code}";
            }
        }

        var metaPart = Metadata.Count == 0
                           ? string.Empty
                           : " meta=" + Metadata.ToString(2);

        return $"{type}{message}{code} reasons={reasons}{metaPart}";
    }

    /// <summary>
    ///     Executes the action if the result is successful.
    /// </summary>
    /// <param name="action">Action to execute.</param>
    public void IfSuccess(Action action)
    {
        if (IsSuccess) {
            action();
        }
    }

    /// <summary>
    ///     Executes the action if the result is a failure.
    /// </summary>
    /// <param name="action">Action to execute with the error.</param>
    public void IfFailure(Action<Failure> action)
    {
        if (!IsSuccess) {
            action(Error);
        }
    }

    /// <summary>
    ///     Deconstructs the result into its error component.
    /// </summary>
    /// <param name="error">The error if the operation failed, otherwise null.</param>
    public void Deconstruct(out Failure? error)
    {
        error = IsSuccess ? null : Error;
    }

    /// <summary>
    ///     Creates a new result with the specified metadata key-value pair added.
    /// </summary>
    /// <param name="key">The metadata key.</param>
    /// <param name="value">The metadata value.</param>
    /// <returns>A new result with the added metadata.</returns>
    public Result WithMetadata(string  key,
                               object? value)
    {
        var newMetadata = new Metadata(Metadata)
        {
            [key] = value
        };
        return new Result(IsSuccess, _error, newMetadata);
    }

    /// <summary>
    ///     Creates a new result with the specified metadata merged.
    /// </summary>
    /// <param name="metadata">The metadata to merge.</param>
    /// <returns>A new result with the merged metadata.</returns>
    public Result WithMetadata(IReadOnlyMetadata metadata)
    {
        if (metadata.Count == 0) {
            return this;
        }

        var newMetadata = new Metadata(Metadata);
        foreach (var kv in metadata) {
            newMetadata[kv.Key] = kv.Value;
        }

        return new Result(IsSuccess, _error, newMetadata);
    }

    /// <summary>
    ///     Creates a new result with the specified metadata merged.
    /// </summary>
    /// <param name="metadata">The metadata key-value pairs to merge.</param>
    /// <returns>A new result with the merged metadata.</returns>
    public Result WithMetadata(IEnumerable<KeyValuePair<string, object?>> metadata)
    {
        var newMetadata = new Metadata(Metadata);
        foreach (var kv in metadata) {
            newMetadata[kv.Key] = kv.Value;
        }

        return new Result(IsSuccess, _error, newMetadata);
    }

    /// <summary>
    ///     Creates a new result with the specified metadata items added.
    /// </summary>
    /// <param name="items">The metadata items to add.</param>
    /// <returns>A new result with the added metadata.</returns>
    public Result WithMetadata(params (string Key, object? Value)[] items)
    {
        var newMetadata = new Metadata(Metadata);
        foreach (var (key, value) in items) {
            newMetadata[key] = value;
        }

        return new Result(IsSuccess, _error, newMetadata);
    }

    /// <summary>
    ///     Creates a new result with metadata configured using a builder action.
    /// </summary>
    /// <param name="configure">Action to configure the metadata builder.</param>
    /// <returns>A new result with the configured metadata.</returns>
    public Result WithMetadata(Action<MetadataBuilder> configure)
    {
        var builder = new MetadataBuilder(Metadata);
        configure(builder);
        return new Result(IsSuccess, _error, builder.Build());
    }

    /// <summary>
    ///     Implicitly converts an error to a failed result.
    /// </summary>
    /// <param name="failure">The error to wrap in a failed result.</param>
    /// <returns>A failed result containing the error.</returns>
    public static implicit operator Result(Failure failure)
    {
        return Failure(failure);
    }

    /// <summary>
    ///     Returns a string representation of the result.
    /// </summary>
    /// <returns>A string indicating success or failure with error details.</returns>
    public override string ToString()
    {
        var metaPart = Metadata.Count == 0
                           ? string.Empty
                           : " meta=" + Metadata.ToString(2);

        return IsSuccess
                   ? $"Success{metaPart}"
                   : $"Failure error={Error}{metaPart}";
    }

    #region Static Success

    /// <summary>
    ///     Creates a successful result.
    /// </summary>
    /// <returns>A successful result.</returns>
    public static Result Success()
    {
        return new Result(true, null, null);
    }

    /// <summary>
    ///     Creates a successful result.
    /// </summary>
    /// <returns>A successful result.</returns>
    public static Result Ok()
    {
        return Success();
    }

    /// <summary>
    ///     Creates a successful result with a value.
    /// </summary>
    /// <typeparam name="TValue">The type of the value.</typeparam>
    /// <param name="value1">The success value.</param>
    /// <returns>A successful result containing the value.</returns>
    public static Result<TValue> Success<TValue>(TValue value1)
        where TValue : notnull
    {
        return new Result<TValue>(true, value1, null, null);
    }

    /// <summary>
    ///     Creates a successful result with a value.
    /// </summary>
    /// <typeparam name="TValue">The type of the value.</typeparam>
    /// <param name="value1">The success value.</param>
    /// <returns>A successful result containing the value.</returns>
    public static Result<TValue> Ok<TValue>(TValue value1)
        where TValue : notnull
    {
        return Success(value1);
    }

    #endregion

    #region Static Failure

    /// <summary>
    ///     Creates a failed result from an exception.
    /// </summary>
    /// <param name="error">The exception that caused the failure.</param>
    /// <returns>A failed result containing the exception.</returns>
    public static Result Failure(Exception error)
    {
        return new Result(false, new ExceptionalFailure(error), null);
    }

    /// <summary>
    ///     Creates a failed result from an exception.
    /// </summary>
    /// <param name="error">The exception that caused the failure.</param>
    /// <returns>A failed result containing the exception.</returns>
    public static Result Fail(Exception error)
    {
        return Failure(error);
    }

    /// <summary>
    ///     Creates a failed result from an error.
    /// </summary>
    /// <param name="failure">The error that caused the failure.</param>
    /// <returns>A failed result containing the error.</returns>
    public static Result Failure(Failure failure)
    {
        return new Result(false, failure, null);
    }

    /// <summary>
    ///     Creates a failed result from an error.
    /// </summary>
    /// <param name="failure">The error that caused the failure.</param>
    /// <returns>A failed result containing the error.</returns>
    public static Result Fail(Failure failure)
    {
        return Failure(failure);
    }

    /// <summary>
    ///     Creates a failed result from an error message.
    /// </summary>
    /// <param name="message">The error message.</param>
    /// <returns>A failed result containing the error message.</returns>
    public static Result Failure(string message)
    {
        return new Result(false, new ExceptionalFailure(new Exception(message)), null);
    }

    /// <summary>
    ///     Creates a failed result from an error message.
    /// </summary>
    /// <param name="message">The error message.</param>
    /// <returns>A failed result containing the error message.</returns>
    public static Result Fail(string message)
    {
        return Failure(message);
    }

    /// <summary>
    ///     Creates a failed result from multiple errors.
    /// </summary>
    /// <param name="errors">The collection of errors.</param>
    /// <returns>A failed result containing the aggregated errors.</returns>
    public static Result Failure(params IEnumerable<Failure> errors)
    {
        return new Result(false, new AggregateFailure(errors), null);
    }

    /// <summary>
    ///     Creates a failed result from multiple errors.
    /// </summary>
    /// <param name="errors">The collection of errors.</param>
    /// <returns>A failed result containing the aggregated errors.</returns>
    public static Result Fail(params IEnumerable<Failure> errors)
    {
        return Failure(errors);
    }

    /// <summary>
    ///     Creates a failed result with a typed value from an exception.
    /// </summary>
    /// <typeparam name="TValue">The type of the value.</typeparam>
    /// <param name="error">The exception that caused the failure.</param>
    /// <returns>A failed result containing the exception.</returns>
    public static Result<TValue> Failure<TValue>(Exception error)
        where TValue : notnull
    {
        return new Result<TValue>(false, default, new ExceptionalFailure(error), null);
    }

    /// <summary>
    ///     Creates a failed result with a typed value from an exception.
    /// </summary>
    /// <typeparam name="TValue">The type of the value.</typeparam>
    /// <param name="error">The exception that caused the failure.</param>
    /// <returns>A failed result containing the exception.</returns>
    public static Result<TValue> Fail<TValue>(Exception error)
        where TValue : notnull
    {
        return Failure<TValue>(error);
    }

    /// <summary>
    ///     Creates a failed result with a typed value from an error.
    /// </summary>
    /// <typeparam name="TValue">The type of the value.</typeparam>
    /// <param name="failure">The error that caused the failure.</param>
    /// <returns>A failed result containing the error.</returns>
    public static Result<TValue> Failure<TValue>(Failure failure)
        where TValue : notnull
    {
        return new Result<TValue>(false, default, failure, null);
    }

    /// <summary>
    ///     Creates a failed result with a typed value from an error.
    /// </summary>
    /// <typeparam name="TValue">The type of the value.</typeparam>
    /// <param name="failure">The error that caused the failure.</param>
    /// <returns>A failed result containing the error.</returns>
    public static Result<TValue> Fail<TValue>(Failure failure)
        where TValue : notnull
    {
        return Failure<TValue>(failure);
    }

    /// <summary>
    ///     Creates a failed result with a typed value from an error message.
    /// </summary>
    /// <typeparam name="TValue">The type of the value.</typeparam>
    /// <param name="message">The error message.</param>
    /// <returns>A failed result containing the error message.</returns>
    public static Result<TValue> Failure<TValue>(string message)
        where TValue : notnull
    {
        return new Result<TValue>(false, default, new ExceptionalFailure(new Exception(message)), null);
    }

    /// <summary>
    ///     Creates a failed result with a typed value from an error message.
    /// </summary>
    /// <typeparam name="TValue">The type of the value.</typeparam>
    /// <param name="message">The error message.</param>
    /// <returns>A failed result containing the error message.</returns>
    public static Result<TValue> Fail<TValue>(string message)
        where TValue : notnull
    {
        return Failure<TValue>(message);
    }

    /// <summary>
    ///     Creates a failed result with a typed value from multiple errors.
    /// </summary>
    /// <typeparam name="TValue">The type of the value.</typeparam>
    /// <param name="errors">The collection of errors.</param>
    /// <returns>A failed result containing the aggregated errors.</returns>
    public static Result<TValue> Failure<TValue>(params IEnumerable<Failure> errors)
        where TValue : notnull
    {
        return new Result<TValue>(false, default, new AggregateFailure(errors), null);
    }

    /// <summary>
    ///     Creates a failed result with a typed value from multiple errors.
    /// </summary>
    /// <typeparam name="TValue">The type of the value.</typeparam>
    /// <param name="errors">The collection of errors.</param>
    /// <returns>A failed result containing the aggregated errors.</returns>
    public static Result<TValue> Fail<TValue>(params IEnumerable<Failure> errors)
        where TValue : notnull
    {
        return Failure<TValue>(errors);
    }

    #endregion
}

/// <summary>
///     Represents the result of an operation that can succeed with a value or fail with an error.
/// </summary>
/// <typeparam name="TValue">The type of the success value.</typeparam>
[DebuggerDisplay("{DebuggerDisplay,nq}")]
[DebuggerTypeProxy(typeof(ResultDebugView<>))]
public readonly partial record struct Result<TValue> : IResult
    where TValue : notnull
{
    private readonly Failure?  _error;
    private readonly Metadata? _metadata;
    private readonly TValue?   _value;

    internal Result(bool      isSuccess,
                    TValue?   value,
                    Failure?  error,
                    Metadata? metadata)
    {
        IsSuccess = isSuccess;
        _value    = value;
        _error    = error;
        _metadata = metadata;
    }

    private Failure Error => _error ?? Result.UninitializedFailure;

    private string DebuggerDisplay => BuildDebuggerDisplay();

    /// <summary>
    ///     Gets the metadata associated with this result.
    /// </summary>
    public IReadOnlyMetadata Metadata => (IReadOnlyMetadata?)_metadata ?? Functional.Metadata.Empty;

    /// <summary>
    ///     Gets a value indicating whether the operation failed.
    /// </summary>
    public bool IsFailure => !IsSuccess;

    /// <summary>
    ///     Gets a value indicating whether the operation succeeded.
    /// </summary>
    public bool IsSuccess { get; }

    /// <summary>
    ///     Attempts to extract the error if the operation failed.
    /// </summary>
    /// <param name="error">The error if the operation failed, otherwise null.</param>
    /// <returns>True if the operation failed, false otherwise.</returns>
    public bool TryGetFailure([NotNullWhen(true)] out Failure? error)
    {
        error = IsSuccess ? null : Error;
        return IsFailure;
    }

    private string BuildDebuggerDisplay()
    {
        var type = IsSuccess
                       ? "Success"
                       : "Failure";
        var reasons = 0;
        var message = string.Empty;
        var code    = string.Empty;

        if (TryGetFailure(out var error)) {
            message = $"({error.Message})";
            reasons = error is IAggregateFailure aggregate
                          ? aggregate.Errors.Count()
                          : 1;
            if (error.Code != FailureCodes.Failure &&
                error.Code != FailureCodes.Exception) {
                code = $" code={error.Code}";
            }
        }

        var metaPart = Metadata.Count == 0
                           ? string.Empty
                           : " meta=" + Metadata.ToString(2);

        return $"{type}{message}{code} reasons={reasons}{metaPart}";
    }

    /// <summary>
    ///     Executes the action if the result is successful.
    /// </summary>
    /// <param name="action">Action to execute.</param>
    public void IfSuccess(Action action)
    {
        if (IsSuccess) {
            action();
        }
    }

    /// <summary>
    ///     Executes the action if the result is a failure.
    /// </summary>
    /// <param name="action">Action to execute with the error.</param>
    public void IfFailure(Action<Failure> action)
    {
        if (!IsSuccess) {
            action(Error);
        }
    }

    /// <summary>
    ///     Pattern matches the result, executing the appropriate action with the success value.
    /// </summary>
    /// <param name="success">Action to execute with the success value if the result is successful.</param>
    /// <param name="failure">Action to execute if the result is a failure.</param>
    public void Match(Action<TValue>  success,
                      Action<Failure> failure)
    {
        if (IsSuccess) {
            success(_value!);
        }
        else {
            failure(Error);
        }
    }

    /// <summary>
    ///     Pattern matches the result, returning a value from the appropriate function with the success value.
    /// </summary>
    /// <typeparam name="TOut">The type of value to return.</typeparam>
    /// <param name="success">Function to invoke with the success value if the result is successful.</param>
    /// <param name="failure">Function to invoke if the result is a failure.</param>
    /// <returns>The result of invoking the appropriate function.</returns>
    public TOut Match<TOut>(Func<TValue, TOut>  success,
                            Func<Failure, TOut> failure)
    {
        return IsSuccess
                   ? success(_value!)
                   : failure(Error);
    }

    /// <summary>
    ///     Executes the action with the success value if the result is successful.
    /// </summary>
    /// <param name="action">Action to execute with the success value.</param>
    public void IfSuccess(Action<TValue> action)
    {
        if (IsSuccess) {
            action(_value!);
        }
    }

    /// <summary>
    ///     Attempts to extract the success value and error.
    /// </summary>
    /// <param name="value1">The success value if successful, otherwise null.</param>
    /// <param name="error">The error if the operation failed, otherwise null.</param>
    /// <returns>True if the operation succeeded, false otherwise.</returns>
    public bool TryGet([NotNullWhen(true)] out  TValue?  value1,
                       [NotNullWhen(false)] out Failure? error)
    {
        value1 = _value;
        error  = IsSuccess ? null : Error;
        return IsSuccess;
    }

    /// <summary>
    ///     Attempts to extract the success value.
    /// </summary>
    /// <param name="value1">The success value if successful, otherwise null.</param>
    /// <returns>True if the operation succeeded, false otherwise.</returns>
    public bool TryGetValue([NotNullWhen(true)] out TValue? value1)
    {
        value1 = _value;
        return IsSuccess;
    }

    /// <summary>
    ///     Deconstructs the result into its value and error components.
    /// </summary>
    /// <param name="value">The success value if successful, otherwise null.</param>
    /// <param name="error">The error if the operation failed, otherwise null.</param>
    public void Deconstruct(out TValue?  value,
                            out Failure? error)
    {
        value = _value;
        error = IsSuccess ? null : Error;
    }

    /// <summary>
    ///     Creates a new result with the specified metadata key-value pair added.
    /// </summary>
    /// <param name="key">The metadata key.</param>
    /// <param name="value">The metadata value.</param>
    /// <returns>A new result with the added metadata.</returns>
    public Result<TValue> WithMetadata(string  key,
                                       object? value)
    {
        var newMetadata = new Metadata(Metadata)
        {
            [key] = value
        };
        return new Result<TValue>(IsSuccess, _value, _error, newMetadata);
    }

    /// <summary>
    ///     Creates a new result with the specified metadata merged.
    /// </summary>
    /// <param name="metadata">The metadata to merge.</param>
    /// <returns>A new result with the merged metadata.</returns>
    public Result<TValue> WithMetadata(IReadOnlyMetadata metadata)
    {
        if (metadata.Count == 0) {
            return this;
        }

        var newMetadata = new Metadata(Metadata);
        foreach (var kv in metadata) {
            newMetadata[kv.Key] = kv.Value;
        }

        return new Result<TValue>(IsSuccess, _value, _error, newMetadata);
    }

    /// <summary>
    ///     Creates a new result with the specified metadata merged.
    /// </summary>
    /// <param name="metadata">The metadata key-value pairs to merge.</param>
    /// <returns>A new result with the merged metadata.</returns>
    public Result<TValue> WithMetadata(IEnumerable<KeyValuePair<string, object?>> metadata)
    {
        var newMetadata = new Metadata(Metadata);
        foreach (var kv in metadata) {
            newMetadata[kv.Key] = kv.Value;
        }

        return new Result<TValue>(IsSuccess, _value, _error, newMetadata);
    }

    /// <summary>
    ///     Creates a new result with the specified metadata items added.
    /// </summary>
    /// <param name="items">The metadata items to add.</param>
    /// <returns>A new result with the added metadata.</returns>
    public Result<TValue> WithMetadata(params (string Key, object? Value)[] items)
    {
        var newMetadata = new Metadata(Metadata);
        foreach (var (key, value) in items) {
            newMetadata[key] = value;
        }

        return new Result<TValue>(IsSuccess, _value, _error, newMetadata);
    }

    /// <summary>
    ///     Creates a new result with metadata configured using a builder action.
    /// </summary>
    /// <param name="configure">Action to configure the metadata builder.</param>
    /// <returns>A new result with the configured metadata.</returns>
    public Result<TValue> WithMetadata(Action<MetadataBuilder> configure)
    {
        var builder = new MetadataBuilder(Metadata);
        configure(builder);
        return new Result<TValue>(IsSuccess, _value, _error, builder.Build());
    }

    /// <summary>
    ///     Implicitly converts a typed result to an untyped result, preserving success/failure state and metadata.
    /// </summary>
    /// <returns>An untyped result with the same success/failure state and metadata.</returns>
    public Result ToResult()
    {
        var r = TryGetFailure(out var error)
                    ? Result.Failure(error)
                    : Result.Success();
        return Metadata.Count == 0
                   ? r
                   : r.WithMetadata(Metadata);
    }

    /// <summary>
    ///     Implicitly converts a value to a successful result.
    /// </summary>
    /// <param name="value">The value to wrap in a successful result.</param>
    /// <returns>A successful result containing the value.</returns>
    public static implicit operator Result<TValue>(TValue value)
    {
        return Result.Success(value);
    }

    /// <summary>
    ///     Implicitly converts an error to a failed result.
    /// </summary>
    /// <param name="failure">The error to wrap in a failed result.</param>
    /// <returns>A failed result containing the error.</returns>
    public static implicit operator Result<TValue>(Failure failure)
    {
        return Result.Failure<TValue>(failure);
    }

    /// <summary>
    ///     Returns a string representation of the result.
    /// </summary>
    /// <returns>A string indicating success with value or failure with error details.</returns>
    public override string ToString()
    {
        var metaPart = Metadata.Count == 0
                           ? string.Empty
                           : " meta=" + Metadata.ToString(2);

        return IsSuccess
                   ? $"Success {_value}{metaPart}"
                   : $"Failure error={Error}{metaPart}";
    }
}
