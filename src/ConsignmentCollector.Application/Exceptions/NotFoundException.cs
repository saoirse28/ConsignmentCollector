namespace ConsignmentCollector.Application.Exceptions;

/// <summary>
/// Thrown when a requested entity is not found.
/// </summary>
public sealed class NotFoundException : Exception
{
    public NotFoundException(string entityName, object key)
        : base($"{entityName} with identifier '{key}' was not found.")
    {
    }
}
