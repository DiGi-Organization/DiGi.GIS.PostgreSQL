namespace DiGi.GIS.PostgreSQL.Solar.Compute.Constants
{
    /// <summary>
    /// Holds the counts the solar radiation solve is bounded by.
    /// </summary>
    public static class Count
    {
        /// <summary>
        /// The largest number of failure descriptions kept by a solve; the counts are never capped.
        /// </summary>
        public const int FailureSampleCountMax = 50;
    }
}
