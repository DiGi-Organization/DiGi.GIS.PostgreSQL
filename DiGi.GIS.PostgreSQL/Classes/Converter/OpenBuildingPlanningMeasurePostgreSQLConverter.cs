using DiGi.GIS.PostgreSQL.Enums;
using DiGi.GIS.PostgreSQL.Interfaces;
using DiGi.PostgreSQL.Classes;
using Npgsql;
using NpgsqlTypes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.GIS.PostgreSQL.Classes
{
    /// <summary>
    /// Stores and reads the planning measures of BDOT10k and the open building datasets (<c>building_dataset_planning_measure</c>, DiGi.GIS.PostgreSQL#128; paper 01, result block 5), on the Storage database.
    /// <para>The measures are computed by <see cref="PostgreSQLOpenBuildingPlanningMeasureTask"/> and only read here afterwards: a nearest-building search over a county is too heavy to run for each request.</para>
    /// </summary>
    public class OpenBuildingPlanningMeasurePostgreSQLConverter : PostgreSQLConverter<OpenBuildingPlanningMeasureResult>, IGISPostgreSQLConverter
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="OpenBuildingPlanningMeasurePostgreSQLConverter"/> class.
        /// </summary>
        /// <param name="connectionData">The <see cref="ConnectionData"/> of the Storage database. This value can be null.</param>
        public OpenBuildingPlanningMeasurePostgreSQLConverter(ConnectionData? connectionData)
            : base(connectionData)
        {
        }

        /// <summary>
        /// Asynchronously replaces the stored rows of one dataset and minimum area for the county parts of a group.
        /// <para>One transaction: the rows of that dataset and minimum area under those county parts are deleted - never a <c>TRUNCATE</c>, because every dataset and parameter set shares a county's partition - and the new ones are copied in. A failure or a stop rolls the delete back. The partitions are created before the transaction opens.</para>
        /// </summary>
        /// <param name="datasetKey">The dataset key, or <c>bdot10k</c>.</param>
        /// <param name="countyIds">The county parts of the group; every row must be filed under one of them.</param>
        /// <param name="minArea">The minimum area the rows were computed with.</param>
        /// <param name="openBuildingPlanningMeasureResults">The rows of the group.</param>
        /// <param name="commandTimeout">The timeout in seconds for the execution of each command. A value of 0 disables the timeout.</param>
        /// <param name="cancellationToken">The <see cref="CancellationToken"/> to monitor for cancellation requests.</param>
        /// <returns>A task whose result is the number of rows written, or null when an argument is missing, a row is filed outside the group or carries another dataset or minimum area, or the schema could not be prepared.</returns>
        public async Task<long?> ReplaceAsync(string? datasetKey, IEnumerable<int>? countyIds, double minArea, IEnumerable<OpenBuildingPlanningMeasureResult>? openBuildingPlanningMeasureResults, int commandTimeout = 600, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(datasetKey) || countyIds is null || openBuildingPlanningMeasureResults is null)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "{Type}: nothing was replaced - no dataset key, county group or rows", nameof(OpenBuildingPlanningMeasurePostgreSQLConverter));
                return null;
            }

            List<int> countyIds_Sorted = [.. countyIds.Distinct().OrderBy(x => x)];
            if (countyIds_Sorted.Count == 0)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "{Type}: nothing was replaced - the county group is empty", nameof(OpenBuildingPlanningMeasurePostgreSQLConverter));
                return null;
            }

            HashSet<int> countyIds_Group = [.. countyIds_Sorted];
            Dictionary<int, List<OpenBuildingPlanningMeasureResult>> openBuildingPlanningMeasureResults_ByCountyId = [];
            foreach (OpenBuildingPlanningMeasureResult openBuildingPlanningMeasureResult in openBuildingPlanningMeasureResults)
            {
                if (openBuildingPlanningMeasureResult is null)
                {
                    continue;
                }

                // A row outside the group, or of another dataset or minimum area, would survive its own next replace.
                if (!countyIds_Group.Contains(openBuildingPlanningMeasureResult.CountyId) || !string.Equals(openBuildingPlanningMeasureResult.DatasetKey, datasetKey, StringComparison.Ordinal) || openBuildingPlanningMeasureResult.MinArea != minArea)
                {
                    Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "{Type}: nothing was replaced - a row of county part {CountyId} and dataset {DatasetKey} does not belong to this replace", nameof(OpenBuildingPlanningMeasurePostgreSQLConverter), openBuildingPlanningMeasureResult.CountyId, openBuildingPlanningMeasureResult.DatasetKey ?? "(null)");
                    return null;
                }

                if (!openBuildingPlanningMeasureResults_ByCountyId.TryGetValue(openBuildingPlanningMeasureResult.CountyId, out List<OpenBuildingPlanningMeasureResult>? openBuildingPlanningMeasureResults_County))
                {
                    openBuildingPlanningMeasureResults_County = [];
                    openBuildingPlanningMeasureResults_ByCountyId[openBuildingPlanningMeasureResult.CountyId] = openBuildingPlanningMeasureResults_County;
                }

                openBuildingPlanningMeasureResults_County.Add(openBuildingPlanningMeasureResult);
            }

            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);

            if (!await Create.TableAsync_BuildingDatasetPlanningMeasure(npgsqlConnection, commandTimeout, cancellationToken))
            {
                return null;
            }

            foreach (int countyId in countyIds_Sorted)
            {
                if (!await Create.TableAsync_BuildingDatasetPlanningMeasure_Partition(npgsqlConnection, countyId, commandTimeout, cancellationToken))
                {
                    return null;
                }
            }

            long result = 0;

            await using NpgsqlTransaction npgsqlTransaction = await npgsqlConnection.BeginTransactionAsync(cancellationToken);

            string commandText_Delete = $@"
                DELETE FROM {Constants.TableName.BuildingDatasetPlanningMeasure}
                WHERE county_id = ANY(@county_ids)
                    AND dataset_key = @dataset_key
                    AND min_area = @min_area;";

            await using (NpgsqlCommand npgsqlCommand_Delete = new(commandText_Delete, npgsqlConnection, npgsqlTransaction))
            {
                npgsqlCommand_Delete.CommandTimeout = commandTimeout;
                npgsqlCommand_Delete.Parameters.Add(new NpgsqlParameter("county_ids", NpgsqlDbType.Array | NpgsqlDbType.Integer) { Value = countyIds_Sorted.ToArray() });
                npgsqlCommand_Delete.Parameters.Add(new NpgsqlParameter("dataset_key", NpgsqlDbType.Text) { Value = datasetKey });
                npgsqlCommand_Delete.Parameters.Add(new NpgsqlParameter("min_area", NpgsqlDbType.Double) { Value = minArea });

                await npgsqlCommand_Delete.ExecuteNonQueryAsync(cancellationToken);
            }

            foreach (int countyId in countyIds_Sorted)
            {
                if (!openBuildingPlanningMeasureResults_ByCountyId.TryGetValue(countyId, out List<OpenBuildingPlanningMeasureResult>? openBuildingPlanningMeasureResults_County))
                {
                    continue;
                }

                string commandText_Copy = $@"
                    COPY {Constants.TableName.BuildingDatasetPlanningMeasure}_{countyId} (county_id, dataset_key, dataset_id, unit_type, unit_id, cell_size, cell_x, cell_y, min_area, max_search_distance, unit_area, coverage, building_count, footprint_area, nn_count, nn_beyond_count, nn_edge_count, nn_zero_count, nn_median, nn_p10, nn_p90, nn_nontouching_median, nn_histogram, lod2_building_count, lod2_footprint_area, lod2_roof_area)
                    FROM STDIN (FORMAT BINARY)";

                await using NpgsqlBinaryImporter npgsqlBinaryImporter = await npgsqlConnection.BeginBinaryImportAsync(commandText_Copy, cancellationToken);
                npgsqlBinaryImporter.Timeout = TimeSpan.FromSeconds(commandTimeout);

                foreach (OpenBuildingPlanningMeasureResult openBuildingPlanningMeasureResult in openBuildingPlanningMeasureResults_County)
                {
                    await npgsqlBinaryImporter.StartRowAsync(cancellationToken);

                    async Task WriteAsync<TValue>(TValue? value, NpgsqlDbType npgsqlDbType) where TValue : struct
                    {
                        if (value is TValue value_Temp)
                        {
                            await npgsqlBinaryImporter.WriteAsync(value_Temp, npgsqlDbType, cancellationToken);
                        }
                        else
                        {
                            await npgsqlBinaryImporter.WriteNullAsync(cancellationToken);
                        }
                    }

                    await npgsqlBinaryImporter.WriteAsync(openBuildingPlanningMeasureResult.CountyId, NpgsqlDbType.Integer, cancellationToken);
                    await npgsqlBinaryImporter.WriteAsync(datasetKey, NpgsqlDbType.Text, cancellationToken);
                    await WriteAsync(openBuildingPlanningMeasureResult.DatasetId, NpgsqlDbType.Integer);
                    await npgsqlBinaryImporter.WriteAsync((short)openBuildingPlanningMeasureResult.UnitType, NpgsqlDbType.Smallint, cancellationToken);
                    await WriteAsync(openBuildingPlanningMeasureResult.UnitId, NpgsqlDbType.Integer);
                    await WriteAsync(openBuildingPlanningMeasureResult.CellSize, NpgsqlDbType.Integer);
                    await WriteAsync(openBuildingPlanningMeasureResult.CellX, NpgsqlDbType.Integer);
                    await WriteAsync(openBuildingPlanningMeasureResult.CellY, NpgsqlDbType.Integer);
                    await npgsqlBinaryImporter.WriteAsync(openBuildingPlanningMeasureResult.MinArea, NpgsqlDbType.Double, cancellationToken);
                    await npgsqlBinaryImporter.WriteAsync(openBuildingPlanningMeasureResult.MaxSearchDistance, NpgsqlDbType.Double, cancellationToken);
                    await npgsqlBinaryImporter.WriteAsync(openBuildingPlanningMeasureResult.UnitArea, NpgsqlDbType.Double, cancellationToken);
                    await npgsqlBinaryImporter.WriteAsync(openBuildingPlanningMeasureResult.Coverage, NpgsqlDbType.Double, cancellationToken);
                    await npgsqlBinaryImporter.WriteAsync(openBuildingPlanningMeasureResult.BuildingCount, NpgsqlDbType.Bigint, cancellationToken);
                    await npgsqlBinaryImporter.WriteAsync(openBuildingPlanningMeasureResult.FootprintArea, NpgsqlDbType.Double, cancellationToken);
                    await npgsqlBinaryImporter.WriteAsync(openBuildingPlanningMeasureResult.NearestCount, NpgsqlDbType.Bigint, cancellationToken);
                    await npgsqlBinaryImporter.WriteAsync(openBuildingPlanningMeasureResult.NearestBeyondCount, NpgsqlDbType.Bigint, cancellationToken);
                    await npgsqlBinaryImporter.WriteAsync(openBuildingPlanningMeasureResult.NearestEdgeCount, NpgsqlDbType.Bigint, cancellationToken);
                    await npgsqlBinaryImporter.WriteAsync(openBuildingPlanningMeasureResult.NearestZeroCount, NpgsqlDbType.Bigint, cancellationToken);
                    await WriteAsync(openBuildingPlanningMeasureResult.NearestMedian, NpgsqlDbType.Double);
                    await WriteAsync(openBuildingPlanningMeasureResult.NearestP10, NpgsqlDbType.Double);
                    await WriteAsync(openBuildingPlanningMeasureResult.NearestP90, NpgsqlDbType.Double);
                    await WriteAsync(openBuildingPlanningMeasureResult.NearestNonTouchingMedian, NpgsqlDbType.Double);

                    if (openBuildingPlanningMeasureResult.NearestHistogram is List<long> nearestHistogram)
                    {
                        await npgsqlBinaryImporter.WriteAsync(nearestHistogram.ToArray(), NpgsqlDbType.Array | NpgsqlDbType.Bigint, cancellationToken);
                    }
                    else
                    {
                        await npgsqlBinaryImporter.WriteNullAsync(cancellationToken);
                    }

                    await npgsqlBinaryImporter.WriteAsync(openBuildingPlanningMeasureResult.LoD2BuildingCount, NpgsqlDbType.Bigint, cancellationToken);
                    await npgsqlBinaryImporter.WriteAsync(openBuildingPlanningMeasureResult.LoD2FootprintArea, NpgsqlDbType.Double, cancellationToken);
                    await npgsqlBinaryImporter.WriteAsync(openBuildingPlanningMeasureResult.LoD2RoofArea, NpgsqlDbType.Double, cancellationToken);
                }

                result += (long)await npgsqlBinaryImporter.CompleteAsync(cancellationToken);
            }

            await npgsqlTransaction.CommitAsync(cancellationToken);

            return result;
        }

        /// <summary>
        /// Asynchronously reads stored rows of one kind of unit and one minimum area.
        /// </summary>
        /// <param name="datasetKeys">The dataset keys to read, <c>bdot10k</c> included where wanted; null reads every one stored.</param>
        /// <param name="countyIds">The county parts to read; null reads every one stored.</param>
        /// <param name="unitType">The kind of unit.</param>
        /// <param name="cellSize">The grid cell size in metres; required for grid cells, ignored otherwise.</param>
        /// <param name="minArea">The minimum area the rows were computed with.</param>
        /// <param name="commandTimeout">The timeout in seconds for the execution of the command. A value of 0 disables the timeout.</param>
        /// <param name="cancellationToken">The <see cref="CancellationToken"/> to monitor for cancellation requests.</param>
        /// <returns>A task whose result is the rows ordered by dataset, county part and unit, or null when no connection could be built, the unit kind is undefined, a grid is asked without a cell size or the table does not exist.</returns>
        public async Task<List<OpenBuildingPlanningMeasureResult>?> GetPlanningMeasureResultsAsync(IEnumerable<string>? datasetKeys, IEnumerable<int>? countyIds, PlanningMeasureUnitType unitType, int? cellSize = null, double minArea = 0, int commandTimeout = 600, CancellationToken cancellationToken = default)
        {
            if (unitType == PlanningMeasureUnitType.Undefined || (unitType == PlanningMeasureUnitType.GridCell && cellSize is null))
            {
                return null;
            }

            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);

            if (!await DiGi.PostgreSQL.Query.TableExistsAsync(npgsqlConnection, Constants.TableName.BuildingDatasetPlanningMeasure, cancellationToken: cancellationToken))
            {
                return null;
            }

            // One condition per scope that was given: never an "@x IS NULL OR …" on the partition key.
            List<string> conditions = ["unit_type = @unit_type", "min_area = @min_area"];

            await using NpgsqlCommand npgsqlCommand = new() { Connection = npgsqlConnection, CommandTimeout = commandTimeout };
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("unit_type", NpgsqlDbType.Smallint) { Value = (short)unitType });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("min_area", NpgsqlDbType.Double) { Value = minArea });

            if (unitType == PlanningMeasureUnitType.GridCell)
            {
                conditions.Add("cell_size = @cell_size");
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("cell_size", NpgsqlDbType.Integer) { Value = cellSize!.Value });
            }

            if (countyIds is not null)
            {
                conditions.Add("county_id = ANY(@county_ids)");
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("county_ids", NpgsqlDbType.Array | NpgsqlDbType.Integer) { Value = countyIds.Distinct().ToArray() });
            }

            if (datasetKeys is not null)
            {
                conditions.Add("dataset_key = ANY(@dataset_keys)");
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("dataset_keys", NpgsqlDbType.Array | NpgsqlDbType.Text) { Value = datasetKeys.Distinct().ToArray() });
            }

            npgsqlCommand.CommandText = $@"
                SELECT county_id, dataset_key, dataset_id, unit_type, unit_id, cell_size, cell_x, cell_y, min_area, max_search_distance, unit_area, coverage, building_count, footprint_area, nn_count, nn_beyond_count, nn_edge_count, nn_zero_count, nn_median, nn_p10, nn_p90, nn_nontouching_median, nn_histogram, lod2_building_count, lod2_footprint_area, lod2_roof_area, computed_at
                FROM {Constants.TableName.BuildingDatasetPlanningMeasure}
                WHERE {string.Join(" AND ", conditions)}
                ORDER BY dataset_key, county_id, unit_id, cell_x, cell_y;";

            List<OpenBuildingPlanningMeasureResult> result = [];

            await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
            while (await npgsqlDataReader.ReadAsync(cancellationToken))
            {
                int? Int32(int ordinal)
                {
                    return npgsqlDataReader.IsDBNull(ordinal) ? null : npgsqlDataReader.GetInt32(ordinal);
                }

                double? Double(int ordinal)
                {
                    return npgsqlDataReader.IsDBNull(ordinal) ? null : npgsqlDataReader.GetDouble(ordinal);
                }

                result.Add(new OpenBuildingPlanningMeasureResult(
                    npgsqlDataReader.GetInt32(0),
                    npgsqlDataReader.GetString(1),
                    Int32(2),
                    (PlanningMeasureUnitType)npgsqlDataReader.GetInt16(3),
                    Int32(4),
                    Int32(5),
                    Int32(6),
                    Int32(7),
                    npgsqlDataReader.GetDouble(8),
                    npgsqlDataReader.GetDouble(9),
                    npgsqlDataReader.GetDouble(10),
                    npgsqlDataReader.GetDouble(11),
                    npgsqlDataReader.GetInt64(12),
                    npgsqlDataReader.GetDouble(13),
                    npgsqlDataReader.GetInt64(14),
                    npgsqlDataReader.GetInt64(15),
                    npgsqlDataReader.GetInt64(16),
                    npgsqlDataReader.GetInt64(17),
                    Double(18),
                    Double(19),
                    Double(20),
                    Double(21),
                    npgsqlDataReader.IsDBNull(22) ? null : npgsqlDataReader.GetFieldValue<long[]>(22),
                    npgsqlDataReader.GetInt64(23),
                    npgsqlDataReader.GetDouble(24),
                    npgsqlDataReader.GetDouble(25),
                    npgsqlDataReader.IsDBNull(26) ? null : npgsqlDataReader.GetFieldValue<DateTimeOffset>(26)));
            }

            return result;
        }

        /// <summary>
        /// Asynchronously compares every stored open dataset with BDOT10k unit by unit (<see cref="Query.OpenBuildingPlanningDifferenceResults(IEnumerable{OpenBuildingPlanningMeasureResult}?, double, double, bool)"/>); figure R3 of paper 01 reads the 1000 m grid with the default thresholds.
        /// </summary>
        /// <param name="datasetKeys">The open datasets to compare; null compares every one stored. BDOT10k is read in any case.</param>
        /// <param name="countyIds">The county parts to read; null reads every one stored.</param>
        /// <param name="unitType">The kind of unit.</param>
        /// <param name="cellSize">The grid cell size in metres; required for grid cells, ignored otherwise.</param>
        /// <param name="minArea">The minimum area the rows were computed with.</param>
        /// <param name="relativeThreshold">The fraction of BDOT10k's built-up area a significant difference must exceed.</param>
        /// <param name="shareThreshold">The fraction of the unit area a significant difference must exceed.</param>
        /// <param name="includePartial">Whether units reaching outside the scope are compared too.</param>
        /// <param name="commandTimeout">The timeout in seconds for the execution of the command. A value of 0 disables the timeout.</param>
        /// <param name="cancellationToken">The <see cref="CancellationToken"/> to monitor for cancellation requests.</param>
        /// <returns>A task whose result is the comparisons, or null when the rows could not be read.</returns>
        public async Task<List<OpenBuildingPlanningDifferenceResult>?> GetPlanningDifferenceResultsAsync(
            IEnumerable<string>? datasetKeys,
            IEnumerable<int>? countyIds,
            PlanningMeasureUnitType unitType,
            int? cellSize = null,
            double minArea = 0,
            double relativeThreshold = 0.1,
            double shareThreshold = 0.005,
            bool includePartial = false,
            int commandTimeout = 600,
            CancellationToken cancellationToken = default)
        {
            List<string>? datasetKeys_Read = datasetKeys is null ? null : [.. datasetKeys.Append(Constants.OpenBuildingPlanningMeasure.DatasetKey_BDOT10k).Distinct()];

            List<OpenBuildingPlanningMeasureResult>? openBuildingPlanningMeasureResults = await GetPlanningMeasureResultsAsync(datasetKeys_Read, countyIds, unitType, cellSize, minArea, commandTimeout, cancellationToken);

            return Query.OpenBuildingPlanningDifferenceResults(openBuildingPlanningMeasureResults, relativeThreshold, shareThreshold, includePartial);
        }
    }
}
