using DiGi.EPW.Classes;
using DiGi.Geometry.Planar.Classes;
using DiGi.Geometry.Spatial.Classes;
using DiGi.GIS.PostgreSQL.Solar.Classes;
using DiGi.GIS.PostgreSQL.Solar.Enums;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;

namespace DiGi.GIS.PostgreSQL.Solar.Compute
{
    public static partial class Create
    {
        /// <summary>
        /// Solves the annual solar radiation of the receiving buildings of a tile with one weather file, without writing anything and without any network call (DiGi.GIS.PostgreSQL#185).
        /// <para>Every building is solved with <paramref name="ePWFile"/>, and its result is stored under the station id the building carries, so the buildings of a tile must belong to the station the file is of. A building with no station id is counted as not solvable. See the other overload for how a tile is solved.</para>
        /// </summary>
        /// <param name="buildingSolarRadiationTile">The receiving buildings and the models that can shade them.</param>
        /// <param name="ePWFile">The weather file.</param>
        /// <param name="buildingSolarRadiationSolveOptions">The values the solve runs with, validated by the caller.</param>
        /// <param name="progress">Receives the number of buildings considered so far, after each batch.</param>
        /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
        /// <returns>The results and counts, or null when the tile, the weather file or the options are null or no radius is usable.</returns>
        /// <exception cref="OperationCanceledException">The <paramref name="cancellationToken"/> was cancelled.</exception>
        public static BuildingSolarRadiationTileResult? BuildingSolarRadiationTileResult(this BuildingSolarRadiationTile? buildingSolarRadiationTile, EPWFile? ePWFile, BuildingSolarRadiationSolveOptions? buildingSolarRadiationSolveOptions, IProgress<long>? progress = null, CancellationToken cancellationToken = default)
        {
            if (buildingSolarRadiationTile is null || ePWFile is null)
            {
                return null;
            }

            Dictionary<int, EPWFile?> ePWFiles = [];
            foreach (BuildingSolarRadiationTileBuilding building in buildingSolarRadiationTile.GetBuildings(false) ?? [])
            {
                if (building.EPWFileId is int ePWFileId)
                {
                    ePWFiles[ePWFileId] = ePWFile;
                }
            }

            return BuildingSolarRadiationTileResult(buildingSolarRadiationTile, ePWFiles, buildingSolarRadiationSolveOptions, null, progress, cancellationToken);
        }

        /// <summary>
        /// Solves the annual solar radiation of the receiving buildings of a tile, each with the weather file of its station, without writing anything and without any network call (DiGi.GIS.PostgreSQL#185). The batch solve and the solver node both solve through it, so a result does not depend on the caller.
        /// <para>The buildings are solved in tile order, at most <see cref="BuildingSolarRadiationSolveOptions.BuildingBatchSize"/> at a time. Radii already stored for a building are skipped. A building with no model, that cannot be located, has no closed envelope or has no weather is counted as not solvable, one above a ceiling as over the ceiling. The neighbours of a building and radius are the context models whose planar bounding box lies within or intersects the building's circle (<c>SolarNeighbourCircle</c>).</para>
        /// <para>The building information of the receivers' stored models is overwritten (<c>UpdateBuildingInformation</c>, idempotent). Only the CPU is used.</para>
        /// </summary>
        /// <param name="buildingSolarRadiationTile">The receiving buildings and the models that can shade them.</param>
        /// <param name="ePWFiles">The weather files by station id; a building whose station has none here is counted as not solvable.</param>
        /// <param name="buildingSolarRadiationSolveOptions">The values the solve runs with, validated by the caller.</param>
        /// <param name="action">Receives the outcome of every job, in job order, once its batch is solved - the place to log an exception or add up the solve time.</param>
        /// <param name="progress">Receives the number of buildings considered so far, after each batch.</param>
        /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
        /// <returns>The results and counts, or null when the tile, the weather files or the options are null or no radius is usable.</returns>
        /// <exception cref="OperationCanceledException">The <paramref name="cancellationToken"/> was cancelled.</exception>
        public static BuildingSolarRadiationTileResult? BuildingSolarRadiationTileResult(this BuildingSolarRadiationTile? buildingSolarRadiationTile, IReadOnlyDictionary<int, EPWFile?>? ePWFiles, BuildingSolarRadiationSolveOptions? buildingSolarRadiationSolveOptions, Action<BuildingSolarRadiationSolveOutcome>? action = null, IProgress<long>? progress = null, CancellationToken cancellationToken = default)
        {
            if (buildingSolarRadiationTile is null || ePWFiles is null || buildingSolarRadiationSolveOptions is null)
            {
                return null;
            }

            List<double>? radii = buildingSolarRadiationSolveOptions.Radii.SolarSolveRadii();
            if (radii is null || radii.Count == 0)
            {
                return null;
            }

            double radius_Max = radii[^1];
            int buildingBatchSize = Math.Max(1, buildingSolarRadiationSolveOptions.BuildingBatchSize);
            int buildingCountMax = buildingSolarRadiationSolveOptions.BuildingCountMax is int buildingCountMax_Value ? Math.Max(1, buildingCountMax_Value) : int.MaxValue;
            int receiverCountMax = buildingSolarRadiationSolveOptions.ReceiverCountMax;
            int countyId = buildingSolarRadiationTile.CountyId;

            // The planar bounding box of each context model, computed once for every receiver and radius.
            List<(DiGi.Analytical.Building.Classes.BuildingModel BuildingModel, double XMin, double YMin, double XMax, double YMax)> neighbours = [];
            foreach (DiGi.Analytical.Building.Classes.BuildingModel buildingModel in buildingSolarRadiationTile.GetBuildingModels_Context(false) ?? [])
            {
                BoundingBox3D? boundingBox3D = buildingModel.GetBoundingBox();
                Point3D? min = boundingBox3D?.Min;
                Point3D? max = boundingBox3D?.Max;
                if (min is not null && max is not null)
                {
                    neighbours.Add((buildingModel, min.X, min.Y, max.X, max.Y));
                }
            }

            List<GIS.Classes.BuildingSolarRadiationResult> buildingSolarRadiationResults = [];
            List<string> failureSamples = [];
            long failedCount = 0;
            long notSolvableCount = 0;
            long outOfMemoryCount = 0;
            long overCeilingCount = 0;
            long processedBuildingCount = 0;
            long skippedExistingCount = 0;

            void AddFailureSample(string text)
            {
                if (failureSamples.Count < Constants.Count.FailureSampleCountMax)
                {
                    failureSamples.Add(text);
                }
            }

            void NotSolvable(string? reference, int count, string reason)
            {
                notSolvableCount += count;
                AddFailureSample(string.Format(CultureInfo.InvariantCulture, "{0}: not solvable, {1}", reference, reason));
            }

            // The buildings with a radius still to solve, up to the cap; a building with every radius stored is only counted.
            List<(BuildingSolarRadiationTileBuilding Building, List<double> Radii)> buildings_Pending = [];
            foreach (BuildingSolarRadiationTileBuilding building in buildingSolarRadiationTile.GetBuildings(false) ?? [])
            {
                List<double> solvedRadii = building.SolvedRadii.SolarSolveRadii() ?? [];

                List<double> radii_Pending = [];
                foreach (double radius in radii)
                {
                    if (solvedRadii.Contains(radius))
                    {
                        skippedExistingCount++;
                    }
                    else
                    {
                        radii_Pending.Add(radius);
                    }
                }

                if (radii_Pending.Count == 0)
                {
                    processedBuildingCount++;
                }
                else if (buildings_Pending.Count < buildingCountMax)
                {
                    buildings_Pending.Add((building, radii_Pending));
                }
            }

            progress?.Report(processedBuildingCount);

            for (int offset = 0; offset < buildings_Pending.Count; offset += buildingBatchSize)
            {
                cancellationToken.ThrowIfCancellationRequested();

                int count_Batch = Math.Min(buildingBatchSize, buildings_Pending.Count - offset);

                // The buildings stepped over before the solve are counted as they are met; the receivers in order after it.
                List<(string? Reference, int Count, bool HasWeather)> receivers = [];
                List<BuildingSolarRadiationSolveJob> buildingSolarRadiationSolveJobs = [];
                foreach ((BuildingSolarRadiationTileBuilding building, List<double> radii_Building) in buildings_Pending.GetRange(offset, count_Batch))
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    DiGi.Analytical.Building.Classes.BuildingModel? buildingModel = building.GetBuildingModel(false);
                    if (!buildingModel.TryPrepareSolarReceiver(receiverCountMax, radius_Max, out Dictionary<string, Vector3D>? normals, out Circle2D? _, out BuildingSolarRadiationSolveOutcomeType buildingSolarRadiationSolveOutcomeType, out string? reason))
                    {
                        if (buildingSolarRadiationSolveOutcomeType == BuildingSolarRadiationSolveOutcomeType.OverCeiling)
                        {
                            overCeilingCount += radii_Building.Count;
                        }
                        else if (reason is null)
                        {
                            // A building with no stored model is counted without a sample.
                            notSolvableCount += radii_Building.Count;
                        }
                        else
                        {
                            NotSolvable(building.Reference, radii_Building.Count, reason);
                        }

                        continue;
                    }

                    EPWFile? ePWFile = null;
                    if (building.EPWFileId is int ePWFileId_Temp)
                    {
                        ePWFiles.TryGetValue(ePWFileId_Temp, out ePWFile);
                    }

                    if (ePWFile is null || building.EPWFileId is not int ePWFileId)
                    {
                        receivers.Add((building.Reference, radii_Building.Count, false));
                        continue;
                    }

                    receivers.Add((building.Reference, radii_Building.Count, true));
                    foreach (double radius in radii_Building)
                    {
                        buildingSolarRadiationSolveJobs.Add(new BuildingSolarRadiationSolveJob(buildingModel!, building.Reference!, normals!, radius, countyId, ePWFileId, ePWFile));
                    }
                }

                List<BuildingSolarRadiationSolveOutcome> buildingSolarRadiationSolveOutcomes = buildingSolarRadiationSolveJobs.BuildingSolarRadiationSolveOutcomes(neighbours, buildingSolarRadiationSolveOptions.CasterTriangleCountMax, buildingSolarRadiationSolveOptions.MaxDegreeOfParallelism, cancellationToken);

                // The failures that were still for lack of memory after the second pass solved them alone (DiGi-Organization/DiGi.Node#59).
                outOfMemoryCount += buildingSolarRadiationSolveOutcomes.OutOfMemoryCount();

                int index = 0;
                foreach ((string? reference, int count, bool hasWeather) in receivers)
                {
                    if (!hasWeather)
                    {
                        NotSolvable(reference, count, "no weather file could be read for it");
                        continue;
                    }

                    for (int i = 0; i < count && index < buildingSolarRadiationSolveOutcomes.Count; i++, index++)
                    {
                        BuildingSolarRadiationSolveOutcome buildingSolarRadiationSolveOutcome = buildingSolarRadiationSolveOutcomes[index];
                        action?.Invoke(buildingSolarRadiationSolveOutcome);

                        switch (buildingSolarRadiationSolveOutcome.BuildingSolarRadiationSolveOutcomeType)
                        {
                            case BuildingSolarRadiationSolveOutcomeType.Solved:
                                if (buildingSolarRadiationSolveOutcome.BuildingSolarRadiationResult is not null)
                                {
                                    buildingSolarRadiationResults.Add(buildingSolarRadiationSolveOutcome.BuildingSolarRadiationResult);
                                }

                                break;

                            case BuildingSolarRadiationSolveOutcomeType.NotSolvable:
                                NotSolvable(reference, 1, buildingSolarRadiationSolveOutcome.Reason ?? "it cannot be solved");
                                break;

                            case BuildingSolarRadiationSolveOutcomeType.OverCeiling:
                                overCeilingCount++;
                                break;

                            default:
                                failedCount++;
                                AddFailureSample(string.Format(CultureInfo.InvariantCulture, "{0} at {1} m: {2}", reference, buildingSolarRadiationSolveOutcome.BuildingSolarRadiationSolveJob.Radius, buildingSolarRadiationSolveOutcome.Reason ?? "the solve did not run"));
                                break;
                        }
                    }
                }

                processedBuildingCount += count_Batch;
                progress?.Report(processedBuildingCount);
            }

            return new BuildingSolarRadiationTileResult(countyId, buildingSolarRadiationResults, processedBuildingCount, skippedExistingCount, notSolvableCount, overCeilingCount, failedCount, failureSamples, outOfMemoryCount);
        }
    }
}
