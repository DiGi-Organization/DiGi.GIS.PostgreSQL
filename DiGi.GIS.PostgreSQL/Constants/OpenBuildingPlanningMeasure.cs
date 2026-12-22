using System.Collections.Generic;

namespace DiGi.GIS.PostgreSQL.Constants
{
    /// <summary>
    /// Constants of the planning measures of the open building datasets (DiGi.GIS.PostgreSQL#128; paper 01, result block 5).
    /// </summary>
    public static class OpenBuildingPlanningMeasure
    {
        /// <summary>
        /// The dataset key under which the measures of BDOT10k (<c>building_2d</c>) are computed and stored: the reference every open dataset is compared with.
        /// </summary>
        public const string DatasetKey_BDOT10k = "bdot10k";

        /// <summary>
        /// The upper bounds, in metres, of the bins of the stored nearest-building distance histogram. Bin <c>i</c> counts the distances above bound <c>i - 1</c> and at most bound <c>i</c> (the first bin holds the zeros, touching and overlapping footprints); one further bin counts what lies above the last bound or has no neighbour within the search cap. Stored per unit so distances can be pooled over units, which medians cannot.
        /// </summary>
        public static IReadOnlyList<double> NearestDistanceBounds { get; } = [0, 1, 2, 5, 10, 20, 50, 100, 200, 500];
    }
}
