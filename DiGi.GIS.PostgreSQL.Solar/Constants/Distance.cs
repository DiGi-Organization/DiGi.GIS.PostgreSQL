namespace DiGi.GIS.PostgreSQL.Solar.Constants
{
    /// <summary>
    /// Holds the distances the solar radiation solve is bounded by.
    /// </summary>
    public static class Distance
    {
        /// <summary>
        /// How much wider than the receivers need the candidate neighbours of a batch or a tile are read, in m.
        /// <para>The database finds candidates by the footprint of a building, the choice among them looks at its model, and a model may reach beyond its footprint. Without the margin such a neighbour would be a candidate in one batch and not in another, and the input hash of an unchanged building would differ with the batch it was in.</para>
        /// </summary>
        public const double NeighbourReadMargin = 25.0;

        /// <summary>
        /// The size of the squares stored results are compared by, in m. Larger than the tile of a run, as fewer neighbours are then read twice.
        /// </summary>
        public const double StateTileSize = 500.0;
    }
}
