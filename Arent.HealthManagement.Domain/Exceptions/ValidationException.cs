namespace Arent.HealthManagement.Domain.Exceptions;

public class ValidationException : Exception
{
    public ValidationException(string error) : base(error)
    {
        Errors = new List<string> { error };
    }

    public ValidationException(IEnumerable<string> errors) : base("Validation failed")
    {
        Errors = new List<string>(errors);
    }

    public IReadOnlyList<string> Errors { get; }
}