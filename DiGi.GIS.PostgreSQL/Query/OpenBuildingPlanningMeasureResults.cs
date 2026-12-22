using DiGi.GIS.PostgreSQL.Classes;
using DiGi.GIS.PostgreSQL.Enums;
using NetTopologySuite.Geometries;
using NetTopologySuite.Geometries.Prepared;
using NetTopologySuite.Index.Strtree;
using NetTopologySuite.Operation.Distance;
using NetTopologySuite.Operation.Overlay;
using NetTopologySuite.Operation.OverlayNG;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DiGi.GIS.PostgreSQL
{
    public static partial class Query
    {
        /// <summary>
        /// Computes the planning measures of one dataset for the units of one county group: every county part, every municipality and every grid cell (DiGi.GIS.PostgreSQL#128; paper 01, result block 5).
        /// <para>The footprints given are the group's own and those around it: all of them are neighbours in the distance search and contribute their clipped area, but only the units owned by <paramref name="countyIds"/> are produced - those county parts, the municipalities whose interior point lies in one of them, and their grid cells. A cell is owned by the county part holding its centre or, when its centre is outside every county part given, by the lowest-numbered one it overlaps, so no cell of the scope is lost and none is computed twice; this needs <paramref name="geometries_County"/> to hold every county part of the scope within a cell size of the group.</para>
        /// <para>A footprint is counted, measured to its neighbour and given its roof in the unit holding its interior point; its area is split over the units it reaches. A distance is left out when the footprint is closer to the edge of <paramref name="geometry_Scope"/> than to the neighbour found (or than the search cap), because the true neighbour may lie outside; a footprint with no neighbour within the cap, away from the edge, enters at the cap. County parts and municipalities are returned even when empty; grid cells only when they hold a footprint.</para>
        /// </summary>
        /// <param name="openBuildingMatchItems">The footprints of the group and of its margin; one without a usable geometry is ignored.</param>
        /// <param name="datasetKey">The dataset key the rows are stored under.</param>
        /// <param name="datasetId">The <c>building_dataset</c> register row of the footprints, or null for BDOT10k.</param>
        /// <param name="geometries_County">The county parts of the group and of its surroundings in scope, keyed by identifier, in EPSG:2180.</param>
        /// <param name="countyIds">The county parts whose units are produced; null produces those of every county part given.</param>
        /// <param name="geometries_Municipality">The candidate municipalities, keyed by identifier; null computes none.</param>
        /// <param name="geometry_Scope">The area the run covers: what the footprints were read for. Null treats everything as covered.</param>
        /// <param name="cellSizes">The grid cell sizes in metres; null computes no grid.</param>
        /// <param name="minArea">The footprint area in square metres below which a footprint is left out entirely.</param>
        /// <param name="maxSearchDistance">The cap of the nearest-building search in metres.</param>
        /// <param name="roofAreas_LoD2">The LoD2 roof area of the footprints that have one, keyed by (county part, footprint key); null when none is known.</param>
        /// <returns>The rows, ordered by unit kind, county part, unit and cell, or null when the footprints or the county parts are null or the search cap is not positive.</returns>
        public static List<OpenBuildingPlanningMeasureResult>? OpenBuildingPlanningMeasureResults(
            this IEnumerable<OpenBuildingMatchItem>? openBuildingMatchItems,
            string? datasetKey,
            int? datasetId,
            IReadOnlyDictionary<int, NetTopologySuite.Geometries.Geometry>? geometries_County,
            IEnumerable<int>? countyIds,
            IReadOnlyDictionary<int, NetTopologySuite.Geometries.Geometry>? geometries_Municipality,
            NetTopologySuite.Geometries.Geometry? geometry_Scope,
            IEnumerable<int>? cellSizes,
            double minArea,
            double maxSearchDistance,
            IReadOnlyDictionary<(int CountyId, string Key), double>? roofAreas_LoD2 = null)
        {
            if (openBuildingMatchItems is null || geometries_County is null || !(maxSearchDistance > 0))
            {
                return null;
            }

            static double ClippedArea(NetTopologySuite.Geometries.Geometry geometry, IPreparedGeometry preparedGeometry)
            {
                if (!preparedGeometry.Geometry.EnvelopeInternal.Intersects(geometry.EnvelopeInternal))
                {
                    return 0;
                }

                if (preparedGeometry.Covers(geometry))
                {
                    return geometry.Area;
                }

                return preparedGeometry.Intersects(geometry) ? OverlayNGRobust.Overlay(geometry, preparedGeometry.Geometry, SpatialFunction.Intersection).Area : 0;
            }

            static STRtree<(int Id, IPreparedGeometry PreparedGeometry)> Tree(IReadOnlyDictionary<int, NetTopologySuite.Geometries.Geometry>? geometries)
            {
                STRtree<(int Id, IPreparedGeometry PreparedGeometry)> result = new();
                if (geometries is not null)
                {
                    foreach (KeyValuePair<int, NetTopologySuite.Geometries.Geometry> pair in geometries)
                    {
                        if (pair.Value is not null && !pair.Value.IsEmpty)
                        {
                            result.Insert(pair.Value.EnvelopeInternal, (pair.Key, PreparedGeometryFactory.Prepare(pair.Value)));
                        }
                    }
                }

                return result;
            }

            // The lowest identifier wins on a shared border, so a point is filed the same way on every run.
            static int? Locate(STRtree<(int Id, IPreparedGeometry PreparedGeometry)> sTRtree, Point point)
            {
                int? result = null;
                foreach ((int id, IPreparedGeometry preparedGeometry) in sTRtree.Query(point.EnvelopeInternal))
                {
                    if ((result is null || id < result) && preparedGeometry.Covers(point))
                    {
                        result = id;
                    }
                }

                return result;
            }

            List<OpenBuildingMatchItem> openBuildingMatchItems_Temp = [.. openBuildingMatchItems
                .Where(x => x?.Geometry is not null && x.Area >= minArea)
                .OrderBy(x => x.CountyId)
                .ThenBy(x => x.Key, StringComparer.Ordinal)];

            List<NetTopologySuite.Geometries.Geometry?> geometries = [.. openBuildingMatchItems_Temp.Select(x => x.Geometry)];
            List<double> distances = NearestDistances(geometries, maxSearchDistance)!;

            STRtree<(int Id, IPreparedGeometry PreparedGeometry)> sTRtree_County = Tree(geometries_County);

            IPreparedGeometry? preparedGeometry_Scope = geometry_Scope is null || geometry_Scope.IsEmpty ? null : PreparedGeometryFactory.Prepare(geometry_Scope);
            IndexedFacetDistance? indexedFacetDistance_Scope = preparedGeometry_Scope is null ? null : new IndexedFacetDistance(geometry_Scope!.Boundary);

            double Coverage(NetTopologySuite.Geometries.Geometry geometry)
            {
                if (preparedGeometry_Scope is null || preparedGeometry_Scope.Covers(geometry))
                {
                    return 1;
                }

                return geometry.Area > 0 ? Math.Min(1, ClippedArea(geometry, preparedGeometry_Scope) / geometry.Area) : 0;
            }

            Dictionary<(PlanningMeasureUnitType UnitType, int? UnitId, int? CellSize, int? CellX, int? CellY), OpenBuildingPlanningMeasureAccumulator?> accumulators = [];

            HashSet<int> countyIds_Owned = countyIds is null ? [.. geometries_County.Keys] : [.. countyIds];

            foreach (KeyValuePair<int, NetTopologySuite.Geometries.Geometry> pair in geometries_County)
            {
                if (!countyIds_Owned.Contains(pair.Key) || pair.Value is null || pair.Value.IsEmpty)
                {
                    continue;
                }

                accumulators[(PlanningMeasureUnitType.County, pair.Key, null, null, null)] = new OpenBuildingPlanningMeasureAccumulator { CountyId = pair.Key, UnitArea = pair.Value.Area, Coverage = Coverage(pair.Value) };
            }

            Dictionary<int, NetTopologySuite.Geometries.Geometry> geometries_Municipality_Owned = [];
            if (geometries_Municipality is not null)
            {
                foreach (KeyValuePair<int, NetTopologySuite.Geometries.Geometry> pair in geometries_Municipality)
                {
                    if (pair.Value is null || pair.Value.IsEmpty || Locate(sTRtree_County, pair.Value.InteriorPoint) is not int countyId || !countyIds_Owned.Contains(countyId))
                    {
                        continue;
                    }

                    geometries_Municipality_Owned[pair.Key] = pair.Value;
                    accumulators[(PlanningMeasureUnitType.Municipality, pair.Key, null, null, null)] = new OpenBuildingPlanningMeasureAccumulator { CountyId = countyId, UnitArea = pair.Value.Area, Coverage = Coverage(pair.Value) };
                }
            }

            STRtree<(int Id, IPreparedGeometry PreparedGeometry)> sTRtree_Municipality = Tree(geometries_Municipality_Owned);

            List<int> cellSizes_List = cellSizes is null ? [] : [.. cellSizes.Where(x => x > 0).Distinct().OrderBy(x => x)];

            // A cell the group does not own is remembered as null, so it is located once.
            OpenBuildingPlanningMeasureAccumulator? Cell(int cellSize, int cellX, int cellY, NetTopologySuite.Geometries.Geometry geometry_Item)
            {
                (PlanningMeasureUnitType, int?, int?, int?, int?) key = (PlanningMeasureUnitType.GridCell, null, cellSize, cellX, cellY);
                if (accumulators.TryGetValue(key, out OpenBuildingPlanningMeasureAccumulator? result))
                {
                    return result;
                }

                Envelope envelope = new(cellX * (double)cellSize, (cellX + 1) * (double)cellSize, cellY * (double)cellSize, (cellY + 1) * (double)cellSize);
                NetTopologySuite.Geometries.Geometry geometry_Cell = geometry_Item.Factory.ToGeometry(envelope);

                int? countyId = Locate(sTRtree_County, geometry_Item.Factory.CreatePoint(envelope.Centre));
                if (countyId is null)
                {
                    foreach ((int id, IPreparedGeometry preparedGeometry) in sTRtree_County.Query(envelope))
                    {
                        if ((countyId is null || id < countyId) && preparedGeometry.Intersects(geometry_Cell) && !preparedGeometry.Touches(geometry_Cell))
                        {
                            countyId = id;
                        }
                    }
                }

                if (countyId is int countyId_Cell && countyIds_Owned.Contains(countyId_Cell))
                {
                    result = new OpenBuildingPlanningMeasureAccumulator { CountyId = countyId_Cell, UnitArea = geometry_Cell.Area, Coverage = Coverage(geometry_Cell) };
                }

                accumulators[key] = result;
                return result;
            }

            for (int i = 0; i < openBuildingMatchItems_Temp.Count; i++)
            {
                OpenBuildingMatchItem openBuildingMatchItem = openBuildingMatchItems_Temp[i];
                NetTopologySuite.Geometries.Geometry geometry = openBuildingMatchItem.Geometry!;
                Point point = geometry.InteriorPoint;

                double distance = distances[i];
                bool isBeyond = double.IsPositiveInfinity(distance);
                if (isBeyond)
                {
                    distance = maxSearchDistance;
                }

                bool isEdge = indexedFacetDistance_Scope is not null && indexedFacetDistance_Scope.Distance(geometry) < distance;

                double? roofArea = roofAreas_LoD2 is not null && roofAreas_LoD2.TryGetValue((openBuildingMatchItem.CountyId, openBuildingMatchItem.Key), out double roofArea_Temp) ? roofArea_Temp : null;

                void Count(OpenBuildingPlanningMeasureAccumulator? openBuildingPlanningMeasureAccumulator)
                {
                    if (openBuildingPlanningMeasureAccumulator is null)
                    {
                        return;
                    }

                    openBuildingPlanningMeasureAccumulator.BuildingCount++;

                    if (roofArea is double value)
                    {
                        openBuildingPlanningMeasureAccumulator.LoD2BuildingCount++;
                        openBuildingPlanningMeasureAccumulator.LoD2FootprintArea += openBuildingMatchItem.Area;
                        openBuildingPlanningMeasureAccumulator.LoD2RoofArea += value;
                    }

                    if (isEdge)
                    {
                        openBuildingPlanningMeasureAccumulator.NearestEdgeCount++;
                        return;
                    }

                    openBuildingPlanningMeasureAccumulator.Distances.Add(distance);

                    if (distance <= 0)
                    {
                        openBuildingPlanningMeasureAccumulator.NearestZeroCount++;
                    }

                    IReadOnlyList<double> bounds = Constants.OpenBuildingPlanningMeasure.NearestDistanceBounds;
                    int index = bounds.Count;
                    if (isBeyond)
                    {
                        openBuildingPlanningMeasureAccumulator.NearestBeyondCount++;
                    }
                    else
                    {
                        for (int j = 0; j < bounds.Count; j++)
                        {
                            if (distance <= bounds[j])
                            {
                                index = j;
                                break;
                            }
                        }
                    }

                    openBuildingPlanningMeasureAccumulator.Histogram[index]++;
                }

                foreach ((int id, IPreparedGeometry preparedGeometry) in sTRtree_County.Query(geometry.EnvelopeInternal))
                {
                    if (accumulators.TryGetValue((PlanningMeasureUnitType.County, id, null, null, null), out OpenBuildingPlanningMeasureAccumulator? openBuildingPlanningMeasureAccumulator_County))
                    {
                        openBuildingPlanningMeasureAccumulator_County!.FootprintArea += ClippedArea(geometry, preparedGeometry);
                    }
                }

                if (Locate(sTRtree_County, point) is int countyId_Point)
                {
                    Count(accumulators.GetValueOrDefault((PlanningMeasureUnitType.County, countyId_Point, null, null, null)));
                }

                foreach ((int id, IPreparedGeometry preparedGeometry) in sTRtree_Municipality.Query(geometry.EnvelopeInternal))
                {
                    accumulators[(PlanningMeasureUnitType.Municipality, id, null, null, null)]!.FootprintArea += ClippedArea(geometry, preparedGeometry);
                }

                if (Locate(sTRtree_Municipality, point) is int municipalityId)
                {
                    Count(accumulators[(PlanningMeasureUnitType.Municipality, municipalityId, null, null, null)]);
                }

                foreach (int cellSize in cellSizes_List)
                {
                    foreach ((int cellX, int cellY, double area) in GridCellAreas(geometry, cellSize)!)
                    {
                        if (Cell(cellSize, cellX, cellY, geometry) is OpenBuildingPlanningMeasureAccumulator openBuildingPlanningMeasureAccumulator)
                        {
                            openBuildingPlanningMeasureAccumulator.FootprintArea += area;
                        }
                    }

                    Count(Cell(cellSize, (int)Math.Floor(point.X / cellSize), (int)Math.Floor(point.Y / cellSize), geometry));
                }
            }

            List<OpenBuildingPlanningMeasureResult> result = [];
            foreach (KeyValuePair<(PlanningMeasureUnitType UnitType, int? UnitId, int? CellSize, int? CellX, int? CellY), OpenBuildingPlanningMeasureAccumulator?> pair in accumulators)
            {
                if (pair.Value is not OpenBuildingPlanningMeasureAccumulator openBuildingPlanningMeasureAccumulator)
                {
                    continue;
                }

                openBuildingPlanningMeasureAccumulator.Distances.Sort();

                result.Add(new OpenBuildingPlanningMeasureResult(
                    openBuildingPlanningMeasureAccumulator.CountyId,
                    datasetKey,
                    datasetId,
                    pair.Key.UnitType,
                    pair.Key.UnitId,
                    pair.Key.CellSize,
                    pair.Key.CellX,
                    pair.Key.CellY,
                    minArea,
                    maxSearchDistance,
                    openBuildingPlanningMeasureAccumulator.UnitArea,
                    openBuildingPlanningMeasureAccumulator.Coverage,
                    openBuildingPlanningMeasureAccumulator.BuildingCount,
                    openBuildingPlanningMeasureAccumulator.FootprintArea,
                    openBuildingPlanningMeasureAccumulator.Distances.Count,
                    openBuildingPlanningMeasureAccumulator.NearestBeyondCount,
                    openBuildingPlanningMeasureAccumulator.NearestEdgeCount,
                    openBuildingPlanningMeasureAccumulator.NearestZeroCount,
                    Percentile(openBuildingPlanningMeasureAccumulator.Distances, 0.5),
                    Percentile(openBuildingPlanningMeasureAccumulator.Distances, 0.1),
                    Percentile(openBuildingPlanningMeasureAccumulator.Distances, 0.9),
                    Percentile(openBuildingPlanningMeasureAccumulator.Distances.FindAll(x => x > 0), 0.5),
                    openBuildingPlanningMeasureAccumulator.Histogram,
                    openBuildingPlanningMeasureAccumulator.LoD2BuildingCount,
                    openBuildingPlanningMeasureAccumulator.LoD2FootprintArea,
                    openBuildingPlanningMeasureAccumulator.LoD2RoofArea));
            }

            return [.. result.OrderBy(x => x.UnitType).ThenBy(x => x.CountyId).ThenBy(x => x.UnitId).ThenBy(x => x.CellSize).ThenBy(x => x.CellX).ThenBy(x => x.CellY)];
        }
    }
}
