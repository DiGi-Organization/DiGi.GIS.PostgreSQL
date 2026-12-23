using Npgsql;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.GIS.PostgreSQL
{
    public static partial class Create
    {
        /// <summary>
        /// Asynchronously creates the building model table of one detail level with its nullable <c>content_hash</c> column, and adds the column to a table that does not have it yet.
        /// <para>A column added to the partitioned parent reaches every partition, existing and future. The column is added only when it is missing, because <c>ALTER TABLE</c> takes an exclusive lock on the table and every write runs this method. Every statement is idempotent.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The <see cref="NpgsqlConnection"/> instance used to execute the command.</param>
        /// <param name="tableName">The name of the building model table.</param>
        /// <param name="commandTimeout">The timeout in seconds for the execution of the command. A value of 0 disables the timeout.</param>
        /// <param name="cancellationToken">The <see cref="CancellationToken"/> to monitor for cancellation requests.</param>
        /// <returns>A task that represents the asynchronous operation. The task result is true if the table and the column exist afterwards; otherwise, false.</returns>
        public static async Task<bool> TableAsync_BuildingModel(this NpgsqlConnection? npgsqlConnection, string tableName, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return false;
            }

            bool succeeded = await npgsqlConnection.TableAsync_Building2DReferencedObject(tableName, commandTimeout, cancellationToken);

            return succeeded && await npgsqlConnection.ColumnAsync_ContentHash(tableName, commandTimeout, cancellationToken);
        }
    }
}