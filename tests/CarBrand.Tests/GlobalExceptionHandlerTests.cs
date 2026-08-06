using System.Text.Json;
using CarBrand.Api.ExceptionHandling;
using CarBrand.Application;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;

namespace CarBrand.Tests;

public class GlobalExceptionHandlerTests
{
    private static async Task<(bool handled, ProblemDetails? problemDetails)> HandleAsync(Exception exception)
    {
        var handler = new GlobalExceptionHandler(NullLogger<GlobalExceptionHandler>.Instance);

        var httpContext = new DefaultHttpContext();
        httpContext.Request.Method = "GET";
        httpContext.Request.Path = "/api/CarBrand";
        var responseBody = new MemoryStream();
        httpContext.Response.Body = responseBody;

        var handled = await handler.TryHandleAsync(httpContext, exception, CancellationToken.None);

        responseBody.Seek(0, SeekOrigin.Begin);
        var problemDetails = await JsonSerializer.DeserializeAsync<ProblemDetails>(responseBody, new JsonSerializerOptions(JsonSerializerDefaults.Web));

        return (handled, problemDetails);
    }

    [Fact]
    public async Task TryHandleAsync_WithUnexpectedException_ShouldReturn500ProblemDetails()
    {
        var (handled, problemDetails) = await HandleAsync(new InvalidOperationException("boom"));

        Assert.True(handled);
        Assert.NotNull(problemDetails);
        Assert.Equal(StatusCodes.Status500InternalServerError, problemDetails!.Status);
        Assert.Equal("/api/CarBrand", problemDetails.Instance);
    }

    [Fact]
    public async Task TryHandleAsync_WithCarBrandNameAlreadyExistsException_ShouldReturn409ProblemDetails()
    {
        var (handled, problemDetails) = await HandleAsync(new CarBrandNameAlreadyExistsException("Toyota"));

        Assert.True(handled);
        Assert.NotNull(problemDetails);
        Assert.Equal(StatusCodes.Status409Conflict, problemDetails!.Status);
        Assert.Contains("Toyota", problemDetails.Title);
    }
}
