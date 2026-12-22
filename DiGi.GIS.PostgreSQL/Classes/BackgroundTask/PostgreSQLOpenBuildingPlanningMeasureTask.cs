using DiGi.Core.Classes;
using DiGi.Geometry.Planar;
using DiGi.Geometry.Planar.Classes;
using DiGi.GIS.PostgreSQL.Interfaces;
using NetTopologySuite.Geometries;
using NetTopologySuite.Geometries.Utilities;
using NetTopologySuite.Operation.Union;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.GIS.PostgreSQL.Classes
{
    /// <summary>
    /// Represents a background task that computes the planning measures of BDOT10k and the open building datasets - built-up area, distance to the nearest building and roof area per county part, municipality and grid cell - and stores them in <c>building_dataset_planning_measure</c> (DiGi.GIS.PostgreSQL#128; paper 01, result block 5).
    /// <para>BDOT10k, the county parts and the municipalities live on Main; the open building tables, the CityGML models and the matching links on Storage. Nothing is joined: for every county group the task reads each side through its own converter and computes in memory with <see cref="Query.OpenBuildingPlanningMeasureResults(IEnumerable{OpenBuildingMatchItem}?, string?, int?, IReadOnlyDictionary{int, NetTopologySuite.Geometries.Geometry}?, IEnumerable{int}?, IReadOnlyDictionary{int, NetTopologySuite.Geometries.Geometry}?, NetTopologySuite.Geometries.Geometry?, IEnumerable{int}?, double, double, IReadOnlyDictionary{ValueTuple{int, string}, double}?)"/>.</para>
    /// <para>A group reads its own footprints whole plus those of the other county parts in scope within the margin (the larger of the search cap and the largest cell), so a distance or a cell on a county edge sees both sides. LoD2 roof areas come from the BDOT10k buildings' CityGML models and reach a dataset footprint through its one-to-one link (DiGi.GIS.PostgreSQL#127), so the matching should have run first.</para>
    /// <para>A dataset with no footprint in a group (not imported there) is skipped; a group whose footprints belong to two releases is refused. The run succeeds when every group did; a failed group keeps its stored rows.</para>
    /// </summary>
    public class PostgreSQLOpenBuildingPlanningMeasureTask : ReportableBackgroundTask<long>, IGISPostgreSQLObject
    {
        /// <summary>
        /// Whole-county reads of the largest groups (Warszawa) exceed the 30 second default; allow up to 10 minutes per statement.
        /// </summary>
        private const int commandTimeout = 600;

        /// <summary>
        /// BDOT10k and the five footprint datasets, computed when the options name none. GHS-OBAT holds centroids and has no footprint.
        /// </summary>
        private static readonly string[] datasetKeys_Default = [Constants.OpenBuildingPlanningMeasure.DatasetKey_BDOT10k, "eubucco", "overture", "osm", "dbsm", "microsoft"];

        protected readonly GISPostgreSQLConverterManager gISPostgreSQLConverterManager;

        /// <summary>
        /// Constructor with Dependency Injection.
        /// </summary>
        /// <param name="gISPostgreSQLConverterManager">The GIS PostgreSQL converter manager that provides the Main and Storage converters.</param>
        public PostgreSQLOpenBuildingPlanningMeasureTask(GISPostgreSQLConverterManager? gISPostgreSQLConverterManager)
        {
            this.gISPostgreSQLConverterManager = gISPostgreSQLConverterManager ?? throw new ArgumentNullException(nameof(gISPostgreSQLConverterManager));
        }

        /// <summary>
        /// Gets the county-part rows of the last run, of every dataset and minimum area computed, whether or not they were stored: the run's summary, and the quickest way to see whether an LoD2 roof reached a county (<see cref="OpenBuildingPlanningMeasureResult.LoD2BuildingCount"/>).
        /// </summary>
        public List<OpenBuildingPlanningMeasureResult> CountyOpenBuildingPlanningMeasureResults { get; private set; } = [];

        /// <summary>
        /// Gets the number of county groups, across every dataset, that failed and kept their stored rows.
        /// </summary>
        public int FailedGroupCount { get; private set; }

        /// <summary>
        /// Gets the computed rows of a run that does not store them (<see cref="PostgreSQLOpenBuildingPlanningMeasureTaskOptions.Persist"/> false); empty for a stored run, whose rows are read from the database.
        /// </summary>
        public List<OpenBuildingPlanningMeasureResult> OpenBuildingPlanningMeasureResults { get; private set; } = [];

        /// <summary>
        /// Gets or sets the options of the run.
        /// </summary>
        public PostgreSQLOpenBuildingPlanningMeasureTaskOptions PostgreSQLOpenBuildingPlanningMeasureTaskOptions { get; set; } = new PostgreSQLOpenBuildingPlanningMeasureTaskOptions();

        /// <summary>
        /// Gets the number of rows the run computed, across every dataset, group and minimum area.
        /// </summary>
        public long RowCount { get; private set; }

        /// <summary>
        /// Executes the computation for every county group, dataset and minimum area in scope.
        /// </summary>
        /// <param name="progress">A progress reporter carrying the running total of rows computed.</param>
        /// <param name="cancellationToken">A cancellation token that can be used to cancel the operation.</param>
        /// <returns>A task representing the asynchronous operation. Returns true when every county group of every dataset was computed; otherwise, false.</returns>
        protected override async Task<bool> ExecuteAsync(IProgress<long> progress, CancellationToken cancellationToken)
        {
            CountyOpenBuildingPlanningMeasureResults = [];
            FailedGroupCount = 0;
            OpenBuildingPlanningMeasureResults = [];
            RowCount = 0;

            PostgreSQLOpenBuildingPlanningMeasureTaskOptions options = PostgreSQLOpenBuildingPlanningMeasureTaskOptions;
            if (options is null)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "{Type}: no options - nothing to compute", nameof(PostgreSQLOpenBuildingPlanningMeasureTask));
                return false;
            }

            OpenBuildingPostgreSQLConverter? openBuildingPostgreSQLConverter = gISPostgreSQLConverterManager.GetPostgreSQLConverter<OpenBuildingPostgreSQLConverter>();
            OpenBuildingPlanningMeasurePostgreSQLConverter? openBuildingPlanningMeasurePostgreSQLConverter = gISPostgreSQLConverterManager.GetPostgreSQLConverter<OpenBuildingPlanningMeasurePostgreSQLConverter>();
            Building2DPostgreSQLConverter? building2DPostgreSQLConverter = gISPostgreSQLConverterManager.GetPostgreSQLConverter<Building2DPostgreSQLConverter>();
            BuildingPostgreSQLConverter? buildingPostgreSQLConverter = gISPostgreSQLConverterManager.GetPostgreSQLConverter<BuildingPostgreSQLConverter>();
            AdministrativeAreal2DPostgreSQLConverter? administrativeAreal2DPostgreSQLConverter = gISPostgreSQLConverterManager.GetPostgreSQLConverter<AdministrativeAreal2DPostgreSQLConverter>();
            if (openBuildingPostgreSQLConverter is null || openBuildingPlanningMeasurePostgreSQLConverter is null || building2DPostgreSQLConverter is null || buildingPostgreSQLConverter is null || administrativeAreal2DPostgreSQLConverter is null)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "{Type}: a Main or Storage converter is missing - nothing was computed", nameof(PostgreSQLOpenBuildingPlanningMeasureTask));
                return false;
            }

            List<string> datasetKeys = options.DatasetKeys is null ? [.. datasetKeys_Default] : [.. options.DatasetKeys];

            foreach (string datasetKey in datasetKeys)
            {
                if (!datasetKeys_Default.Contains(datasetKey, StringComparer.Ordinal))
                {
                    Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "{Type}: {DatasetKey} names no footprint dataset", nameof(PostgreSQLOpenBuildingPlanningMeasureTask), datasetKey ?? "(null)");
                    return false;
                }
            }

            // In the order of the default list: BDOT10k first, so a stopped run leaves the reference in place.
            datasetKeys = [.. datasetKeys_Default.Where(x => datasetKeys.Contains(x, StringComparer.Ordinal))];

            List<double> minAreas = options.MinAreas is null ? [] : [.. options.MinAreas.Where(x => x >= 0).Distinct().OrderBy(x => x)];
            if (datasetKeys.Count == 0 || minAreas.Count == 0)
            {
                Serilog.Modify.Log("{Type}: no dataset or no minimum area was named - nothing to compute", nameof(PostgreSQLOpenBuildingPlanningMeasureTask));
                return true;
            }

            if (!(options.MaxSearchDistance > 0))
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "{Type}: the search cap {MaxSearchDistance} is not positive", nameof(PostgreSQLOpenBuildingPlanningMeasureTask), options.MaxSearchDistance);
                return false;
            }

            List<int> cellSizes = options.CellSizes is null ? [] : [.. options.CellSizes.Where(x => x > 0).Distinct().OrderBy(x => x)];
            double margin = Math.Max(options.MaxSearchDistance, cellSizes.Count == 0 ? 0 : cellSizes[^1]);

            bool hasCountyScope = options.CountyIds is not null && options.CountyIds.Count > 0;
            bool hasBoundingBoxScope = options.BoundingBox2D is not null;
            if (hasCountyScope == hasBoundingBoxScope)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "{Type}: the scope must be a county list or a bounding box, exactly one of the two", nameof(PostgreSQLOpenBuildingPlanningMeasureTask));
                return false;
            }

            IEnumerable<int>? countyIds_Named = options.CountyIds;
            Dictionary<int, NetTopologySuite.Geometries.Geometry> geometries_Municipality = [];
            await using (NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(administrativeAreal2DPostgreSQLConverter.ConnectionData))
            {
                if (npgsqlConnection is null)
                {
                    Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "{Type}: no connection to the Main database - nothing was computed", nameof(PostgreSQLOpenBuildingPlanningMeasureTask));
                    return false;
                }

                await npgsqlConnection.OpenAsync(cancellationToken);

                if (hasBoundingBoxScope)
                {
                    List<AdministrativeAreal2D>? counties_Box = await AdministrativeAreal2DPostgreSQLConverter.GetAdministrativeAreal2DsByBoundingBox2DAsync(npgsqlConnection, options.BoundingBox2D, Enums.AdministrativeArealType.County, commandTimeout: commandTimeout, cancellationToken: cancellationToken);
                    countyIds_Named = counties_Box?.ConvertAll(x => x.Id);
                }
            }

            if (countyIds_Named is null)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "{Type}: the scope could not be resolved against the database - nothing was computed", nameof(PostgreSQLOpenBuildingPlanningMeasureTask));
                return false;
            }

            List<List<int>>? countyIdGroups = await administrativeAreal2DPostgreSQLConverter.CountyIdGroupsAsync(countyIds_Named, commandTimeout, cancellationToken);
            if (countyIdGroups is null)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "{Type}: the county groups could not be resolved - nothing was computed", nameof(PostgreSQLOpenBuildingPlanningMeasureTask));
                return false;
            }

            if (countyIdGroups.Count == 0)
            {
                Serilog.Modify.Log("{Type}: no county part is in scope - nothing to compute", nameof(PostgreSQLOpenBuildingPlanningMeasureTask));
                return true;
            }

            static NetTopologySuite.Geometries.Geometry? Geometry_NTS(PolygonalFace2D? polygonalFace2D)
            {
                NetTopologySuite.Geometries.Geometry? result = polygonalFace2D?.ToNTS();
                return result is null || result.IsEmpty || result.IsValid ? result : GeometryFixer.Fix(result);
            }

            List<int> countyIds_Scope = [.. countyIdGroups.SelectMany(x => x).Distinct().OrderBy(x => x)];

            List<AdministrativeAreal2D>? counties = await administrativeAreal2DPostgreSQLConverter.GetAdministrativeAreal2DsByIdsAsync(countyIds_Scope, commandTimeout, cancellationToken);
            Dictionary<int, NetTopologySuite.Geometries.Geometry> geometries_County = [];
            foreach (KeyValuePair<int, PolygonalFace2D> pair in counties.PolygonalFace2DsById())
            {
                if (Geometry_NTS(pair.Value) is NetTopologySuite.Geometries.Geometry geometry)
                {
                    geometries_County[pair.Key] = geometry;
                }
            }

            if (countyIds_Scope.Any(x => !geometries_County.ContainsKey(x)))
            {
                // Without every county part the covered area has a hole, and the units around it would be wrong.
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "{Type}: a county part of the scope has no readable geometry - nothing was computed", nameof(PostgreSQLOpenBuildingPlanningMeasureTask));
                return false;
            }

            await using (NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(administrativeAreal2DPostgreSQLConverter.ConnectionData))
            {
                if (npgsqlConnection is null)
                {
                    return false;
                }

                await npgsqlConnection.OpenAsync(cancellationToken);

                Dictionary<int, List<AdministrativeAreal2D>>? municipalities_ByCountyId = await AdministrativeAreal2DPostgreSQLConverter.GetAdministrativeAreal2DsByParentIdsAsync(npgsqlConnection, Enums.AdministrativeArealType.Municipality, countyIds_Scope, commandTimeout: commandTimeout, cancellationToken: cancellationToken);
                if (municipalities_ByCountyId is null)
                {
                    Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "{Type}: the municipalities could not be read - nothing was computed", nameof(PostgreSQLOpenBuildingPlanningMeasureTask));
                    return false;
                }

                foreach (KeyValuePair<int, PolygonalFace2D> pair in municipalities_ByCountyId.Values.SelectMany(x => x).PolygonalFace2DsById())
                {
                    if (Geometry_NTS(pair.Value) is NetTopologySuite.Geometries.Geometry geometry)
                    {
                        geometries_Municipality[pair.Key] = geometry;
                    }
                }
            }

            // The area the run covers. Neighbouring county polygons do not always share their border vertex for
            // vertex, so the union is closed by a metre out and back: a sliver would read as the edge of the scope.
            NetTopologySuite.Geometries.Geometry geometry_Scope = UnaryUnionOp.Union([.. geometries_County.Values]).Buffer(1).Buffer(-1);

            Stopwatch stopwatch = Stopwatch.StartNew();

            foreach (List<int> countyIds_Group in countyIdGroups)
            {
                cancellationToken.ThrowIfCancellationRequested();

                try
                {
                    Envelope envelope_Window = new();
                    foreach (int countyId in countyIds_Group)
                    {
                        envelope_Window.ExpandToInclude(geometries_County[countyId].EnvelopeInternal);
                    }

                    envelope_Window.ExpandBy(margin);
                    BoundingBox2D boundingBox2D_Window = new(new Point2D(envelope_Window.MinX, envelope_Window.MinY), new Point2D(envelope_Window.MaxX, envelope_Window.MaxY));

                    List<int> countyIds_Neighbour = [.. geometries_County.Where(x => !countyIds_Group.Contains(x.Key) && x.Value.EnvelopeInternal.Intersects(envelope_Window)).Select(x => x.Key).OrderBy(x => x)];
                    List<int> countyIds_Read = [.. countyIds_Group, .. countyIds_Neighbour];

                    // The group's parts and those around it: a border cell is given to one of them only.
                    Dictionary<int, NetTopologySuite.Geometries.Geometry> geometries_County_Window = countyIds_Read.ToDictionary(x => x, x => geometries_County[x]);

                    Dictionary<(int CountyId, string Reference), double>? roofAreas_BDOT = await buildingPostgreSQLConverter.GetLoD2RoofAreasByCountyIdsAsync(countyIds_Read, commandTimeout, cancellationToken);
                    if (roofAreas_BDOT is null)
                    {
                        Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "{Type}: county group {CountyIds} - the CityGML models could not be read and the group kept its rows", nameof(PostgreSQLOpenBuildingPlanningMeasureTask), string.Join(",", countyIds_Group));
                        FailedGroupCount++;
                        continue;
                    }

                    Dictionary<int, NetTopologySuite.Geometries.Geometry> geometries_Municipality_Window = geometries_Municipality.Where(x => x.Value.EnvelopeInternal.Intersects(envelope_Window)).ToDictionary(x => x.Key, x => x.Value);

                    foreach (string datasetKey in datasetKeys)
                    {
                        cancellationToken.ThrowIfCancellationRequested();

                        bool isBDOT = string.Equals(datasetKey, Constants.OpenBuildingPlanningMeasure.DatasetKey_BDOT10k, StringComparison.Ordinal);

                        List<OpenBuildingMatchItem>? openBuildingMatchItems = isBDOT
                            ? await building2DPostgreSQLConverter.GetOpenBuildingMatchItemsAsync(countyIds_Group, null, commandTimeout, cancellationToken)
                            : await openBuildingPostgreSQLConverter.GetOpenBuildingMatchItemsAsync(datasetKey, countyIds_Group, null, commandTimeout, cancellationToken);
                        if (openBuildingMatchItems is null)
                        {
                            Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "{Type}: {DatasetKey} - county group {CountyIds} could not be read and kept its rows", nameof(PostgreSQLOpenBuildingPlanningMeasureTask), datasetKey, string.Join(",", countyIds_Group));
                            FailedGroupCount++;
                            continue;
                        }

                        if (openBuildingMatchItems.Count == 0)
                        {
                            Serilog.Modify.Log("{Type}: {DatasetKey} - county group {CountyIds} holds no footprint of the dataset and was skipped", nameof(PostgreSQLOpenBuildingPlanningMeasureTask), datasetKey, string.Join(",", countyIds_Group));
                            continue;
                        }

                        if (countyIds_Neighbour.Count > 0)
                        {
                            List<OpenBuildingMatchItem>? openBuildingMatchItems_Margin = isBDOT
                                ? await building2DPostgreSQLConverter.GetOpenBuildingMatchItemsAsync(countyIds_Neighbour, boundingBox2D_Window, commandTimeout, cancellationToken)
                                : await openBuildingPostgreSQLConverter.GetOpenBuildingMatchItemsAsync(datasetKey, countyIds_Neighbour, boundingBox2D_Window, commandTimeout, cancellationToken);
                            if (openBuildingMatchItems_Margin is null)
                            {
                                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "{Type}: {DatasetKey} - the margin of county group {CountyIds} could not be read and the group kept its rows", nameof(PostgreSQLOpenBuildingPlanningMeasureTask), datasetKey, string.Join(",", countyIds_Group));
                                FailedGroupCount++;
                                continue;
                            }

                            openBuildingMatchItems.AddRange(openBuildingMatchItems_Margin);
                        }

                        int? datasetId = null;
                        Dictionary<(int CountyId, string Key), double> roofAreas = roofAreas_BDOT;
                        if (!isBDOT)
                        {
                            List<int> datasetIds = [.. openBuildingMatchItems.Select(x => x.DatasetId ?? 0).Distinct()];
                            if (datasetIds.Count > 1)
                            {
                                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "{Type}: {DatasetKey} - county group {CountyIds} holds rows of {DatasetIdCount} releases; re-import the group as one release", nameof(PostgreSQLOpenBuildingPlanningMeasureTask), datasetKey, string.Join(",", countyIds_Group), datasetIds.Count);
                                FailedGroupCount++;
                                continue;
                            }

                            datasetId = datasetIds[0];

                            Dictionary<(int CountyId, string SourceId), (int CountyId, string Reference)>? matches = await openBuildingPostgreSQLConverter.GetOneToOneMatchesAsync(datasetKey, countyIds_Read, commandTimeout, cancellationToken);
                            if (matches is null)
                            {
                                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "{Type}: {DatasetKey} - the one-to-one links of county group {CountyIds} could not be read (run the matching first) and the group kept its rows", nameof(PostgreSQLOpenBuildingPlanningMeasureTask), datasetKey, string.Join(",", countyIds_Group));
                                FailedGroupCount++;
                                continue;
                            }

                            if (matches.Count == 0)
                            {
                                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Type}: {DatasetKey} - county group {CountyIds} has no one-to-one link, so no LoD2 roof area reaches the dataset; was the matching run?", nameof(PostgreSQLOpenBuildingPlanningMeasureTask), datasetKey, string.Join(",", countyIds_Group));
                            }

                            roofAreas = [];
                            foreach (KeyValuePair<(int CountyId, string SourceId), (int CountyId, string Reference)> pair in matches)
                            {
                                if (roofAreas_BDOT.TryGetValue(pair.Value, out double roofArea))
                                {
                                    roofAreas[pair.Key] = roofArea;
                                }
                            }
                        }

                        foreach (double minArea in minAreas)
                        {
                            List<OpenBuildingPlanningMeasureResult>? openBuildingPlanningMeasureResults = Query.OpenBuildingPlanningMeasureResults(openBuildingMatchItems, datasetKey, datasetId, geometries_County_Window, countyIds_Group, geometries_Municipality_Window, geometry_Scope, cellSizes, minArea, options.MaxSearchDistance, roofAreas);
                            if (openBuildingPlanningMeasureResults is null)
                            {
                                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "{Type}: {DatasetKey} - county group {CountyIds} could not be computed and kept its rows", nameof(PostgreSQLOpenBuildingPlanningMeasureTask), datasetKey, string.Join(",", countyIds_Group));
                                FailedGroupCount++;
                                continue;
                            }

                            if (options.Persist)
                            {
                                long? count_Written = await openBuildingPlanningMeasurePostgreSQLConverter.ReplaceAsync(datasetKey, countyIds_Group, minArea, openBuildingPlanningMeasureResults, commandTimeout, cancellationToken);
                                if (count_Written is null)
                                {
                                    Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "{Type}: {DatasetKey} - the rows of county group {CountyIds} could not be stored", nameof(PostgreSQLOpenBuildingPlanningMeasureTask), datasetKey, string.Join(",", countyIds_Group));
                                    FailedGroupCount++;
                                    continue;
                                }
                            }
                            else
                            {
                                OpenBuildingPlanningMeasureResults.AddRange(openBuildingPlanningMeasureResults);
                            }

                            CountyOpenBuildingPlanningMeasureResults.AddRange(openBuildingPlanningMeasureResults.Where(x => x.UnitType == Enums.PlanningMeasureUnitType.County));
                            RowCount += openBuildingPlanningMeasureResults.Count;
                            progress?.Report(RowCount);

                            Serilog.Modify.Log("{Type}: {DatasetKey} - county group {CountyIds}, minimum area {MinArea}: {FootprintCount} footprints read, {RoofCount} LoD2 roofs known, {RowCount} rows, {ElapsedSeconds:0} s elapsed", nameof(PostgreSQLOpenBuildingPlanningMeasureTask), datasetKey, string.Join(",", countyIds_Group), minArea, openBuildingMatchItems.Count, roofAreas.Count, openBuildingPlanningMeasureResults.Count, stopwatch.Elapsed.TotalSeconds);
                        }
                    }
                }
                catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
                {
                    throw;
                }
                catch (Exception exception)
                {
                    Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "{Type}: county group {CountyIds} failed and kept its rows: {Message}", nameof(PostgreSQLOpenBuildingPlanningMeasureTask), string.Join(",", countyIds_Group), exception.Message);
                    FailedGroupCount++;
                }
            }

            if (FailedGroupCount > 0)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "{Type}: {FailedGroupCount} county group(s) failed - see the lines above", nameof(PostgreSQLOpenBuildingPlanningMeasureTask), FailedGroupCount);
                return false;
            }

            Serilog.Modify.Log("{Type}: {RowCount} rows over {GroupCount} county group(s) and {DatasetCount} dataset(s), {ElapsedSeconds:0} s", nameof(PostgreSQLOpenBuildingPlanningMeasureTask), RowCount, countyIdGroups.Count, datasetKeys.Count, stopwatch.Elapsed.TotalSeconds);
            return true;
        }
    }
}
