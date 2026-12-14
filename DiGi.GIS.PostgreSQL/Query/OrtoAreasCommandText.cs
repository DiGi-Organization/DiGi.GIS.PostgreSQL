namespace DiGi.GIS.PostgreSQL
{
    public static partial class Query
    {
        /// <summary>
        /// Builds the statement of <see cref="Classes.OrtoAreaPostgreSQLConverter.GetOrtoAreasAsync(Npgsql.NpgsqlConnection?, int, System.Threading.CancellationToken)"/>: every stored test area, ordered by its invariant location key.
        /// <para>The registry holds a handful of hand-chosen test areas, so the statement reads the table whole; the <c>object</c> column is read with its cells, exactly as <see cref="OrtoAreaByKeyCommandText"/> reads one area. The order makes repeated reads, and an export assembled from them, deterministic.</para>
        /// <para>Parameters: none.</para>
        /// </summary>
        /// <returns>The statement.</returns>
        public static string OrtoAreasCommandText()
        {
            return $@"
                SELECT object
                FROM {Constants.TableName.OrtoArea}
                ORDER BY area_key;";
        }
    }
}
