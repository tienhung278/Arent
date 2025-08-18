namespace Arent.HealthManagement.Application.Common;

public class Result
{
    protected Result(bool isSuccess, string error)
    {
        IsSuccess = isSuccess;
        Error = error;
        Errors = new List<string>();
    }

    protected Result(bool isSuccess, List<string> errors)
    {
        IsSuccess = isSuccess;
        Errors = errors ?? new List<string>();
        Error = Errors.FirstOrDefault() ?? string.Empty;
    }

    public bool IsSuccess { get; }
    public string Error { get; }
    public List<string> Errors { get; }

    public static Result Success()
    {
        return new Result(true, string.Empty);
    }

    public static Result Failure(string error)
    {
        return new Result(false, error);
    }

    public static Result Failure(List<string> errors)
    {
        return new Result(false, errors);
    }
}

public class Result<T> : Result
{
    protected Result(T value, bool isSuccess, string error) : base(isSuccess, error)
    {
        Value = value;
    }

    protected Result(T value, bool isSuccess, List<string> errors) : base(isSuccess, errors)
    {
        Value = value;
    }

    public T? Value { get; }

    public static Result<T> Success(T value)
    {
        return new Result<T>(value, true, string.Empty);
    }

    public new static Result<T> Failure(string error)
    {
        return new Result<T>(default, false, error);
    }

    public new static Result<T> Failure(List<string> errors)
    {
        return new Result<T>(default, false, errors);
    }
}