using DiGi.GIS.PostgreSQL.Classes;
using DiGi.GIS.PostgreSQL.Enums;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DiGi.GIS.PostgreSQL
{
    public static partial class Query
    {
        /// <summary>
        /// Compares every open dataset with BDOT10k unit by unit (DiGi.GIS.PostgreSQL#128; figure R3 reads the 1 km grid).
        /// <para>A dataset is compared over the county parts it has rows for, at the same minimum area: there, a unit only one side fills counts as zero on the other. A county part the dataset or BDOT10k was not computed for is left out rather than reported as a difference. Units reaching outside the scope (coverage below 1) are left out unless asked for.</para>
        /// </summary>
        /// <param name="openBuildingPlanningMeasureResults">The measure rows of BDOT10k and of the datasets.</param>
        /// <param name="relativeThreshold">The fraction of BDOT10k's built-up area a significant difference must exceed.</param>
        /// <param name="shareThreshold">The fraction of the unit area a significant difference must exceed.</param>
        /// <param name="includePartial">Whether units reaching outside the scope are compared too.</param>
        /// <returns>The comparisons, ordered by dataset key and unit, or null when <paramref name="openBuildingPlanningMeasureResults"/> is null.</returns>
        public static List<OpenBuildingPlanningDifferenceResult>? OpenBuildingPlanningDifferenceResults(this IEnumerable<OpenBuildingPlanningMeasureResult>? openBuildingPlanningMeasureResults, double relativeThreshold = 0.1, double shareThreshold = 0.005, bool includePartial = false)
        {
            if (openBuildingPlanningMeasureResults is null)
            {
                return null;
            }

            static (PlanningMeasureUnitType UnitType, int CountyId, int? UnitId, int? CellSize, int? CellX, int? CellY, double MinArea) Key(OpenBuildingPlanningMeasureResult openBuildingPlanningMeasureResult)
            {
                return (openBuildingPlanningMeasureResult.UnitType, openBuildingPlanningMeasureResult.CountyId, openBuildingPlanningMeasureResult.UnitId, openBuildingPlanningMeasureResult.CellSize, openBuildingPlanningMeasureResult.CellX, openBuildingPlanningMeasureResult.CellY, openBuildingPlanningMeasureResult.MinArea);
            }

            // The side without a footprint in the unit: the unit of the other side, with nothing in it.
            static OpenBuildingPlanningMeasureResult Empty(OpenBuildingPlanningMeasureResult openBuildingPlanningMeasureResult, string datasetKey, int? datasetId)
            {
                return new OpenBuildingPlanningMeasureResult(
                    openBuildingPlanningMeasureResult.CountyId,
                    datasetKey,
                    datasetId,
                    openBuildingPlanningMeasureResult.UnitType,
                    openBuildingPlanningMeasureResult.UnitId,
                    openBuildingPlanningMeasureResult.CellSize,
                    openBuildingPlanningMeasureResult.CellX,
                    openBuildingPlanningMeasureResult.CellY,
                    openBuildingPlanningMeasureResult.MinArea,
                    openBuildingPlanningMeasureResult.MaxSearchDistance,
                    openBuildingPlanningMeasureResult.UnitArea,
                    openBuildingPlanningMeasureResult.Coverage,
                    0,
                    0,
                    0,
                    0,
                    0,
                    0,
                    null,
                    null,
                    null,
                    null,
                    null,
                    0,
                    0,
                    0);
            }

            Dictionary<(PlanningMeasureUnitType, int, int?, int?, int?, int?, double), OpenBuildingPlanningMeasureResult> openBuildingPlanningMeasureResults_BDOT = [];
            SortedDictionary<string, List<OpenBuildingPlanningMeasureResult>> openBuildingPlanningMeasureResults_ByDatasetKey = new(StringComparer.Ordinal);

            foreach (OpenBuildingPlanningMeasureResult openBuildingPlanningMeasureResult in openBuildingPlanningMeasureResults)
            {
                if (openBuildingPlanningMeasureResult?.DatasetKey is not string datasetKey)
                {
                    continue;
                }

                if (string.Equals(datasetKey, Constants.OpenBuildingPlanningMeasure.DatasetKey_BDOT10k, StringComparison.Ordinal))
                {
                    openBuildingPlanningMeasureResults_BDOT[Key(openBuildingPlanningMeasureResult)] = openBuildingPlanningMeasureResult;
                    continue;
                }

                if (!openBuildingPlanningMeasureResults_ByDatasetKey.TryGetValue(datasetKey, out List<OpenBuildingPlanningMeasureResult>? openBuildingPlanningMeasureResults_Dataset))
                {
                    openBuildingPlanningMeasureResults_Dataset = [];
                    openBuildingPlanningMeasureResults_ByDatasetKey[datasetKey] = openBuildingPlanningMeasureResults_Dataset;
                }

                openBuildingPlanningMeasureResults_Dataset.Add(openBuildingPlanningMeasureResult);
            }

            HashSet<(int CountyId, double MinArea)> counties_BDOT = [.. openBuildingPlanningMeasureResults_BDOT.Values.Select(x => (x.CountyId, x.MinArea))];

            List<OpenBuildingPlanningDifferenceResult> result = [];
            foreach (KeyValuePair<string, List<OpenBuildingPlanningMeasureResult>> pair in openBuildingPlanningMeasureResults_ByDatasetKey)
            {
                Dictionary<(int CountyId, double MinArea), int?> counties_Dataset = [];
                Dictionary<(PlanningMeasureUnitType, int, int?, int?, int?, int?, double), OpenBuildingPlanningMeasureResult> openBuildingPlanningMeasureResults_Unit = [];
                foreach (OpenBuildingPlanningMeasureResult openBuildingPlanningMeasureResult in pair.Value)
                {
                    counties_Dataset[(openBuildingPlanningMeasureResult.CountyId, openBuildingPlanningMeasureResult.MinArea)] = openBuildingPlanningMeasureResult.DatasetId;
                    openBuildingPlanningMeasureResults_Unit[Key(openBuildingPlanningMeasureResult)] = openBuildingPlanningMeasureResult;
                }

                IEnumerable<(PlanningMeasureUnitType UnitType, int CountyId, int? UnitId, int? CellSize, int? CellX, int? CellY, double MinArea)> keys = openBuildingPlanningMeasureResults_Unit.Keys
                    .Union(openBuildingPlanningMeasureResults_BDOT.Keys)
                    .Select(x => ((PlanningMeasureUnitType, int, int?, int?, int?, int?, double))x)
                    .OrderBy(x => x.Item1).ThenBy(x => x.Item2).ThenBy(x => x.Item3).ThenBy(x => x.Item4).ThenBy(x => x.Item5).ThenBy(x => x.Item6).ThenBy(x => x.Item7);

                foreach ((PlanningMeasureUnitType UnitType, int CountyId, int? UnitId, int? CellSize, int? CellX, int? CellY, double MinArea) key in keys)
                {
                    if (!counties_BDOT.Contains((key.CountyId, key.MinArea)) || !counties_Dataset.TryGetValue((key.CountyId, key.MinArea), out int? datasetId))
                    {
                        continue;
                    }

                    openBuildingPlanningMeasureResults_Unit.TryGetValue(key, out OpenBuildingPlanningMeasureResult? openBuildingPlanningMeasureResult_Dataset);
                    openBuildingPlanningMeasureResults_BDOT.TryGetValue(key, out OpenBuildingPlanningMeasureResult? openBuildingPlanningMeasureResult_BDOT);

                    openBuildingPlanningMeasureResult_Dataset ??= Empty(openBuildingPlanningMeasureResult_BDOT!, pair.Key, datasetId);
                    openBuildingPlanningMeasureResult_BDOT ??= Empty(openBuildingPlanningMeasureResult_Dataset, Constants.OpenBuildingPlanningMeasure.DatasetKey_BDOT10k, null);

                    if (!includePartial && openBuildingPlanningMeasureResult_BDOT.Coverage < 1 - Core.Constants.Tolerance.Distance)
                    {
                        continue;
                    }

                    double area_BDOT = openBuildingPlanningMeasureResult_BDOT.FootprintArea;
                    double area_Dataset = openBuildingPlanningMeasureResult_Dataset.FootprintArea;
                    double unitArea = openBuildingPlanningMeasureResult_BDOT.UnitArea;
                    double areaDifference = area_Dataset - area_BDOT;

                    result.Add(new OpenBuildingPlanningDifferenceResult(
                        openBuildingPlanningMeasureResult_Dataset,
                        openBuildingPlanningMeasureResult_BDOT,
                        areaDifference,
                        area_BDOT > 0 ? areaDifference / area_BDOT : null,
                        unitArea > 0 ? areaDifference / unitArea : 0,
                        IsSignificantAreaDifference(area_BDOT, area_Dataset, unitArea, relativeThreshold, shareThreshold)));
                }
            }

            return result;
        }
    }
}
