namespace UnambitiousFx.Functional;

public static partial class MaybeExtensions
{
    /// <summary>
    ///     Converts a Maybe of a value type to a nullable value. Unlike <see cref="Maybe{TValue}.Case" />,
    ///     None gives <see langword="null" />, not the default value.
    /// </summary>
    /// <typeparam name="TValue">The type of the contained value.</typeparam>
    /// <param name="maybe">The Maybe instance to convert.</param>
    /// <returns>The contained value if present; otherwise <see langword="null" />.</returns>
    public static TValue? ToNullable<TValue>(this Maybe<TValue> maybe)
        where TValue : struct
    {
        return maybe.Some(out var value)
                   ? value
                   : null;
    }

    /// <summary>
    ///     Converts a nullable value to a Maybe. A default value (such as 0) is a value and gives Some;
    ///     only <see langword="null" /> gives None.
    /// </summary>
    /// <typeparam name="TValue">The type of the value.</typeparam>
    /// <param name="value">The nullable value to convert.</param>
    /// <returns>Some with the value if present; otherwise None.</returns>
    public static Maybe<TValue> ToMaybe<TValue>(this TValue? value)
        where TValue : struct
    {
        return value.HasValue
                   ? Maybe.Some(value.Value)
                   : Maybe.None<TValue>();
    }
}
