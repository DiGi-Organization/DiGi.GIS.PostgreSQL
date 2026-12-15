namespace DiGi.GIS.PostgreSQL.Constants
{
    /// <summary>
    /// Provides the closed vocabulary of the <c>AttributeRole</c> member of <see cref="Classes.OpenBuildingAttributeCompletenessResult"/> (DiGi.GIS.PostgreSQL#160).
    /// <para>A role states which paper quantity an attribute key stands for: the four roles block 4 of paper 01 measures (section 5.3, PB3). An attribute key with no role answers null, never an empty string - the role is what lets a consumer pick the height and function rows of every dataset without knowing each dataset's key names.</para>
    /// </summary>
    public static class OpenBuildingAttributeRole
    {
        /// <summary>
        /// The building height attribute (EUBUCCO and Overture <c>height</c>, OSM <c>height</c>, DBSM and GHS-OBAT <c>height</c>, Microsoft <c>height</c>).
        /// </summary>
        public const string Height = "height";

        /// <summary>
        /// The floors or levels attribute (EUBUCCO <c>floors</c>, Overture <c>num_floors</c>, OSM <c>building:levels</c>).
        /// </summary>
        public const string Levels = "levels";

        /// <summary>
        /// The function or type attribute (EUBUCCO <c>type</c> and <c>subtype</c>, Overture <c>class</c> and <c>subtype</c>, OSM <c>building</c>, DBSM and GHS-OBAT <c>use</c>).
        /// </summary>
        public const string Function = "function";

        /// <summary>
        /// The construction year or age attribute (EUBUCCO <c>construction_year</c>, OSM <c>building:start_date</c>).
        /// </summary>
        public const string YearBuilt = "yearbuilt";
    }
}
