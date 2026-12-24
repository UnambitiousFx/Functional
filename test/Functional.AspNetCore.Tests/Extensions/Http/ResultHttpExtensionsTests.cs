using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using UnambitiousFx.Functional.AspNetCore.Http;
using UnambitiousFx.Functional.AspNetCore.Mappers;
using UnambitiousFx.Functional.Failures;
using IHttpResult = Microsoft.AspNetCore.Http.IResult;

namespace UnambitiousFx.Functional.AspNetCore.Tests.Extensions.Http;

public class ResultHttpExtensionsTests
{
    [Fact]
    public async Task AsHttpBuilder_WithSuccessResult_ReturnsNoContentStatusCode()
    {
        // Arrange (Given)
        var result = Result.Success();

        // Act (When)
        var httpResult = await result.AsHttpBuilder();

        // Assert (Then)
        Assert.Equal(StatusCodes.Status204NoContent, GetStatusCode(httpResult));
    }

    [Fact]
    public async Task AsHttpBuilder_WithSuccessResultAndStatusCode200_ReturnsStatusCode200()
    {
        // Arrange (Given)
        var result = Result.Success();

        // Act (When)
        var httpResult = await result.AsHttpBuilder()
                                     .WithStatusCode(StatusCodes.Status200OK);

        // Assert (Then)
        Assert.Equal(StatusCodes.Status200OK, GetStatusCode(httpResult));
    }

    [Fact]
    public async Task AsHttpBuilder_WithValidationFailure_ReturnsMappedStatusCode422()
    {
        // Arrange (Given)
        var result = Result.Failure(new ValidationFailure(["Invalid input"]));

        // Act (When)
        var httpResult = await result.AsHttpBuilder();

        // Assert (Then)
        Assert.Equal(StatusCodes.Status422UnprocessableEntity, GetStatusCode(httpResult));
    }

    [Fact]
    public async Task AsHttpBuilder_WithDefaultResult_ReturnsProblemDetailsWithStatusCode500()
    {
        // Arrange (Given)
        var result = default(Result<int>);

        // Act (When)
        var httpResult = await result.AsHttpBuilder();

        // Assert (Then)
        Assert.Equal(StatusCodes.Status500InternalServerError, GetStatusCode(httpResult));
        var body    = Assert.IsAssignableFrom<IValueHttpResult>(UnwrapWrappedResult(httpResult));
        var problem = Assert.IsType<ProblemDetails>(body.Value);
        Assert.Equal(StatusCodes.Status500InternalServerError, problem.Status);
    }

    [Fact]
    public async Task AsHttpBuilder_WithGenericSuccessResult_ReturnsOkWithOriginalValue()
    {
        // Arrange (Given)
        var result = Result.Success(42);

        // Act (When)
        var httpResult = await result.AsHttpBuilder();

        // Assert (Then)
        var ok = Assert.IsType<Ok<int>>(UnwrapWrappedResult(httpResult));
        Assert.Equal(42, ok.Value);
    }

    [Fact]
    public async Task AsHttpBuilder_WithFormatter_FormatsResponseBodyValue()
    {
        // Arrange (Given)
        var result = Result.Success(42);

        // Act (When)
        var httpResult = await result.AsHttpBuilder()
                                     .WithResponseFormatter(v => new ResponseDto(v.ToString()));

        // Assert (Then)
        var ok = Assert.IsType<Ok<ResponseDto>>(UnwrapWrappedResult(httpResult));
        Assert.NotNull(ok.Value);
        Assert.Equal("42", ok.Value!.Value);
    }

    [Fact]
    public async Task AsHttpBuilder_AsCreated_WithGenericSuccessResult_ReturnsCreatedWithLocationAndValue()
    {
        // Arrange (Given)
        var result = Result.Success(42);

        // Act (When)
        var httpResult = await result.AsHttpBuilder()
                                     .AsCreated(v => $"/items/{v}");

        // Assert (Then)
        var created = Assert.IsType<Created<int>>(UnwrapWrappedResult(httpResult));
        Assert.Equal("/items/42", created.Location);
        Assert.Equal(42, created.Value);
    }

    [Fact]
    public async Task AsHttpBuilder_WithCustomMapper_AppliesMappedStatusCode()
    {
        // Arrange (Given)
        var result = Result.Failure<int>(new CustomFailure(418, "Teapot"));

        // Act (When)
        var httpResult = await result.AsHttpBuilder(new CustomStatusCodeMapper());

        // Assert (Then)
        Assert.Equal(418, GetStatusCode(httpResult));
    }

    [Fact]
    public async Task AsHttpBuilder_WithHeader_StoresHeaderMetadata()
    {
        // Arrange (Given)
        var result = Result.Success();

        // Act (When)
        var httpResult = await result.AsHttpBuilder()
                                     .WithHeader("X-Trace-Id", "abc");
        var headers = GetWrappedHeaders(httpResult);

        // Assert (Then)
        Assert.NotNull(headers);
        Assert.Equal("abc", headers!["X-Trace-Id"]);
    }

    [Fact]
    public async Task ValueTaskResult_AsHttpBuilder_WithGenericSuccessResult_ReturnsOkWithOriginalValue()
    {
        // Arrange (Given)
        var resultTask = ValueTask.FromResult(Result.Success(42));

        // Act (When)
        var httpResult = await resultTask.AsHttpBuilder();

        // Assert (Then)
        var ok = Assert.IsType<Ok<int>>(UnwrapWrappedResult(httpResult));
        Assert.Equal(42, ok.Value);
    }

    [Fact]
    public async Task ValueTaskResult_AsHttpBuilder_WithSuccessResult_ReturnsNoContentStatusCode()
    {
        // Arrange (Given)
        var resultTask = ValueTask.FromResult(Result.Success());

        // Act (When)
        var httpResult = await resultTask.AsHttpBuilder();

        // Assert (Then)
        Assert.Equal(StatusCodes.Status204NoContent, GetStatusCode(httpResult));
    }

    [Fact]
    public async Task AsHttpBuilder_WithHeader_CopiesExistingHeadersWhenChaining()
    {
        // Arrange (Given)
        var result = Result.Success();

        // Act (When)
        var httpResult = await result.AsHttpBuilder()
                                     .WithHeader("X-First", "one")
                                     .WithHeader("X-Second", "two");
        var headers = GetWrappedHeaders(httpResult);

        // Assert (Then)
        Assert.NotNull(headers);
        Assert.Equal("one",  headers!["X-First"]);
        Assert.Equal("two",  headers["X-Second"]);
    }

    [Fact]
    public async Task AsHttpBuilder_WithFailure_ReturnsUnauthorizedStatusCode()
    {
        // Arrange (Given)
        var result = Result.Failure(new Failure("unauthorized"));

        // Act (When)
        var httpResult = await result.AsHttpBuilder(new FixedBodyStatusMapper(401));

        // Assert (Then)
        Assert.Equal(StatusCodes.Status401Unauthorized, GetStatusCode(httpResult));
    }

    [Fact]
    public async Task AsHttpBuilder_WithFailure_ReturnsForbiddenStatusCode()
    {
        // Arrange (Given)
        var result = Result.Failure(new Failure("forbidden"));

        // Act (When)
        var httpResult = await result.AsHttpBuilder(new FixedBodyStatusMapper(403));

        // Assert (Then)
        Assert.Equal(StatusCodes.Status403Forbidden, GetStatusCode(httpResult));
    }

    [Fact]
    public async Task AsHttpBuilder_WithFailure_ReturnsConflictStatusCode()
    {
        // Arrange (Given)
        var result = Result.Failure(new Failure("conflict"));

        // Act (When)
        var httpResult = await result.AsHttpBuilder(new FixedBodyStatusMapper(409));

        // Assert (Then)
        Assert.Equal(StatusCodes.Status409Conflict, GetStatusCode(httpResult));
    }

    [Fact]
    public async Task AsHttpBuilder_WithFailure_ReturnsInternalServerErrorStatusCode()
    {
        // Arrange (Given)
        var result = Result.Failure(new Failure("server error"));

        // Act (When)
        var httpResult = await result.AsHttpBuilder(new FixedBodyStatusMapper(500));

        // Assert (Then)
        Assert.Equal(StatusCodes.Status500InternalServerError, GetStatusCode(httpResult));
    }

    [Fact]
    public async Task AsHttpBuilder_WithFailure_ReturnsDefaultCustomStatusCode()
    {
        // Arrange (Given)
        var result = Result.Failure(new Failure("teapot"));

        // Act (When)
        var httpResult = await result.AsHttpBuilder(new FixedBodyStatusMapper(418));

        // Assert (Then)
        Assert.Equal(418, GetStatusCode(httpResult));
    }

    [Fact]
    public async Task AsHttpBuilder_GenericResult_WithCreatedStatusCodeAndNoLocationFactory_ReturnsCreatedStatusCode()
    {
        // Arrange (Given)
        var result = Result.Success(42);

        // Act (When)
        var httpResult = await result.AsHttpBuilder()
                                     .WithStatusCode(StatusCodes.Status201Created);

        // Assert (Then)
        Assert.Equal(StatusCodes.Status201Created, GetStatusCode(httpResult));
    }

    [Fact]
    public async Task AsHttpBuilder_GenericResult_WithAcceptedStatusCode_ReturnsAcceptedStatusCode()
    {
        // Arrange (Given)
        var result = Result.Success(42);

        // Act (When)
        var httpResult = await result.AsHttpBuilder()
                                     .WithStatusCode(StatusCodes.Status202Accepted);

        // Assert (Then)
        Assert.Equal(StatusCodes.Status202Accepted, GetStatusCode(httpResult));
    }

    [Fact]
    public async Task AsHttpBuilder_GenericResult_WithDefaultCustomStatusCode_ReturnsCustomStatusCode()
    {
        // Arrange (Given)
        var result = Result.Success(42);

        // Act (When)
        var httpResult = await result.AsHttpBuilder()
                                     .WithStatusCode(418);

        // Assert (Then)
        Assert.Equal(418, GetStatusCode(httpResult));
    }

    [Fact]
    public async Task AsHttpBuilder_GenericResult_WithHeader_CopiesExistingHeadersWhenChaining()
    {
        // Arrange (Given)
        var result = Result.Success(42);

        // Act (When)
        var httpResult = await result.AsHttpBuilder()
                                     .WithHeader("X-First", "one")
                                     .WithHeader("X-Second", "two");
        var headers = GetWrappedHeaders(httpResult);

        // Assert (Then)
        Assert.NotNull(headers);
        Assert.Equal("one", headers!["X-First"]);
        Assert.Equal("two", headers["X-Second"]);
    }

    [Fact]
    public async Task AsHttpBuilder_GenericResult_WithStatusCode_OverridesDefaultSuccessCode()
    {
        // Arrange (Given)
        var result = Result.Success(42);

        // Act (When)
        var httpResult = await result.AsHttpBuilder()
                                     .WithStatusCode(StatusCodes.Status204NoContent);

        // Assert (Then)
        Assert.Equal(StatusCodes.Status204NoContent, GetStatusCode(httpResult));
    }

    private static int GetStatusCode(IHttpResult result)
    {
        var inner = UnwrapWrappedResult(result);

        return inner switch
        {
            IStatusCodeHttpResult { StatusCode: { } statusCode } => statusCode,
            ForbidHttpResult _ => StatusCodes.Status403Forbidden,
            _ => throw new InvalidOperationException($"Unable to resolve status code for {inner.GetType().Name}")
        };
    }

    private static IHttpResult UnwrapWrappedResult(IHttpResult result)
    {
        // Deferred results pick the registered mapper/policy at execution; resolve without services.
        if (result is UnambitiousFx.Functional.AspNetCore.Http.DeferredHttpResult deferred) {
            result = deferred.Resolve(new Microsoft.AspNetCore.Http.DefaultHttpContext());
        }
        var innerField = result.GetType().GetField("_inner", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        return innerField?.GetValue(result) as IHttpResult ?? result;
    }

    private static IReadOnlyDictionary<string, string>? GetWrappedHeaders(IHttpResult result)
    {
        if (result is UnambitiousFx.Functional.AspNetCore.Http.DeferredHttpResult deferred) {
            result = deferred.Resolve(new Microsoft.AspNetCore.Http.DefaultHttpContext());
        }

        var headersField = result.GetType().GetField("_headers", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        return headersField?.GetValue(result) as IReadOnlyDictionary<string, string>;
    }

    private sealed record ResponseDto(string Value);

    private sealed record CustomFailure(int StatusCode, string Message) : Failure(Message);

    private sealed class CustomStatusCodeMapper : IFailureHttpMapper
    {
        public FailureHttpResponse? GetFailureResponse(IFailure failure)
        {
            if (failure is not CustomFailure customFailure)
            {
                return null;
            }

            return new FailureHttpResponse
            {
                StatusCode = customFailure.StatusCode,
                Body = new ProblemDetails { Status = customFailure.StatusCode, Detail = customFailure.Message }
            };
        }
    }

    private sealed class FixedBodyStatusMapper(int statusCode) : IFailureHttpMapper
    {
        public FailureHttpResponse? GetFailureResponse(IFailure failure)
        {
            return new FailureHttpResponse
            {
                StatusCode = statusCode,
                Body       = new { Error = "error" }
            };
        }
    }
}
