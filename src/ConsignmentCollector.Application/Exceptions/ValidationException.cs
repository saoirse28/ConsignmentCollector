namespace ConsignmentCollector.Application.Exceptions;

/// <summary>
/// Thrown when validation of a request fails.
/// </summary>
public sealed class ValidationException : Exception
{
    public IDictionary<string, string[]> Errors { get; }

    public ValidationException(IDictionary<string, string[]> errors)
        : base("One or more validation errors occurred.")
    {
        Errors = errors;
    }

    public ValidationException(string field, string error)
        : this(new Dictionary<string, string[]>
        {
            [field] = [error]
        })
    {
    }
}
