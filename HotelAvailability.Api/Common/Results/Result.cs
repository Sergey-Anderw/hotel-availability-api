namespace HotelAvailability.Api.Common.Results;

public class Result
{
    protected Result(bool isSuccess, IReadOnlyList<Error> errors)
    {
        IsSuccess = isSuccess;
        Errors = errors;
    }

    public bool IsSuccess { get; }

    public bool IsFailure => !IsSuccess;

    public IReadOnlyList<Error> Errors { get; }

    public static Result Success() => new(true, []);

    public static Result Failure(Error error) => new(false, [error]);

    public static Result Failure(IReadOnlyList<Error> errors) => new(false, errors);
}

public sealed class Result<T> : Result
{
    private readonly T? value;

    private Result(T value)
        : base(true, [])
    {
        this.value = value;
    }

    private Result(IReadOnlyList<Error> errors)
        : base(false, errors)
    {
    }

    public T Value => IsSuccess
        ? value!
        : throw new InvalidOperationException("Cannot access the value of a failed result.");

    public static Result<T> Success(T value) => new(value);

    public new static Result<T> Failure(Error error) => new([error]);

    public new static Result<T> Failure(IReadOnlyList<Error> errors) => new(errors);
}

public sealed record Error(
    ErrorType Type,
    string Code,
    string Message,
    string? PropertyName = null);

public enum ErrorType
{
    Validation,
    NotFound,
    NotImplemented,
    Unexpected
}
