namespace PocketStore.Application.Common.Exceptions;

/// <summary>Base type for application errors that the API maps to an HTTP status.</summary>
public abstract class AppException : Exception
{
    /// <summary>Initializes a new instance of the <see cref="AppException"/> class.</summary>
    /// <param name="message">A message safe to show to API clients.</param>
    protected AppException(string message)
        : base(message)
    {
    }
}

/// <summary>The resource does not exist or does not belong to the caller (HTTP 404).</summary>
public sealed class NotFoundException : AppException
{
    /// <summary>Initializes a new instance of the <see cref="NotFoundException"/> class.</summary>
    /// <param name="resource">The kind of resource that was not found.</param>
    public NotFoundException(string resource)
        : base($"{resource} was not found.")
    {
    }
}

/// <summary>The request conflicts with the current state, such as stock or a unique value (HTTP 409).</summary>
public class ConflictException : AppException
{
    /// <summary>Initializes a new instance of the <see cref="ConflictException"/> class.</summary>
    /// <param name="message">A message safe to show to API clients.</param>
    public ConflictException(string message)
        : base(message)
    {
    }
}

/// <summary>A unique index rejected the write (HTTP 409); callers may resolve it, as checkout does for idempotency keys.</summary>
public sealed class DuplicateKeyException : ConflictException
{
    /// <summary>Initializes a new instance of the <see cref="DuplicateKeyException"/> class.</summary>
    public DuplicateKeyException()
        : base("A record with the same unique value already exists.")
    {
    }
}

/// <summary>The caller is not authenticated or the credentials are invalid (HTTP 401).</summary>
public sealed class UnauthorizedException : AppException
{
    /// <summary>Initializes a new instance of the <see cref="UnauthorizedException"/> class.</summary>
    /// <param name="message">A message safe to show to API clients.</param>
    public UnauthorizedException(string message)
        : base(message)
    {
    }
}

/// <summary>The caller is authenticated but not allowed to perform the action (HTTP 403).</summary>
public sealed class ForbiddenException : AppException
{
    /// <summary>Initializes a new instance of the <see cref="ForbiddenException"/> class.</summary>
    /// <param name="message">A message safe to show to API clients.</param>
    public ForbiddenException(string message)
        : base(message)
    {
    }
}

/// <summary>The mock payment was declined (HTTP 402).</summary>
public sealed class PaymentDeclinedException : AppException
{
    /// <summary>Initializes a new instance of the <see cref="PaymentDeclinedException"/> class.</summary>
    public PaymentDeclinedException()
        : base("The card payment was declined.")
    {
    }
}

/// <summary>A request value is invalid in a way only the service can detect (HTTP 400).</summary>
public sealed class RequestValidationException : AppException
{
    /// <summary>Initializes a new instance of the <see cref="RequestValidationException"/> class.</summary>
    /// <param name="field">The request field that is invalid.</param>
    /// <param name="message">A message safe to show to API clients.</param>
    public RequestValidationException(string field, string message)
        : base(message)
    {
        Field = field;
    }

    /// <summary>Gets the request field that is invalid.</summary>
    public string Field { get; }
}
