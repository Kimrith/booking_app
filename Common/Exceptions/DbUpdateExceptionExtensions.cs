using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace booking_app.Common.Exceptions;

public static class DbUpdateExceptionExtensions
{
    private const int UniqueIndexViolation = 2601;
    private const int UniqueConstraintViolation = 2627;

    public static bool IsUniqueConstraintViolation(this DbUpdateException exception)
    {
        return exception.GetBaseException() is SqlException
        {
            Number: UniqueIndexViolation or UniqueConstraintViolation
        };
    }
}
