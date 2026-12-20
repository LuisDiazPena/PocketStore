using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using PocketStore.Application.Common.Exceptions;
using PocketStore.Domain.Exceptions;

namespace PocketStore.WebApi.Errors;

/// <summary>Maps application and domain exceptions to RFC 7807 responses (§6). Unknown errors become a generic 500.</summary>
/// <param name="problemDetails">Writes ProblemDetails with the trace id.</param>
/// <param name="environment">Host environment; exception details are shown only in Development.</param>
/// <param name="logger">Logger; only unexpected errors are logged, and never with request data.</param>
public sealed class ApiExceptionHandler(
    IProblemDetailsService problemDetails,
    IHostEnvironment environment,
    ILogger<ApiExceptionHandler> logger) : IExceptionHandler
{
    /// <inheritdoc />
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(httpContext);
        ArgumentNullException.ThrowIfNull(exception);
        if (exception is OperationCanceledException && httpContext.RequestAborted.IsCancellationRequested)
        {
            // The client went away; there is nobody to answer.
            return true;
        }

        var problem = Map(exception);
        if (problem.Status == StatusCodes.Status500InternalServerError)
        {
            logger.LogError(exception, "Unhandled exception for {Method} {Path}", httpContext.Request.Method, httpContext.Request.Path);
            if (environment.IsDevelopment())
            {
                problem.Extensions["exception"] = exception.ToString();
            }
        }

        httpContext.Response.StatusCode = problem.Status ?? StatusCodes.Status500InternalServerError;
        return await problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = problem,
        });
    }

    private static ProblemDetails Map(Exception exception) => exception switch
    {
        RequestValidationException e => Validation(e.Field, e.Message),
        FluentValidation.ValidationException e => new ValidationProblemDetails(
            e.Errors.GroupBy(f => f.PropertyName).ToDictionary(g => g.Key, g => g.Select(f => f.ErrorMessage).ToArray()))
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "One or more validation errors occurred.",
        },
        NotFoundException e => Problem(StatusCodes.Status404NotFound, "Not found", e.Message),
        ConflictException e => Problem(StatusCodes.Status409Conflict, "Conflict", e.Message),
        InvalidStatusTransitionException e => Problem(StatusCodes.Status409Conflict, "Invalid status transition", e.Message),
        InsufficientStockException e => Problem(StatusCodes.Status409Conflict, "Insufficient stock", e.Message),
        PaymentDeclinedException e => Problem(StatusCodes.Status402PaymentRequired, "Payment declined", e.Message),
        UnauthorizedException e => Problem(StatusCodes.Status401Unauthorized, "Unauthorized", e.Message),
        ForbiddenException e => Problem(StatusCodes.Status403Forbidden, "Forbidden", e.Message),
        CouponNotApplicableException e => Validation("couponCode", e.Message),
        DomainException e => Problem(StatusCodes.Status400BadRequest, "Invalid request", e.Message),
        BadHttpRequestException e => Problem(e.StatusCode, "Bad request", "The request could not be read."),
        _ => Problem(StatusCodes.Status500InternalServerError, "Server error", "An unexpected error occurred."),
    };

    private static ProblemDetails Problem(int status, string title, string detail) =>
        new() { Status = status, Title = title, Detail = detail };

    private static ValidationProblemDetails Validation(string field, string message) =>
        new(new Dictionary<string, string[]> { [ToCamelCase(field)] = [message] })
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "One or more validation errors occurred.",
            Detail = message,
        };

    private static string ToCamelCase(string field) =>
        string.IsNullOrEmpty(field) ? field : char.ToLowerInvariant(field[0]) + field[1..];
}
