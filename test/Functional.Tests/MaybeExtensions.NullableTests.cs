using UnambitiousFx.Functional.xunit;


namespace UnambitiousFx.Functional.Tests;

public sealed class MaybeExtensionsNullableTests
{
    [Fact]
    public void ToNullable_WithSome_ReturnsValue()
    {
        // Arrange (Given)
        var maybe = Maybe.Some(42);

        // Act (When)
        int? value = maybe.ToNullable();

        // Assert (Then)
        Assert.Equal(42, value);
    }

    [Fact]
    public void ToNullable_WithSomeDefaultValue_ReturnsValue()
    {
        // Arrange (Given)
        var maybe = Maybe.Some(0);

        // Act (When)
        int? value = maybe.ToNullable();

        // Assert (Then)
        Assert.Equal(0, value);
    }

    [Fact]
    public void ToNullable_WithNone_ReturnsNull()
    {
        // Arrange (Given)
        var maybe = Maybe.None<int>();

        // Act (When)
        int? value = maybe.ToNullable();

        // Assert (Then)
        Assert.Null(value);
    }

    [Theory]
    [InlineData(42)]
    [InlineData(0)]
    public void ToMaybe_WithValue_ReturnsSome(int expected)
    {
        // Arrange (Given)
        int? value = expected;

        // Act (When)
        var maybe = value.ToMaybe();

        // Assert (Then)
        maybe.ShouldBe()
             .Some()
             .And(actual => Assert.Equal(expected, actual));
    }

    [Fact]
    public void ToMaybe_WithNull_ReturnsNone()
    {
        // Arrange (Given)
        int? value = null;

        // Act (When)
        var maybe = value.ToMaybe();

        // Assert (Then)
        maybe.ShouldBe()
             .None();
    }
}
