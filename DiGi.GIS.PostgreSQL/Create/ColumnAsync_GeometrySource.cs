using Npgsql;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.GIS.PostgreSQL
{
    public static partial class Create
    {
        /// <summary>
        /// Asynchronously adds the nullable <c>geometry_source</c> column to <c>building_2d</c> when the table exists and does not have it yet (DiGi-Organization/DiGi.GIS.PostgreSQL#165).
        /// <para>A column added to a partitioned parent reaches every partition, existing and future. <c>ALTER TABLE</c> takes an exclusive lock on the table even when the column is there, so the catalog is read first and the statement runs only when the column is missing. It is idempotent and joins the transaction the connection is in, if any.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The <see cref="NpgsqlConnection"/> instance used to execute the command.</param>
        /// <param name="commandTimeout">The timeout in seconds for the execution of the command. A value of 0 disables the timeout.</param>
        /// <param name="cancellationToken">The <see cref="CancellationToken"/> to monitor for cancellation requests.</param>
        /// <returns>A task that represents the asynchronous operation. The task result is true if the statement succeeded; otherwise, false.</returns>
        public static async Task<bool> ColumnAsync_GeometrySource(this NpgsqlConnection? npgsqlConnection, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return false;
            }

            string commandText = $@"
                DO $$
                BEGIN
                    IF to_regclass('{Constants.TableName.Building2D}') IS NOT NULL AND NOT EXISTS (SELECT 1 FROM pg_attribute WHERE attrelid = to_regclass('{Constants.TableName.Building2D}') AND attname = 'geometry_source' AND NOT attisdropped) THEN
                        ALTER TABLE {Constants.TableName.Building2D} ADD COLUMN IF NOT EXISTS geometry_source SMALLINT;
                    END IF;
                END $$;
                ";

            try
            {
                await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
                npgsqlCommand.CommandTimeout = commandTimeout;

                await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
                return true;
            }
            catch (NpgsqlException npgsqlException)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "{Type}: column geometry_source could not be added to {TableName}: {Message}", nameof(ColumnAsync_GeometrySource), Constants.TableName.Building2D, npgsqlException.Message);
                return false;
            }
        }
    }
}
