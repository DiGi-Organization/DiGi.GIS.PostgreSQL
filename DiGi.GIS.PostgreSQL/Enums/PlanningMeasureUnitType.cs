using System.ComponentModel;

namespace DiGi.GIS.PostgreSQL.Enums
{
    /// <summary>
    /// Names the kind of spatial unit a planning measure of the open building datasets is aggregated to (DiGi.GIS.PostgreSQL#128).
    /// <para>The values are stored as integers in <c>building_dataset_planning_measure.unit_type</c>, so they are explicit and never renumbered.</para>
    /// </summary>
    [Description("PlanningMeasureUnitType")]
    public enum PlanningMeasureUnitType
    {
        /// <summary>
        /// Not specified.
        /// </summary>
        [Description("Undefined")] Undefined = 0,

        /// <summary>
        /// One county part (a row of <c>administrative_areal_2d</c>).
        /// </summary>
        [Description("County")] County = 1,

        /// <summary>
        /// One municipality (gmina).
        /// </summary>
        [Description("Municipality")] Municipality = 2,

        /// <summary>
        /// One square cell of a regular EPSG:2180 grid with its origin at (0, 0).
        /// </summary>
        [Description("Grid Cell")] GridCell = 3,
    }
}
