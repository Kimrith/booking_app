namespace booking_app.Common.Exceptions;

public sealed class AlreadyExistsException : Exception
{
    public AlreadyExistsException(string message)
        : base(message)
    {
    }

    public AlreadyExistsException(string entityName, string field)
        : base($"{entityName} with the same {field} already exists.")
    {
    }

    public AlreadyExistsException(string entityName, string field, object? value)
        : base($"{entityName} with {field} '{value}' already exists.")
    {
    }

    public static AlreadyExistsException For<TEntity>(string? field = null)
    {
        var entityName = typeof(TEntity).Name;
        return string.IsNullOrWhiteSpace(field)
            ? new AlreadyExistsException($"{entityName} already exists.")
            : new AlreadyExistsException(entityName, field);
    }

    public static AlreadyExistsException For<TEntity>(string field, object? value)
    {
        return new AlreadyExistsException(typeof(TEntity).Name, field, value);
    }
}
