using System;
using System.Collections.Generic;

namespace DiGi.GIS.PostgreSQL.Classes
{
    /// <summary>
    /// The running sums of one unit while <see cref="Query.OpenBuildingPlanningMeasureResults(IEnumerable{OpenBuildingMatchItem}?, string?, int?, IReadOnlyDictionary{int, NetTopologySuite.Geometries.Geometry}?, IEnumerable{int}?, IReadOnlyDictionary{int, NetTopologySuite.Geometries.Geometry}?, NetTopologySuite.Geometries.Geometry?, IEnumerable{int}?, double, double, IReadOnlyDictionary{ValueTuple{int, string}, double}?)"/> files footprints into it. Not serialized: it lives for one computation.
    /// </summary>
    internal sealed class OpenBuildingPlanningMeasureAccumulator
    {
        /// <summary>
        /// Gets or sets the number of footprints whose interior point lies in the unit.
        /// </summary>
        public long BuildingCount { get; set; }

        /// <summary>
        /// Gets or sets the identifier of the county part the unit is filed under.
        /// </summary>
        public int CountyId { get; set; }

        /// <summary>
        /// Gets or sets the share of the unit inside the scope.
        /// </summary>
        public double Coverage { get; set; }

        /// <summary>
        /// Gets the distances to the nearest building that enter the percentiles.
        /// </summary>
        public List<double> Distances { get; } = [];

        /// <summary>
        /// Gets or sets the footprint area inside the unit.
        /// </summary>
        public double FootprintArea { get; set; }

        /// <summary>
        /// Gets the histogram of the distances, one more bin than there are bounds.
        /// </summary>
        public long[] Histogram { get; } = new long[Constants.OpenBuildingPlanningMeasure.NearestDistanceBounds.Count + 1];

        /// <summary>
        /// Gets or sets how many counted footprints have an LoD2 roof.
        /// </summary>
        public long LoD2BuildingCount { get; set; }

        /// <summary>
        /// Gets or sets the footprint area of the footprints with an LoD2 roof.
        /// </summary>
        public double LoD2FootprintArea { get; set; }

        /// <summary>
        /// Gets or sets the LoD2 roof surface area.
        /// </summary>
        public double LoD2RoofArea { get; set; }

        /// <summary>
        /// Gets or sets how many distances have no neighbour within the search cap.
        /// </summary>
        public long NearestBeyondCount { get; set; }

        /// <summary>
        /// Gets or sets how many footprints are left out of the distances because of the scope edge.
        /// </summary>
        public long NearestEdgeCount { get; set; }

        /// <summary>
        /// Gets or sets how many distances are zero.
        /// </summary>
        public long NearestZeroCount { get; set; }

        /// <summary>
        /// Gets or sets the area of the unit.
        /// </summary>
        public double UnitArea { get; set; }
    }
}
