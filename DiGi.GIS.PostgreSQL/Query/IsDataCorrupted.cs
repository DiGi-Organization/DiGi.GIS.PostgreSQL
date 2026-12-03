using Npgsql;
using System;

namespace DiGi.GIS.PostgreSQL
{
    public static partial class Query
    {
        /// <summary>
        /// Determines whether an exception is the server reporting stored data it cannot read - SQLSTATE <c>XX001</c> (<see cref="PostgresErrorCodes.DataCorrupted"/>: <c>compressed pglz data is corrupt</c>, <c>unexpected chunk number</c>, <c>missing chunk number</c>, <c>invalid page in block</c>) or <c>XX002</c> (<see cref="PostgresErrorCodes.IndexCorrupted"/>), DiGi.GIS.PostgreSQL#178.
        /// <para>Such an error is scoped to the rows it was raised on: the connection stays usable and a retry or a read of other rows can succeed, unlike a lost connection, a timeout or a cancellation, which this answers false for. The exception and its inner exceptions are searched, so a wrapped server error is found too.</para>
        /// </summary>
        /// <param name="exception">The exception to test. This value can be null.</param>
        /// <returns>True when the exception, or one of its inner exceptions, is a <see cref="PostgresException"/> with SQLSTATE <c>XX001</c> or <c>XX002</c>; otherwise, false.</returns>
        public static bool IsDataCorrupted(this Exception? exception)
        {
            for (Exception? exception_Current = exception; exception_Current is not null; exception_Current = exception_Current.InnerException)
            {
                if (exception_Current is PostgresException postgresException && (postgresException.SqlState == PostgresErrorCodes.DataCorrupted || postgresException.SqlState == PostgresErrorCodes.IndexCorrupted))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
